
using Prism.Events;
using System.ComponentModel;
using System.Windows.Media;



namespace CEPCSYS.SharedKernel.Events
{
    public class FrameUpdateEvent:PubSubEvent<FrameCapturedEventArgs>
    {
    }



    public class FrameCapturedEventArgs : EventArgs
    {
        public string HardwareId { get; set; }
      
        public IntPtr FrameDataPointer { get; set; }  // 图像数据指针
        public int Width { get; set; }                // 图像宽度
        public int Height { get; set; }               // 图像高度
        public PixelFormat PixelFormat { get; set; }  // 像素格式
        public int Stride { get; set; }               // 每行字节数
        public int BufferSize { get; set; }           // 缓冲区总大小
        //public bool NeedRotate { get; set; }          // 是否需要旋转
        public long Timestamp { get; set; }           // 时间戳（用于帧序管理）


        


        
        public FrameCapturedEventArgs(string hardwareId, IntPtr dataPointer,
                             int width, int height, PixelFormat pixelFormat,
                             int stride, int bufferSize, long ticks)
                             //bool needRotate = false)
        {
            HardwareId = hardwareId;
            FrameDataPointer = dataPointer;
            Width = width;
            Height = height;
            PixelFormat = pixelFormat;
            Stride = stride;
            BufferSize = bufferSize;
            //NeedRotate = needRotate;
            Timestamp = DateTime.UtcNow.Ticks;
        }
    }

   
}
