using System;
using System.Text.Json.Serialization;
using Serpapi.Core.Enum;

namespace Serpapi.Models.Enums;

/// <summary>
/// Device type to emulate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceRunSearch>))]
public sealed class DeviceRunSearch : OpenStringEnum<DeviceRunSearch>
{
    private DeviceRunSearch(string value) : base(value)
    {
    }

    public static readonly DeviceRunSearch Desktop = new("desktop");

    public static readonly DeviceRunSearch Tablet = new("tablet");

    public static readonly DeviceRunSearch Mobile = new("mobile");

    public TResult Match<TResult>(Func<TResult> onDesktop,
        Func<TResult> onTablet,
        Func<TResult> onMobile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Desktop => onDesktop(),
            _ when this == Tablet => onTablet(),
            _ when this == Mobile => onMobile(),
            _ => otherwise(Value)
        };

    public void Match(Action onDesktop, Action onTablet, Action onMobile, Action<string> otherwise)
    {
        if (this == Desktop) onDesktop();
        else if (this == Tablet) onTablet();
        else if (this == Mobile) onMobile();
        else otherwise(Value);
    }
}
