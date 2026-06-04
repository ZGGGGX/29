using CEPCSYS.SharedKernel.DTOs.CNCHelper.RtcpModels;
using CEPCSYS.SharedKernel.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.ToolModels
{

    // 可以在 ToolTypeEnum 上添加 Description 特性
    public enum ToolTypeEnum
    {
        [Description("打印头 (无半径)")]
        PrintHead = 0,
        [Description("激光 (需半径)")]
        Laser = 1,
        [Description("探针 (需半径)")]
        Probe = 2,
    }


    /// <summary>
    /// 工位刀具标定数据实体（工位号即刀具号）
    /// </summary>
    public class ToolData : INotifyPropertyChanged
    {
        


        private int _stationId;          // 工位号==刀具号 T#
        public int StationId
        {
            get => _stationId;
            set { _stationId = value; OnPropertyChanged(); }
        }

        private ToolTypeEnum _toolType;        // 工具类型：打印头、探针、激光
        public ToolTypeEnum ToolType
        {
            get => _toolType;
            set { _toolType = value; OnPropertyChanged();
                OnPropertyChanged(nameof(NeedRadius));
                    }
        }

        private double _standardBlockRadius;   // 标准块半径（mm），仅探针/激光需要，打印头忽略
        public double StandardBlockRadius
        {
            get => _standardBlockRadius;
            set { _standardBlockRadius = value; OnPropertyChanged(); }
        }


        // 标定中心点显示文本
        public string CalibCenterDisplay
        {
            get
            {
                if (CalibCenterX.HasValue && CalibCenterY.HasValue && CalibCenterZ.HasValue)
                    return $"X:{CalibCenterX.Value:F3}  Y:{CalibCenterY.Value:F3}  Z:{CalibCenterZ.Value:F3}";
                else
                    return "未记录";
            }
        }

        // 刀具最终位置显示文本
        public string ToolFinalDisplay
        {
            get
            {
                if (ToolFinalX.HasValue && ToolFinalY.HasValue && ToolFinalZ.HasValue)
                    return $"X:{ToolFinalX.Value:F3}  Y:{ToolFinalY.Value:F3}  Z:{ToolFinalZ.Value:F3}";
                else
                    return "未记录";
            }
        }

        // 相机中心位置显示文本（只有X,Y）
        public string CameraCenterDisplay
        {
            get
            {
                if (CameraCenterX.HasValue && CameraCenterY.HasValue)
                    return $"X:{CameraCenterX.Value:F3}  Y:{CameraCenterY.Value:F3}";
                else
                    return "未记录";
            }
        }

        // ========== 标定执行结果（中间数据） ==========
        // 1. 标定程序执行后计算出的中心点坐标（标准块中心 或 十字中心）机械坐标
        private double? _calibCenterX;
        private double? _calibCenterY;
        private double? _calibCenterZ;
        public double? CalibCenterX { get => _calibCenterX; 
            set { _calibCenterX = value; OnPropertyChanged();
                OnPropertyChanged(nameof(CalibCenterDisplay));
            } 
        }
        public double? CalibCenterY { get => _calibCenterY; 
            set { _calibCenterY = value; OnPropertyChanged();
                OnPropertyChanged(nameof(CalibCenterDisplay));
            }
        }
        public double? CalibCenterZ { get => _calibCenterZ; 
            set { _calibCenterZ = value; OnPropertyChanged();
                OnPropertyChanged(nameof(CalibCenterDisplay));
            } }

        // 2. 标定程序执行后刀具最后停留的位置（可能是接触点，也可能是移动至中心后的位置，可选）
        private double? _toolFinalX;
        private double? _toolFinalY;
        private double? _toolFinalZ;
        public double? ToolFinalX { get => _toolFinalX; 
            set { _toolFinalX = value; OnPropertyChanged();
                OnPropertyChanged(nameof(ToolFinalDisplay));
            } }
        public double? ToolFinalY { get => _toolFinalY; 
            set { _toolFinalY = value; OnPropertyChanged();
                OnPropertyChanged(nameof(ToolFinalDisplay));
            } }
        public double? ToolFinalZ { get => _toolFinalZ; 
            set { _toolFinalZ = value; OnPropertyChanged();
                OnPropertyChanged(nameof(ToolFinalDisplay));
            } }

        // 3. 相机对准中心（标准块中心或十字中心）时相机的位置（机械坐标，只有X,Y）
        private double? _cameraCenterX;
        private double? _cameraCenterY;
        public double? CameraCenterX { get => _cameraCenterX; 
            set { _cameraCenterX = value; OnPropertyChanged(); 
                OnPropertyChanged(nameof(CameraCenterDisplay));
            } }
        public double? CameraCenterY { get => _cameraCenterY; 
            set { _cameraCenterY = value; OnPropertyChanged();
                OnPropertyChanged(nameof(CameraCenterDisplay));
            } }

        // 可选：相机对准时的高度（Z轴，有些相机有独立Z）
        private double? _cameraCenterZ;
        public double? CameraCenterZ { get => _cameraCenterZ; 
            set { _cameraCenterZ = value; OnPropertyChanged(); 
                OnPropertyChanged(nameof(CameraCenterDisplay));
            } }

        // ========== 最终补偿值 ==========
        private double _rtcpX;
        private double _rtcpY;
        private double _rtcpZ;
        public double RtcpX { get => _rtcpX; set { _rtcpX = value; OnPropertyChanged(); } }
        public double RtcpY { get => _rtcpY; set { _rtcpY = value; OnPropertyChanged(); } }
        public double RtcpZ { get => _rtcpZ; set { _rtcpZ = value; OnPropertyChanged(); } }

        // ========== 辅助属性 ==========
        // 标定时间戳，便于追溯
        private DateTime? _calibrationTime;
        public DateTime? CalibrationTime
        {
            get => _calibrationTime;
            set { _calibrationTime = value; OnPropertyChanged(); }
        }

      

        // ========== 便捷属性：判断是否需要半径 ==========
        public bool NeedRadius => ToolType == ToolTypeEnum.Probe || ToolType == ToolTypeEnum.Laser;

        // 宏变量基址（只读，根据工位号计算）
        public int MacroBaseAddress => 540 + (StationId - 1) * 3;

       
        // ========== 计算方法 ==========
        /// <summary>
        /// 根据记录的原始数据计算RTCP补偿值。
        /// 公式：补偿值 = 刀具最终位置 - 相机中心位置（相机中心优先用记录的，否则用标定中心）
        /// </summary>
      
        public void CalculateCompensation()
        {
            if (!ToolFinalX.HasValue || !CalibCenterX.HasValue)
                return;

            // 相机中心点：优先使用 CameraCenter，若为空则使用 CalibCenter
            double camX = CameraCenterX ?? CalibCenterX.Value;
            double camY = CameraCenterY ?? CalibCenterY.Value;
            double camZ = CalibCenterZ.Value;

            RtcpX = ToolFinalX.Value - camX;
            RtcpY = ToolFinalY.Value - camY;
            RtcpZ = ToolFinalZ.Value - camZ;

            CalibrationTime = DateTime.Now;
        }

        // 重置当前工位的所有标定数据（保留工位号和类型）
        public void Reset()
        {

            StandardBlockRadius = 0;
            CalibCenterX = CalibCenterY = CalibCenterZ = null;
            ToolFinalX = ToolFinalY = ToolFinalZ = null;
            CameraCenterX = CameraCenterY = null;
            RtcpX = RtcpY = RtcpZ = 0;
            CalibrationTime = null;
           
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
