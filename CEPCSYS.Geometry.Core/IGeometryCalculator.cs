using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>
    /// 几何计算器，提供所有底层几何算法（面积、质心、点包含、偏移、裁剪、变换等）
    /// </summary>
    public interface IGeometryCalculator
    {
        // ========== 多边形基础属性 ==========
        double PolygonArea(List<Vec2> poly);
        Vec2 PolygonCentroid(List<Vec2> poly);
        bool IsPointInPolygon(Vec2 point, List<Vec2> poly);

        // ========== 离散化 ==========
        List<Vec2> DiscretizeCircle(double cx, double cy, double radius, int segments = 64);
        List<Vec2> DiscretizeArc(double cx, double cy, double radius, double startAngleDeg, double endAngleDeg, int segments = 24);

        // ========== 几何变换 ==========
        Vec2 RotatePoint(Vec2 point, Vec2 center, double angleRad);
        List<Vec2> TransformPolygon(List<Vec2> poly, Vec2 center, double angleRad);
        List<Vec2> EnsureClosed(List<Vec2> poly);

        // ========== Clipper2 相关运算 ==========
        /// <summary>多边形向内/向外偏移</summary>
        List<List<Vec2>> OffsetPolygon(List<Vec2> poly, double offset);
        /// <summary>将一组线段裁剪到多边形内部</summary>
        List<List<Vec2>> ClipLinesToPolygon(List<List<Vec2>> lines, List<Vec2> clipPolygon);
    }
}
