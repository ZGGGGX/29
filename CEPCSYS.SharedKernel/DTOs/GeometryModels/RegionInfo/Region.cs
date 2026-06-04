
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{

    //区域划分的结果是 List<Region>


    //构建区域链表   （包含外边界+孔洞列表） 外边界-孔洞 ==该区域    <id,该区域>
    public class Region
        {
            public int Id { get; set; }                   // 唯一编号

            //外壳路径（轮廓偏置）：从外边界向内逐圈偏移，制造多层壁厚。
            public List<Vec2> OuterBoundary { get; set; }

            //填充路径（内部填充）：在内外边界之间的区域内生成网格/平行线等。
            public List<List<Vec2>> Holes { get; set; } = new List<List<Vec2>>();
        }
    
}
