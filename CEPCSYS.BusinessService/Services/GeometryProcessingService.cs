using CEPCSYS.BusinessService.Interfaces;
using CEPCSYS.Geometry.Core;
using CEPCSYS.Image.Core;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using netDxf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CEPCSYS.BusinessService.Services
{
    public class GeometryProcessingService : IGeometryProcessingService
    {

        private readonly IDxfParser _dxfParser;
        private readonly IGeometryCalculator _geometryCalculator;
        private readonly IContourConnector _contourConnector;
        private readonly IRegionGenerator _regionGenerator;
        private readonly IPathGenerator _pathGenerator;
        private readonly ISliceLayerBuilder _sliceLayerBuilder;
        private readonly ISliceService _sliceService;
        public GeometryProcessingService(
             IDxfParser dxfParser,
            IGeometryCalculator geometryCalculator,
            IContourConnector contourConnector,
            IRegionGenerator regionGenerator,
            IPathGenerator pathGenerator,
            ISliceLayerBuilder sliceLayerBuilder,
            ISliceService sliceService)
        {
            _dxfParser = dxfParser;
            _geometryCalculator = geometryCalculator;
            _contourConnector = contourConnector;
            _regionGenerator = regionGenerator;
            _pathGenerator = pathGenerator;
            _sliceLayerBuilder = sliceLayerBuilder;
            _sliceService = sliceService;
        }




        #region 几何计算器（直接透传）
        public double PolygonArea(List<Vec2> poly) => _geometryCalculator.PolygonArea(poly);
        public Vec2 PolygonCentroid(List<Vec2> poly) => _geometryCalculator.PolygonCentroid(poly);
        public bool IsPointInPolygon(Vec2 point, List<Vec2> poly) => _geometryCalculator.IsPointInPolygon(point, poly);

        public List<Vec2> DiscretizeCircle(double cx, double cy, double radius, int segments = 64)
            => _geometryCalculator.DiscretizeCircle(cx, cy, radius, segments);
        public List<Vec2> DiscretizeArc(double cx, double cy, double radius, double startAngleDeg, double endAngleDeg, int segments = 24)
            => _geometryCalculator.DiscretizeArc(cx, cy, radius, startAngleDeg, endAngleDeg, segments);

        public Vec2 RotatePoint(Vec2 point, Vec2 center, double angleRad) => _geometryCalculator.RotatePoint(point, center, angleRad);
        public List<Vec2> TransformPolygon(List<Vec2> poly, Vec2 center, double angleRad) => _geometryCalculator.TransformPolygon(poly, center, angleRad);
        public List<Vec2> EnsureClosed(List<Vec2> poly) => _geometryCalculator.EnsureClosed(poly);

        public List<List<Vec2>> OffsetPolygon(List<Vec2> poly, double offset) => _geometryCalculator.OffsetPolygon(poly, offset);
        public List<List<Vec2>> ClipLinesToPolygon(List<List<Vec2>> lines, List<Vec2> clipPolygon)
            => _geometryCalculator.ClipLinesToPolygon(lines, clipPolygon);
        #endregion

        #region DXF 解析
        public Model2DEntity ExtractContours(DxfDocument dxf) => _dxfParser.ExtractContours(dxf);
        #endregion

        #region 轮廓连接
        public List<List<Vec2>> ConnectSegmentsToClosedContours(List<List<Vec2>> segments)
            => _contourConnector.ConnectSegmentsToClosedContours(segments);
        #endregion

        #region 区域生成
        public List<Region> GenerateRegions(Model2DEntity model) => _regionGenerator.GenerateRegions(model);
        #endregion

        #region 路径生成
        public List<PrintInstruction> GenerateInstructionsForRegion(Region region, PrintSettings settings)
            => _pathGenerator.GenerateInstructionsForRegion(region, settings);
        #endregion

        #region 切片层构建
        public SliceLayerEntity BuildSingleLayer(Model2DEntity model, PrintSettings settings)
            => _sliceLayerBuilder.BuildSingleLayer(model, settings);
        #endregion

        #region 3D 切片（预留）
        public List<SliceLayerEntity> SliceModel(Model3DEntity model, double layerHeight = 0.2)
            => _sliceService.SliceModel(model, layerHeight);
        #endregion
    }

}