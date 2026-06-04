using CEPCSYS.Geometry.Core;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Service
{
    public class PathGenerator : IPathGenerator
    {
        private readonly IGeometryCalculator _geometry;

        public PathGenerator(IGeometryCalculator geometry) => _geometry = geometry;

        public List<PrintInstruction> GenerateInstructionsForRegion(Region region, PrintSettings settings)
        {
            var fill = settings.GetEffectiveFillSettings(region.Id);
            var instructions = new List<PrintInstruction>();

            // 外壳（同心环）
            var shellGeom = GenerateShellGeometry(region.OuterBoundary, fill);
            instructions.AddRange(CreateInstructions(shellGeom, settings.PrintSpeed, false, PathCategory.Shell));

            // 填充
            if (fill.FillDensity > 0)
            {
                var fillGeom = GenerateFillGeometry(region, fill);
                instructions.AddRange(CreateInstructions(fillGeom, settings.PrintSpeed, false, PathCategory.Fill));
            }

            return instructions;
        }

        private List<PathSegment> GenerateShellGeometry(List<Vec2> outer, RegionFillSettings fill)
        {
            var segments = new List<PathSegment>();
            for (int i = 1; i <= fill.ContourLayers; i++)
            {
                double offset = fill.LineWidth * i;
                var offsetPolys = _geometry.OffsetPolygon(outer, offset);
                foreach (var poly in offsetPolys)
                {
                    var closed = _geometry.EnsureClosed(poly);
                    segments.AddRange(ConvertPolygonToSegments(closed));
                }
            }
            return segments;
        }

        private List<PathSegment> GenerateFillGeometry(Region region, RegionFillSettings fill)
        {
            // 目前仅实现 ZigZag（支持旋转角度）
            return GenerateZigZagGeometry(region, fill);
        }

        private List<PathSegment> GenerateZigZagGeometry(Region region, RegionFillSettings fill)
        {
            var segments = new List<PathSegment>();
            double spacing = fill.LineWidth * (100.0 / Math.Max(fill.FillDensity, 1)) * 1.8;
            if (spacing <= 0) spacing = 5.0;
            double angleRad = fill.FillAngle * Math.PI / 180.0;

            var center = _geometry.PolygonCentroid(region.OuterBoundary);

            // 将所有边界（外边界+孔洞）旋转 -angleRad 到临时坐标系
            var transformed = new List<List<Vec2>>();
            transformed.Add(_geometry.TransformPolygon(region.OuterBoundary, center, -angleRad));
            transformed.AddRange(region.Holes.Select(h => _geometry.TransformPolygon(h, center, -angleRad)));

            // 计算Y方向范围
            double minY = double.MaxValue, maxY = double.MinValue;
            foreach (var poly in transformed)
                foreach (var p in poly)
                {
                    if (p.Y < minY) minY = p.Y;
                    if (p.Y > maxY) maxY = p.Y;
                }

            for (double y = minY + spacing / 2; y < maxY; y += spacing)
            {
                var intersections = new List<double>();
                foreach (var poly in transformed)
                {
                    for (int i = 0; i < poly.Count; i++)
                    {
                        var p1 = poly[i];
                        var p2 = poly[(i + 1) % poly.Count];
                        if (Math.Abs(p1.Y - p2.Y) < 1e-9) continue;
                        if ((p1.Y - y) * (p2.Y - y) < 0)
                        {
                            double t = (y - p1.Y) / (p2.Y - p1.Y);
                            double x = p1.X + t * (p2.X - p1.X);
                            intersections.Add(x);
                        }
                    }
                }
                intersections.Sort();
                for (int i = 0; i < intersections.Count - 1; i += 2)
                {
                    double x1 = intersections[i], x2 = intersections[i + 1];
                    if (x2 - x1 < 1e-4) continue;
                    var segStart = new Vec2(x1, y);
                    var segEnd = new Vec2(x2, y);
                    var origStart = _geometry.RotatePoint(segStart, center, angleRad);
                    var origEnd = _geometry.RotatePoint(segEnd, center, angleRad);
                    segments.Add(new PathSegment
                    {
                        Type = PathType.Line,
                        X1 = origStart.X,
                        Y1 = origStart.Y,
                        X2 = origEnd.X,
                        Y2 = origEnd.Y
                    });
                }
            }
            return segments;
        }

        private List<PrintInstruction> CreateInstructions(List<PathSegment> geoms, double feed, bool rapid, PathCategory cat)
            => geoms.Select(g => new PrintInstruction { Geometry = g, FeedRate = feed, IsRapidMove = rapid, Category = cat }).ToList();

        private List<PathSegment> ConvertPolygonToSegments(List<Vec2> poly)
        {
            var segs = new List<PathSegment>();
            for (int i = 0; i < poly.Count - 1; i++)
                segs.Add(new PathSegment
                {
                    Type = PathType.Line,
                    X1 = poly[i].X,
                    Y1 = poly[i].Y,
                    X2 = poly[i + 1].X,
                    Y2 = poly[i + 1].Y
                });
            return segs;
        }
    }
}
