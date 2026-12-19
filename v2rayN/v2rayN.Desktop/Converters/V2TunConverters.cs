using System.Text.RegularExpressions;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace v2rayN.Desktop.Converters;

/// <summary>
/// Maps profile IpInfo / Remarks (country flag emoji, ISO code, or country name) to a bundled flag PNG.
/// Values: [0] = IpInfo, [1] = Remarks.
/// </summary>
public class FlagImageConverter : IMultiValueConverter
{
    private static readonly Dictionary<string, Bitmap?> Cache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Regex IpCountryRegex = new(@"\(([A-Za-z]{2})\)", RegexOptions.Compiled);
    private static readonly Regex LeadingCodeRegex = new(@"^([A-Za-z]{2})(?=\s|[•·\-:|]|$)", RegexOptions.Compiled);

    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        var ipInfo = values.Count > 0 ? values[0] as string : null;
        var remarks = values.Count > 1 ? values[1] as string : null;

        var code = ExtractFromRemarks(remarks) ?? ExtractFromIpInfo(ipInfo);
        if (string.IsNullOrEmpty(code))
        {
            return null;
        }

        var key = code.ToLowerInvariant();
        if (Cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        Bitmap? image = null;
        try
        {
            var uri = new Uri($"avares://v2rayN/Assets/Flags/{key}.png");
            using var stream = AssetLoader.Open(uri);
            image = new Bitmap(stream);
        }
        catch
        {
            image = null;
        }

        Cache[key] = image;
        return image;
    }

    private static string? ExtractFromIpInfo(string? ipInfo)
    {
        if (string.IsNullOrWhiteSpace(ipInfo))
        {
            return null;
        }
        var match = IpCountryRegex.Match(ipInfo);
        if (match.Success)
        {
            var code = match.Groups[1].Value.ToUpperInvariant();
            if (CountryNameMap.CodeToName.ContainsKey(code))
            {
                return code;
            }
        }
        var trimmed = ipInfo.Trim();
        if (trimmed.Length == 2 && trimmed.All(char.IsLetter) && CountryNameMap.CodeToName.ContainsKey(trimmed.ToUpperInvariant()))
        {
            return trimmed.ToUpperInvariant();
        }
        return null;
    }

    private static string? ExtractFromRemarks(string? remarks)
    {
        if (string.IsNullOrWhiteSpace(remarks))
        {
            return null;
        }

        var codePoints = new List<int>(remarks.Length);
        for (var i = 0; i < remarks.Length; i++)
        {
            if (char.IsHighSurrogate(remarks[i]) && i + 1 < remarks.Length && char.IsLowSurrogate(remarks[i + 1]))
            {
                codePoints.Add(char.ConvertToUtf32(remarks[i], remarks[i + 1]));
                i++;
            }
            else
            {
                codePoints.Add(remarks[i]);
            }
        }
        for (var i = 0; i + 1 < codePoints.Count; i++)
        {
            var c1 = codePoints[i];
            var c2 = codePoints[i + 1];
            if (c1 >= 0x1F1E6 && c1 <= 0x1F1FF && c2 >= 0x1F1E6 && c2 <= 0x1F1FF)
            {
                return new string(new[]
                {
                    (char)('A' + (c1 - 0x1F1E6)),
                    (char)('A' + (c2 - 0x1F1E6))
                });
            }
        }

        var trimmed = remarks.TrimStart();
        var codeMatch = LeadingCodeRegex.Match(trimmed);
        if (codeMatch.Success)
        {
            var code = codeMatch.Groups[1].Value.ToUpperInvariant();
            if (CountryNameMap.CodeToName.ContainsKey(code))
            {
                return code;
            }
        }

        foreach (var (name, code) in CountryNameMap.NamesByLength)
        {
            if (trimmed.StartsWith(name, StringComparison.OrdinalIgnoreCase))
            {
                return code;
            }
        }
        foreach (var alias in CountryNameMap.NameAliases)
        {
            if (trimmed.StartsWith(alias.Key, StringComparison.OrdinalIgnoreCase))
            {
                return alias.Value;
            }
        }

        var lower = trimmed.ToLowerInvariant();
        foreach (var (name, code) in CountryNameMap.NamesByLength)
        {
            if (name.Length >= 4 && lower.Contains(name.ToLowerInvariant()))
            {
                return code;
            }
        }
        return null;
    }
}

/// <summary>
/// Removes leading flag emoji / redundant country-code prefix from Remarks for display.
/// </summary>
public class RemarksTextConverter : IValueConverter
{
    private static readonly Regex CodeThenTextRegex = new(@"^([A-Za-z]{2})\s+(.+)$", RegexOptions.Compiled);

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value as string ?? string.Empty;
        var index = 0;
        while (index < text.Length)
        {
            var start = index;
            int codePoint;
            if (char.IsHighSurrogate(text[index]) && index + 1 < text.Length && char.IsLowSurrogate(text[index + 1]))
            {
                codePoint = char.ConvertToUtf32(text[index], text[index + 1]);
                index += 2;
            }
            else
            {
                codePoint = text[index];
                index++;
            }
            if (codePoint >= 0x1F1E6 && codePoint <= 0x1F1FF)
            {
                continue;
            }
            if (codePoint < 0x10000 && char.IsWhiteSpace((char)codePoint))
            {
                continue;
            }
            index = start;
            break;
        }
        var rest = text[index..].TrimStart();

