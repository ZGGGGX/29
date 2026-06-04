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
    public class RegionGenerator : IRegionGenerator
    {
        private readonly IGeometryCalculator _geometry;

        public RegionGenerator(IGeometryCalculator geometry) => _geometry = geometry;

        public List<Region> GenerateRegions(Model2DEntity model)
        {
            var allContours = model.OuterContours;
            if (allContours == null || allContours.Count == 0)
                return new List<Region>();

            // 计算每个轮廓的面积和质心，按面积降序排序
            var infos = allContours.Select(c => new
            {
                Contour = c,
                Area = Math.Abs(_geometry.PolygonArea(c)),
                Centroid = _geometry.PolygonCentroid(c)
            }).OrderByDescending(i => i.Area).ToList();

            var regions = new List<Region>();
            int nextId = 1;
            var contourToRegion = new Dictionary<List<Vec2>, Region>();

            foreach (var info in infos)
            {
                var region = new Region { Id = nextId++, OuterBoundary = info.Contour, Holes = new List<List<Vec2>>() };
                regions.Add(region);
                contourToRegion[info.Contour] = region;
            }

            // 建立包含关系
            foreach (var info in infos)
            {
                var current = info.Contour;
                var centroid = info.Centroid;
                // 找出所有面积比当前大且质心在其内部的外轮廓
                var candidates = infos.Where(c => c.Area > info.Area && _geometry.IsPointInPolygon(centroid, c.Contour)).ToList();
                if (candidates.Any())
                {
                    var parent = candidates.OrderBy(c => c.Area).First();
                    var parentRegion = contourToRegion[parent.Contour];
                    if (!parentRegion.Holes.Any(h => ReferenceEquals(h, current) || ArePolygonsEqual(h, current)))
                        parentRegion.Holes.Add(current);
                }
            }

            return regions;
        }

        private bool ArePolygonsEqual(List<Vec2> a, List<Vec2> b)
        {
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
                if (Math.Abs(a[i].X - b[i].X) > 1e-6 || Math.Abs(a[i].Y - b[i].Y) > 1e-6)
                    return false;
            return true;
        }
    }
}
