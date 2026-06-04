using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.MultiValueConverters
{
    // MultiPrintHeadConverter.cs
    public class MultiPrintHeadConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            //return "测试文本";
            if (values[0] is not Workstation station || station.ActivePrintHead == null)
                return Binding.DoNothing;

            var head = station.WorkHeadType;

            object rawValue;
            switch (parameter?.ToString())
            {
                case "OperateMode":
                    // 再根据打印头具体类型获取操作模式值
                    switch (head)
                    {
                        case WorkHeadTypeEnum.DirectWritePrintHead:
                            DirectWritePrintHead directHead = GetWorkHead<DirectWritePrintHead>(station);
                            rawValue = directHead.OperaterModeAddr?.CurrentValue;
                            return ConvertToEnumDescription(rawValue,typeof(ZXOperateModeEnum));
                            break ;
                        case WorkHeadTypeEnum.InkjetPrintHead:
                            InkjetPrintHead inkjetHead = GetWorkHead<InkjetPrintHead>(station);
                            rawValue = inkjetHead.OperaterModeAddr?.CurrentValue;
                            return ConvertToEnumDescription(rawValue,typeof(PMOperateModeEnum));
                            break;
                        case WorkHeadTypeEnum.PiezoValvePrintHead:
                            //PiezoValvePrintHead piezotHead = GetWorkHead<PiezoValvePrintHead>(station);
                            //rawValue = 1;
                            //return ConvertToEnumDescription(rawValue);
                            return "正常模式";
                            break;
                        case WorkHeadTypeEnum.UVLight:
                            UVLight uvHead = GetWorkHead<UVLight>(station);
                            rawValue = uvHead.OperaterModeAddr?.CurrentValue;
                            return ConvertToEnumDescription(rawValue,typeof(CuringOperateModeEnum));
                            break;
                        case WorkHeadTypeEnum.NIRLight:
                            NIRLight nirHead = GetWorkHead<NIRLight>(station);
                            rawValue = nirHead.OperaterModeAddr?.CurrentValue;
                            return ConvertToEnumDescription(rawValue, typeof(CuringOperateModeEnum));
                            break;
                        default:
                            rawValue = 0;
                            break;
                    }
                    break;
                case "PPressure":
                    switch (head)
                    {
                        case WorkHeadTypeEnum.DirectWritePrintHead:
                            //return "aaa";
                            DirectWritePrintHead directHead = GetWorkHead<DirectWritePrintHead>(station);
                             rawValue = directHead.PPressurePVAddr?.CurrentValue;
                            return System.Convert.ToString(rawValue);
                        case WorkHeadTypeEnum.InkjetPrintHead:
                            InkjetPrintHead inkjetHead = GetWorkHead<InkjetPrintHead>(station);
                             rawValue = inkjetHead.PPressurePVAddr?.CurrentValue;
                            return System.Convert.ToString(rawValue);
                        case WorkHeadTypeEnum.PiezoValvePrintHead:
                            PiezoValvePrintHead piezotHead = GetWorkHead<PiezoValvePrintHead>(station);
                             rawValue = piezotHead.PPressurePVAddr ?.CurrentValue;
                            return System.Convert.ToString(rawValue);
                        default:
                            return " ";
                    }
                case "NPressure":
                    switch (head)
                    {
                        case WorkHeadTypeEnum.DirectWritePrintHead:
                            //return "aaa";
                            DirectWritePrintHead directHead = GetWorkHead<DirectWritePrintHead>(station);
                            rawValue = directHead.NPressurePVAddr?.CurrentValue;
                            return System.Convert.ToString(rawValue);
                        case WorkHeadTypeEnum.InkjetPrintHead:
                            InkjetPrintHead inkjetHead = GetWorkHead<InkjetPrintHead>(station);
                            rawValue = inkjetHead.NPressurePVAddr?.CurrentValue;
                            return System.Convert.ToString(rawValue);
                        case WorkHeadTypeEnum.PiezoValvePrintHead:
                            return " ";
                        default:
                            return " ";
                    }

                default:
                    return Binding.DoNothing;
            }

                return " ";

        }



        private string ConvertToEnumDescription(object value, Type enumType)

        {

            if (value == null) return "无数据";


            try

            {

                int intValue = System.Convert.ToInt32(value);

                var enumValue = Enum.ToObject(enumType, intValue);//数值转枚举类型


                var field = enumType.GetField(enumValue.ToString());//通过反射获取枚举值的FieldInfo

                return field?.GetCustomAttribute<DescriptionAttribute>()?.Description

                ?? enumValue.ToString();//如果枚举值有[Description]标记，返回描述文本；无返回枚举名

            }

            catch

            {

                return $"无效值: {value}";

            }

        }
        //private string ConvertToEnumDescription(object value,Type OPtypeEnum)
        //{
        //    try
        //    {
        //        var intValue = System.Convert.ToInt32(value);
        //        return ((OPtypeEnum)intValue) switch
        //        {
        //            OPtypeEnum.离线 => "离线",
        //            OPtypeEnum.正常模式 => "正常模式",
        //            OPtypeEnum.正压冲洗模式 => "正压冲洗",
        //            OPtypeEnum.负压冲洗模式 => "负压冲洗",
        //            _=> $"未知模式({intValue})"
        //        };
        //    }
        //    catch
        //    {
        //        return "无效数据";
        //    }
        //}

        public T GetWorkHead<T>(Workstation station) where T : WorkHead
        {
            return station.ActivePrintHead as T
                ?? throw new InvalidOperationException($"当前工位不是{typeof(T).Name}类型");
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
