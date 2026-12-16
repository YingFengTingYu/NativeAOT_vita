using System;
using System.Globalization;

try
{
    if (!TimeZoneInfo.TryConvertIanaIdToWindowsId("Asia/Shanghai", out var windows) ||
        windows != "China Standard Time") return 1;
    if (!TimeZoneInfo.TryConvertWindowsIdToIanaId(windows, "CN", out var iana) ||
        iana != "Asia/Shanghai") return 2;
    var zone = TimeZoneInfo.FindSystemTimeZoneById(windows);
    var local = TimeZoneInfo.ConvertTimeFromUtc(new DateTime(2026, 12, 16, 18, 15, 0, DateTimeKind.Utc), zone);
    var zh = CultureInfo.GetCultureInfo("zh-CN");
    string value = local.ToString("yyyy年M月d日 HH:mm", zh);
    if (value != "2026年12月17日 02:15") return 3;
    Console.WriteLine("Windows/IANA round trip OK " + value);
    var compare = CultureInfo.GetCultureInfo("fr-FR").CompareInfo;
    const string text = "Le café, un CAFÉ";
    if (compare.IndexOf(text, "CAFE", CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) != 3 ||
        compare.LastIndexOf(text, "cafe", CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) != 12) return 4;
    Console.WriteLine("ICU search OK");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.ToString());
    return 5;
}
