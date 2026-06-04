using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using netDxf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces
{
    public interface IGeometryProcessingService
    {
        //几何计算器
        double PolygonArea(List<Vec2> poly);
        Vec2 PolygonCentroid(List<Vec2> poly);
        bool IsPointInPolygon(Vec2 point, List<Vec2> poly);
        List<Vec2> DiscretizeCircle(double cx, double cy, double radius, int segments = 64);
        List<Vec2> DiscretizeArc(double cx, double cy, double radius, double startAngleDeg, double endAngleDeg, int segments = 24);
        Vec2 RotatePoint(Vec2 point, Vec2 center, double angleRad);
        List<Vec2> TransformPolygon(List<Vec2> poly, Vec2 center, double angleRad);
        List<Vec2> EnsureClosed(List<Vec2> poly);
        List<List<Vec2>> OffsetPolygon(List<Vec2> poly, double offset);
        List<List<Vec2>> ClipLinesToPolygon(List<List<Vec2>> lines, List<Vec2> clipPolygon);

        // DXF 解析
        Model2DEntity ExtractContours(DxfDocument dxf);

        // 轮廓连接
        List<List<Vec2>> ConnectSegmentsToClosedContours(List<List<Vec2>> segments);

        // 区域生成
        List<Region> GenerateRegions(Model2DEntity model);

        // 路径生成
        List<PrintInstruction> GenerateInstructionsForRegion(Region region, PrintSettings settings);

        // 切片层构建（2D）
        SliceLayerEntity BuildSingleLayer(Model2DEntity model, PrintSettings settings);

        // 3D 切片（预留）
        List<SliceLayerEntity> SliceModel(Model3DEntity model, double layerHeight = 0.2);
    }
}