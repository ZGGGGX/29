
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels
{

    public enum CoordinateType
    {
        Machine,    // 机械坐标（偏移为0）
        G54,
        G55,
        G56,
        G57
        // 可继续扩展 G58, G59 等
    }

    public class CoordinateSystemModel:BindableBase
    {
        // 字典：坐标系类型 -> 该坐标系下各轴的偏移量
        private Dictionary<CoordinateType, AxisOffset> _offsets;

        public IEnumerable<CoordinateType> AllCoordinateTypes => _offsets.Keys;
        private CoordinateType _activeSystem;
        public CoordinateType ActiveSystem
        {
            get => _activeSystem;
            set { SetProperty(ref _activeSystem, value); }
        }

       

        public double GetOffset(CoordinateType type, AxisEnum axis)
        {
            return _offsets[type].GetValue(axis);
        }
        public double GetCurrentOffset(AxisEnum axis)
        { 
            return GetOffset(ActiveSystem, axis); 
        }

        public CoordinateSystemModel(List<CoordinateSystemOffsetConfig> configs)
        {
           
            _offsets = new Dictionary<CoordinateType, AxisOffset>();
            foreach (var config in configs)
            {
                var axisOffset = new AxisOffset(isFixedZero: false);
                // 从 CommunicateData[] Offsets 中读取每个轴的宏地址并获取当前值
                for (int i = 0; i < config.OffsetMacros.Length && i < Enum.GetValues<AxisEnum>().Length; i++)
                {
                    var axis = (AxisEnum)i;
                    var commData = config.OffsetMacros[i];
                    if (commData != null && int.TryParse(commData.HardwareAddrCode, out int macro))
                    {
                        
                        axisOffset.SetValue(axis, 0);
                    }
                }
                _offsets[config.CoordType] = axisOffset;
            }
            // 添加机械坐标系（偏移固定为0，不可修改）
            _offsets[CoordinateType.Machine] = new AxisOffset(isFixedZero: true);
            ActiveSystem = CoordinateType.Machine; // 或其他默认值
        }

    }
}
