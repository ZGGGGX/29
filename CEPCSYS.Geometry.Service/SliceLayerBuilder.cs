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
    public class SliceLayerBuilder : ISliceLayerBuilder
    {
        private readonly IRegionGenerator _regionGenerator;
        private readonly IPathGenerator _pathGenerator;

        public SliceLayerBuilder(IRegionGenerator regionGenerator, IPathGenerator pathGenerator)
        {
            _regionGenerator = regionGenerator;
            _pathGenerator = pathGenerator;
        }

        public SliceLayerEntity BuildSingleLayer(Model2DEntity model, PrintSettings settings)
        {
            var regions = _regionGenerator.GenerateRegions(model);
            var layer = new SliceLayerEntity
            {
                LayerIndex = 0,
                ZHeight = 0,
                LayerThickness = settings.LayerHeight,
                Parameters = settings,
                Regions = new List<RegionPaths>()
            };

            foreach (var region in regions)
            {
                var instructions = _pathGenerator.GenerateInstructionsForRegion(region, settings);
                layer.Regions.Add(new RegionPaths
                {
                    RegionId = region.Id,
                    Boundary = region.OuterBoundary,
                    Instructions = instructions
                });
            }

            return layer;
        }
    }
}
