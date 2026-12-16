using System;

try
{
    var local = TimeZoneInfo.Local;
    Console.WriteLine("Local zone " + local.Id);
    var china = TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai");
    var ny = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
    var winter = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);
    var summer = winter.AddMonths(6);
    if (china.GetUtcOffset(winter) != TimeSpan.FromHours(8)) return 1;
    if (ny.GetUtcOffset(winter) != TimeSpan.FromHours(-5) || ny.GetUtcOffset(summer) != TimeSpan.FromHours(-4)) return 2;
    Console.WriteLine("IANA offsets and DST OK");
    Environment.SetEnvironmentVariable("TZ", "Asia/Shanghai");
    TimeZoneInfo.ClearCachedData();
    if (TimeZoneInfo.Local.Id != china.Id || winter.ToLocalTime().Hour != 20) return 3;
    Console.WriteLine("TZ override OK");
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.ToString());
    return 4;
}
