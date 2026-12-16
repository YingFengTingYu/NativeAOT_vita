using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;

try
{
    var workers = new Task<string>[4];
    for (int i = 0; i < workers.Length; i++)
        workers[i] = Task.Run(() => "i".ToUpper(CultureInfo.GetCultureInfo("tr-TR")));
    if (!Task.WaitAll(workers, TimeSpan.FromSeconds(10))) return 8;
    foreach (var task in workers)
        if (task.Result != "İ") return 9;
    Console.WriteLine("Concurrent ICU OK");
    var zh = CultureInfo.GetCultureInfo("zh-CN");
    var text = new DateTime(2026, 12, 17).ToString("D", zh);
    Console.WriteLine("Chinese date " + text);
    if (!text.Contains("年") || !text.Contains("月") || !text.Contains("日")) return 1;
    var de = CultureInfo.GetCultureInfo("de-DE");
    string amount = 1234.5m.ToString("N2", de);
    if (amount != "1.234,50" || decimal.Parse(amount, de) != 1234.5m) return 2;
    if ("i".ToUpper(CultureInfo.GetCultureInfo("tr-TR")) != "İ") return 3;
    if ("e\u0301".Normalize(NormalizationForm.FormC) != "é") return 4;
    if (de.CompareInfo.Compare("ü", "u", CompareOptions.IgnoreNonSpace) != 0) return 5;
    if (new IdnMapping().GetAscii("bücher.de") != "xn--bcher-kva.de") return 6;
    Console.WriteLine("ICU date, number, casing, normalization, collation and IDN OK");
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.ToString());
    return 7;
}
