using System;
using System.Text.Json.Serialization;
using Serpapi.Core.Enum;

namespace Serpapi.Models.Enums;

/// <summary>
/// Response format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputRunSearch>))]
public sealed class OutputRunSearch : OpenStringEnum<OutputRunSearch>
{
    private OutputRunSearch(string value) : base(value)
    {
    }

    public static readonly OutputRunSearch Json = new("json");

    public static readonly OutputRunSearch Html = new("html");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onHtml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Html => onHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onHtml, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Html) onHtml();
        else otherwise(Value);
    }
}
