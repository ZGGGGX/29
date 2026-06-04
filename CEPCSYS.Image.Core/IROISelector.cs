using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    //// ROI 选择
    public interface IROISelector
    {

        /// <summary>
        /// 在图像上交互选择ROI区域
        /// </summary>
        Task<Rect?> SelectROIAsync(Mat image);
    }
}
