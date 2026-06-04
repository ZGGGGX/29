using CEPCSYS.SharedKernel.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Converters
{
    // 自定义JSON转换器
    public class CameraFunctionConverter : JsonConverter<CameraFunction>
    {
        public override CameraFunction Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                // 数字形式：直接解析
                var value = reader.GetInt32();
                return (CameraFunction)value;
            }
            else if (reader.TokenType == JsonTokenType.String)
            {
                // 字符串形式：解析十六进制
                var hexString = reader.GetString();
                if (hexString.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                {
                    var value = Convert.ToInt32(hexString, 16);
                    return (CameraFunction)value;
                }
            }
            else if (reader.TokenType == JsonTokenType.StartArray)
            {
                // 数组形式：解析字符串数组
                reader.Read();
                CameraFunction functions = CameraFunction.None;

                while (reader.TokenType != JsonTokenType.EndArray)
                {
                    var functionName = reader.GetString();
                    functions |= ParseFunctionName(functionName);
                    reader.Read();
                }

                return functions;
            }

            return CameraFunction.None;
        }

        private CameraFunction ParseFunctionName(string name)
        {
            return name switch
            {
                "CanTakePhoto" => CameraFunction.CanTakePhoto,
                "CanRecord" => CameraFunction.CanRecord,
                "CanSetLight" => CameraFunction.CanSetLight,
                "CanSetCrossLine" => CameraFunction.CanSetCrossLine,
                "CanSetExposure" => CameraFunction.CanSetExposure,
                "CanSetGain" => CameraFunction.CanSetGain,
                "CanDealImage" => CameraFunction.CanDealImage,
                "CanZoom"=>CameraFunction.CanZoom,
                _ => CameraFunction.None
            };
        }

        public override void Write(
            Utf8JsonWriter writer,
            CameraFunction value,
            JsonSerializerOptions options)
        {
            writer.WriteNumberValue((int)value);
        }
    }
}


