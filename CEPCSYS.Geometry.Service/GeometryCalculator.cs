using CEPCSYS.Geometry.Core;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using Clipper2Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using FillRule = Clipper2Lib.FillRule;

namespace CEPCSYS.Geometry.Service
{
    /// <summary>几何计算器完整实现，包含所有基础几何算法和 Clipper2 封装</summary>
    public class GeometryCalculator : IGeometryCalculator
    {
        private const int SCALE = 1000;

        #region 多边形基础属性
        public double PolygonArea(List<Vec2> poly)
        {
            if (poly == null || poly.Count < 3) return 0;
            double area = 0;
            for (int i = 0; i < poly.Count; i++)
            {
                var p1 = poly[i];
                var p2 = poly[(i + 1) % poly.Count];
                area += p1.X * p2.Y - p2.X * p1.Y;
            }
            return area / 2.0;
        }

        public Vec2 PolygonCentroid(List<Vec2> poly)
        {
            double area = 0, cx = 0, cy = 0;
            int n = poly.Count;
            for (int i = 0; i < n; i++)
            {
                var p1 = poly[i];
                var p2 = poly[(i + 1) % n];
                double cross = p1.X * p2.Y - p2.X * p1.Y;
                area += cross;
                cx += (p1.X + p2.X) * cross;
                cy += (p1.Y + p2.Y) * cross;
            }
            area *= 0.5;
            if (Math.Abs(area) < 1e-9) return poly[0];
            cx /= (6 * area);
            cy /= (6 * area);
            return new Vec2(cx, cy);
        }

        public bool IsPointInPolygon(Vec2 point, List<Vec2> poly)
        {
            bool inside = false;
            int n = poly.Count;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double xi = poly[i].X, yi = poly[i].Y;
                double xj = poly[j].X, yj = poly[j].Y;
                bool intersect = ((yi > point.Y) != (yj > point.Y)) &&
                    (point.X < (xj - xi) * (point.Y - yi) / (yj - yi) + xi);
                if (intersect) inside = !inside;
            }
            return inside;
        }
        #endregion

        #region 离散化
        public List<Vec2> DiscretizeCircle(double cx, double cy, double radius, int segments = 64)
        {
            var pts = new List<Vec2>();
            for (int i = 0; i < segments; i++)
            {
                double ang = 2 * Math.PI * i / segments;
                pts.Add(new Vec2(cx + radius * Math.Cos(ang), cy + radius * Math.Sin(ang)));
            }
            if (pts.Count > 0) pts.Add(pts.First()); // 闭合
            return pts;
        }

        public List<Vec2> DiscretizeArc(double cx, double cy, double radius, double startAngleDeg, double endAngleDeg, int segments = 24)
        {
            var pts = new List<Vec2>();
            double startRad = startAngleDeg * Math.PI / 180.0;
            double endRad = endAngleDeg * Math.PI / 180.0;
            double sweep = endRad - startRad;
            if (sweep < 0) sweep += 2 * Math.PI;
            int segs = Math.Max(4, (int)(sweep / (Math.PI / 18))); // 约10°一段
            for (int i = 0; i <= segs; i++)
            {
                double t = (double)i / segs;
                double angle = startRad + t * sweep;
                double x = cx + radius * Math.Cos(angle);
                double y = cy + radius * Math.Sin(angle);
                pts.Add(new Vec2(x, y));
            }
            return pts;
        }
        #endregion

        #region 几何变换
        public Vec2 RotatePoint(Vec2 point, Vec2 center, double angleRad)
        {
            double dx = point.X - center.X;
            double dy = point.Y - center.Y;
            double cos = Math.Cos(angleRad);
            double sin = Math.Sin(angleRad);
            return new Vec2(center.X + dx * cos - dy * sin, center.Y + dx * sin + dy * cos);
        }

        public List<Vec2> TransformPolygon(List<Vec2> poly, Vec2 center, double angleRad)
        {
            return poly.Select(p => RotatePoint(p, center, angleRad)).ToList();
        }

        public List<Vec2> EnsureClosed(List<Vec2> poly)
        {
            if (poly.Count < 2) return poly;
            var first = poly[0];
            var last = poly[poly.Count - 1];
            if (Math.Abs(first.X - last.X) > 1e-6 || Math.Abs(first.Y - last.Y) > 1e-6)
            {
                var closed = new List<Vec2>(poly) { first };
                return closed;
            }
            return poly;
        }
        #endregion

        #region Clipper2 几何运算
        public List<List<Vec2>> OffsetPolygon(List<Vec2> poly, double offset)
        {
            if (Math.Abs(offset) < 1e-6) return new List<List<Vec2>> { poly };
            var path = ToPath64(poly, true);
            var offsetter = new ClipperOffset();
            offsetter.AddPath(path, JoinType.Round, EndType.Polygon);
            var solution = new Paths64();
            offsetter.Execute(-offset * SCALE, solution);
            return ToVec2List(solution);
        }

        public List<List<Vec2>> ClipLinesToPolygon(List<List<Vec2>> lines, List<Vec2> clipPolygon)
        {
            var subject = new Paths64();
            foreach (var line in lines) subject.Add(ToPath64(line, false));
            var clip = new Paths64 { ToPath64(clipPolygon, true) };
            var clipper = new Clipper64();
            clipper.AddSubject(subject);
            clipper.AddClip(clip);
            var solution = new Paths64();
            clipper.Execute(ClipType.Intersection, FillRule.EvenOdd, solution);
            return ToVec2List(solution);
        }

        private Path64 ToPath64(List<Vec2> pts, bool closed)
        {
            var path = new Path64();
            foreach (var p in pts) path.Add(new Point64((long)(p.X * SCALE), (long)(p.Y * SCALE)));
            if (closed && pts.Count > 0 && path.Last() != path.First()) path.Add(path.First());
            return path;
        }

        private List<List<Vec2>> ToVec2List(Paths64 paths)
        {
            var result = new List<List<Vec2>>();
            foreach (var p in paths)
            {
                var pts = p.Select(pt => new Vec2(pt.X / (double)SCALE, pt.Y / (double)SCALE)).ToList();
                result.Add(pts);
            }
            return result;
        }
        #endregion
    }
}
