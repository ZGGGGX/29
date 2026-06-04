using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>切片层构建器（2D 模型 → 单层打印层）</summary>
    public interface ISliceLayerBuilder
    {
        SliceLayerEntity BuildSingleLayer(Model2DEntity model, PrintSettings settings);
    }
}
