using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using netDxf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>DXF 文件解析器</summary>
    public interface IDxfParser
    {
        Model2DEntity ExtractContours(DxfDocument dxf);
    }
}
