using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace DynamicThemeColor.Model;

[JsonConverter(typeof(StringEnumConverter))]
public enum BrushType {
    [EnumMember(Value = "hex")] Hex,
    [EnumMember(Value = "transparent")] Transparent,
    [EnumMember(Value = "material")] Material,
    [EnumMember(Value = "variable")] Variable,
}