        var match = CodeThenTextRegex.Match(rest);
        if (match.Success)
        {
            var code = match.Groups[1].Value.ToUpperInvariant();
            var remainder = match.Groups[2].Value;
            if (CountryNameMap.CodeToName.TryGetValue(code, out var name)
                && remainder.StartsWith(name, StringComparison.OrdinalIgnoreCase))
            {
                rest = remainder;
            }
            else if (CountryNameMap.NameAliases.TryGetValue(match.Groups[1].Value, out var aliasCode)
                && CountryNameMap.CodeToName.TryGetValue(aliasCode, out var aliasName)
                && remainder.StartsWith(aliasName, StringComparison.OrdinalIgnoreCase))
            {
                rest = remainder;
            }
        }

        return rest;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}

/// <summary>
/// Produces labels like "VLESS / TCP" from ConfigType + Network.
/// </summary>
public class ProtocolSummaryConverter : IMultiValueConverter
{
    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        var configType = values.Count > 0 && values[0] is EConfigType type ? type : default;
        var network = values.Count > 1 ? values[1] as string : null;

        var proto = configType switch
        {
            EConfigType.Shadowsocks => "SHADOWSOCKS",
            EConfigType.WireGuard => "WIREGUARD",
            EConfigType.Hysteria2 => "HYSTERIA2",
            EConfigType.Anytls => "ANYTLS",
            EConfigType.TUIC => "TUIC",
            EConfigType.VMess => "VMESS",
            EConfigType.VLESS => "VLESS",
            EConfigType.Trojan => "TROJAN",
            EConfigType.Custom => "CUSTOM",
            EConfigType.Outbound => "OUTBOUND",
            EConfigType.PolicyGroup => "POLICY GROUP",
            EConfigType.ProxyChain => "PROXY CHAIN",
            _ => configType.ToString().ToUpperInvariant()
        };

        if (configType is EConfigType.Custom or EConfigType.Outbound or EConfigType.PolicyGroup or EConfigType.ProxyChain)
        {
            return proto;
        }

        return $"{proto} / {MapTransport(network)}";
    }

    private static string MapTransport(string? network)
    {
        return (network ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "" or "raw" or "tcp" => "TCP",
            "ws" or "websocket" => "WS",
            "grpc" or "gun" => "gRPC",
            "kcp" or "mkcp" => "mKCP",
            "httpupgrade" => "HTTPUPGRADE",
            "splithttp" or "xhttp" => "XHTTP",
            "h2" => "H2",
            "http" => "HTTP",
            "quic" => "QUIC",
            var other => other.ToUpperInvariant()
        };
    }
}

/// <summary>
/// Formats DelayVal ("94") as "94ms"; empty for unknown/non-positive delays.
/// </summary>
public class DelayTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (!int.TryParse(value?.ToString(), out var delay) || delay <= 0)
        {
            return string.Empty;
        }
        return $"{delay}ms";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}

/// <summary>
/// Latency colour: green for good, amber for medium, red for bad/unknown.
/// </summary>
public class DelayBrushConverter : IValueConverter
{
    private static readonly IBrush Good = new ImmutableSolidColorBrush(Color.FromRgb(0x7C, 0xE3, 0x8B));
    private static readonly IBrush Mid = new ImmutableSolidColorBrush(Color.FromRgb(0xF5, 0xC4, 0x51));
    private static readonly IBrush Bad = new ImmutableSolidColorBrush(Color.FromRgb(0xF0, 0x6B, 0x6B));
    private static readonly IBrush Muted = new ImmutableSolidColorBrush(Color.FromRgb(0x6E, 0x6E, 0x76));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var delay = 0;
        if (value is int i)
        {
            delay = i;
        }
        else
        {
            int.TryParse(value?.ToString(), out delay);
        }

        return delay switch
        {
            <= 0 => Muted,
            <= 500 => Good,
            <= 1000 => Mid,
            _ => Bad
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}

/// <summary>
/// Unix timestamp (seconds or milliseconds) to local "dd.MM.yyyy HH:mm".
/// </summary>
public class TimestampToDateConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        long timestamp = 0;
        if (value is long l)
        {
            timestamp = l;
        }
        else if (value is int i)
        {
            timestamp = i;
        }
        else
        {
            long.TryParse(value?.ToString(), out timestamp);
        }

        if (timestamp <= 0)
        {
            return string.Empty;
        }
        if (timestamp > 10_000_000_000L)
        {
            timestamp /= 1000;
        }

        try
        {
            return DateTimeOffset.FromUnixTimeSeconds(timestamp).ToLocalTime()
                .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
        }
        catch
        {
            return string.Empty;
        }
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}

/// <summary>
/// Returns true when the value is a non-empty string or a positive number.
/// </summary>
public class NonEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            null => false,
            string s => !string.IsNullOrWhiteSpace(s),
            long l => l > 0,
            int i => i > 0,
            _ => true
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}

/// <summary>
/// Returns true when the value is zero / empty (used to show an empty-state hint).
/// </summary>
public class ZeroToTrueConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            null => true,
            int i => i == 0,
            long l => l == 0,
            string s => string.IsNullOrEmpty(s),
            System.Collections.ICollection c => c.Count == 0,
            _ => false
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}

/// <summary>
/// Negates a boolean value.
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool b ? !b : true;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool b ? !b : false;
    }
}

/// <summary>
/// Resolves an icon name (see <see cref="Common.V2Icons"/>) to a StreamGeometry for PathIcon.
/// </summary>
public class IconGeometryConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Common.V2Icons.Get(value?.ToString());
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindingOperations.DoNothing;
    }
}
