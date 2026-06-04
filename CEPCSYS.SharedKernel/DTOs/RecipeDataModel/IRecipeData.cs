using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.RecipeDataModel
{
    public interface IRecipeData
    {
        int ID { get; set; }
        string RecipeName { get; set; }
        string Comments { get; set; }
        DateTime SaveTime { get; set; }
        string FilePath { get; set; }
        /// <summary>
        /// 显示详情
        /// </summary>
        string GetDetailInfo();

    }
}
