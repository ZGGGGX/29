using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.RtcpModels
{


        // 设备类型枚举

        public enum ToolHeadType
        {
            Station,    // 工位（可以有多个）
            Probe,      // 探针（通常一个）
            Camera      // 相机（通常一个）
        }

        // 坐标基类
        public class Point2D
        {
            public double X { get; set; }
            public double Y { get; set; }
        }

        public class Point3D : Point2D
        {
            public double Z { get; set; }
        }

        // 各类数据组（对应表格各行）
        public class CalibrationData : Point2D { }                // 标定数据（只有X,Y）
        public class WorkOffsetData : Point3D { }                 // 工件坐标（X,Y,Z）
        public class RtcpData : Point3D { }                       // RTCP坐标（X,Y,Z）
        public class MacroNumbers                                  // 宏变量编号
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Z { get; set; }
        }

    // 设备基类
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
    [JsonDerivedType(typeof(Station), typeDiscriminator: "Station")]
    [JsonDerivedType(typeof(Probe), typeDiscriminator: "Probe")]
    [JsonDerivedType(typeof(Camera), typeDiscriminator: "Camera")]
    public abstract class ToolHead
        {

            public ToolHeadType Type { get; set; }
            public string Name { get; set; }   // 显示名称，如 "T1", "探针", "相机"
        //    public virtual void Initialize(string configFile)
        //    {

        //        // 2、读取配置文件
        //        var json = File.ReadAllText(configFile);

        //        // 3、调用派生类的具体配置方法
        //        LoadConfiguration(json);
        //    }
        //protected abstract void LoadConfiguration( string json);
    }

    // 工位实现
    public class Station : ToolHead
    {
        public CalibrationData Calibration { get; set; }
        public WorkOffsetData WorkOffset { get; set; }
        public RtcpData Rtcp { get; set; }
        public MacroNumbers Macros { get; set; }

        public Station()
        {
            Type = ToolHeadType.Station;
        }
        //protected override void LoadConfiguration(string json)
        //{

        //    Station _CurToolHead = JsonSerializer.Deserialize<Station>(json)
        //        ?? throw new InvalidOperationException("Station配置反序列化失败");


        //    Calibration = _CurToolHead.Calibration;
        //    WorkOffset = _CurToolHead.WorkOffset;
        //    Rtcp = _CurToolHead.Rtcp;
        //    Macros = _CurToolHead.Macros;
        //}

    }
        // 探针实现
        public class Probe : ToolHead
        {
            public CalibrationData Calibration { get; set; }
            public WorkOffsetData WorkOffset { get; set; }
            public RtcpData Rtcp { get; set; }
            // 探针可能没有宏变量，如果有可添加

            public Probe()
            {
                Type = ToolHeadType.Probe;
            }
            
        }

        // 相机实现
        public class Camera : ToolHead
        {
            public WorkOffsetData WorkOffset { get; set; }
            // 相机可能只有工件坐标，如有其他可扩展

            public Camera()
            {
                Type = ToolHeadType.Camera;
            }
            //protected override void LoadConfiguration(string json)
            //{

            //    Camera _CurToolHead = JsonSerializer.Deserialize<Camera>(json)
            //        ?? throw new InvalidOperationException("Camera配置反序列化失败");
            //    WorkOffset = _CurToolHead.WorkOffset;
            //}
        }

       
    
}
