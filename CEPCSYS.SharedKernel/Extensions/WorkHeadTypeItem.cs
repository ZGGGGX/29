using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Extensions
{
    public class WorkHeadTypeItem
    {
        public WorkHeadTypeEnum Value { get; set; }
        public string Description { get; set; }

        //public WorkHeadTypeItem(WorkHeadTypeEnum value)
        //{
        //    Value= value;
        //    Description= value.GetDescription(); // 使用扩展方法获取描述
        //}
    }
   
}
