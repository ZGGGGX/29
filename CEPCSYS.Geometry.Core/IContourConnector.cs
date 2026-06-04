using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>轮廓连接服务：将散乱线段连接成闭合多边形</summary>
    public interface IContourConnector
    {
        List<List<Vec2>> ConnectSegmentsToClosedContours(List<List<Vec2>> segments);
    }
}
