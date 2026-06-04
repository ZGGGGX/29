using CEPCSYS.Geometry.Core;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Service
{
    public class SliceService : ISliceService
    {
        public List<SliceLayerEntity> SliceModel(Model3DEntity model, double layerHeight = 0.2)
        {
            // 3D 切片暂未实现
            return new List<SliceLayerEntity>();
        }
    }
}
