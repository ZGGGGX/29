using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>3D 模型切片服务（扩展用）</summary>
    public interface ISliceService
    {
        List<SliceLayerEntity> SliceModel(Model3DEntity model, double layerHeight = 0.2);
    }
}
