using System;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;

static class QuotaSummary {
    public static bool IsLow(string value) {
        return QuotaDisplay.Parse(value).Any(q => q.Remaining < 20);
    }

    // Only copy known numeric fields. Never pass through raw responses or account details.
    public static string CopyText(string value) {
        return String.Join(Environment.NewLine, QuotaDisplay.Parse(value).Select(q => {
            var reset = Regex.IsMatch(q.Reset, @"^重置 [0-9]{2}-[0-9]{2} [0-9]{2}:[0-9]{2}$")
                ? " · " + q.Reset : "";
            if(Lang.English) return Lang.WindowName(q.Label)+" "+q.Remaining.ToString("0.#",CultureInfo.InvariantCulture)+"%"+Lang.Reset(reset);
            return q.Label + "剩余 " + q.Remaining.ToString("0.#", CultureInfo.InvariantCulture) + "%" + reset;
        }));
    }
}
