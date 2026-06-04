
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{
    /// <summary>
    /// 完整的打印任务实体，管理所有层以及全局输入信息。
    /// </summary>
    public class PrintJobEntity
    {
        /// <summary>任务名称</summary>
        public string JobName { get; set; } = "";

        // 输入模型（二选一）
        public Model2DEntity Model2D { get; set; }
        public Model3DEntity Model3D { get; set; }

        /// <summary>判断当前是2D还是3D模式</summary>
        public bool Is2D => Model2D != null;

        /// <summary>所有层的路径规划结果</summary>
        public List<SliceLayerEntity> Layers { get; set; } = new();

        /// <summary>全局工艺参数（会被赋值到每一层）</summary>
        public PrintSettings GlobalParameters { get; set; } = new();
    }
}
