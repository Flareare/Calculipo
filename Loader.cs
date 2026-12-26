using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Calculipo
{
    public sealed record LoanFormState(
        decimal Price,
        decimal Contribution,
        decimal AnnualRatePercent,
        int Term,
        string TermUnits,          // "год" или "мес"
        bool EarlyPaymentEnabled,
        decimal EarlyPaymentMonthly,
        LoanType LoanType
    );

    public sealed class Loader
    {
        public string DataDirectory { get; }
        public string DataFilePath { get; }
        public string TableFilePath { get; }

        ///<summary>
        ///По умолчанию: папка "data" рядом с exe (AppContext.BaseDirectory\data).
        ///</summary>
        public Loader(string? dataDirectory = null)
        {
            DataDirectory = dataDirectory ?? Path.Combine(AppContext.BaseDirectory, "data");
            DataFilePath = Path.Combine(DataDirectory, "data.txt");
            TableFilePath = Path.Combine(DataDirectory, "table.txt");
        }

        public void SaveState(LoanFormState state)
        {
            Directory.CreateDirectory(DataDirectory);

            var sb = new StringBuilder();
            sb.AppendLine($"price={ToInv(state.Price)}");
            sb.AppendLine($"contribution={ToInv(state.Contribution)}");
            sb.AppendLine($"annualRatePercent={ToInv(state.AnnualRatePercent)}");
            sb.AppendLine($"term={state.Term}");
            sb.AppendLine($"termUnits={state.TermUnits}");
            sb.AppendLine($"earlyPaymentEnabled={state.EarlyPaymentEnabled}");
            sb.AppendLine($"earlyPaymentMonthly={ToInv(state.EarlyPaymentMonthly)}");
            sb.AppendLine($"loanType={state.LoanType}");

            File.WriteAllText(DataFilePath, sb.ToString(), Encoding.UTF8);
        }

        public LoanFormState? LoadState()
        {
            if (!File.Exists(DataFilePath))
                return null;

            var map = ReadKeyValueFile(DataFilePath);

            decimal price = GetDec(map, "price");
            decimal contribution = GetDec(map, "contribution");
            decimal annualRatePercent = GetDec(map, "annualRatePercent");
            int term = GetInt(map, "term");
            string termUnits = GetStr(map, "termUnits");
            bool earlyEnabled = GetBool(map, "earlyPaymentEnabled");
            decimal earlyMonthly = GetDec(map, "earlyPaymentMonthly");

            LoanType loanType = LoanType.Annuity;
            if (map.TryGetValue("loanType", out var lt) && Enum.TryParse(lt, out LoanType parsed))
                loanType = parsed;

            return new LoanFormState(
                Price: price,
                Contribution: contribution,
                AnnualRatePercent: annualRatePercent,
                Term: term,
                TermUnits: termUnits,
                EarlyPaymentEnabled: earlyEnabled,
                EarlyPaymentMonthly: earlyMonthly,
                LoanType: loanType
            );
        }

        public void SaveSchedule(IReadOnlyList<PaymentRow> schedule)
        {
            Directory.CreateDirectory(DataDirectory);

            //Табличный вывод фиксированной ширины
            const int wM = 6;
            const int w = 16;

            var sb = new StringBuilder();

            sb.AppendLine(
                Pad("Месяц", wM) + " " +
                Pad("Платёж", w) + " " +
                Pad("Проценты", w) + " " +
                Pad("Тело", w) + " " +
                Pad("Досрочно", w) + " " +
                Pad("Остаток", w)
            );

            sb.AppendLine(new string('-', wM + 1 + (w + 1) * 5));

            foreach (var r in schedule)
            {
                sb.AppendLine(
                    Pad(r.Month.ToString(CultureInfo.InvariantCulture), wM) + " " +
                    Pad(Num(r.PaymentTotal), w) + " " +
                    Pad(Num(r.Interest), w) + " " +
                    Pad(Num(r.Principal), w) + " " +
                    Pad(Num(r.EarlyPayment), w) + " " +
                    Pad(Num(r.Remaining), w)
                );
            }

            File.WriteAllText(TableFilePath, sb.ToString(), Encoding.UTF8);
        }

        // ---------- helpers ----------

        private static Dictionary<string, string> ReadKeyValueFile(string path)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                var line = raw.Trim();
                if (line.Length == 0) continue;
                if (line.StartsWith("#")) continue;

                int eq = line.IndexOf('=');
                if (eq <= 0) continue;

                var key = line[..eq].Trim();
                var value = line[(eq + 1)..].Trim();
                map[key] = value;
            }

            return map;
        }

        private static string GetStr(Dictionary<string, string> map, string key)
            => map.TryGetValue(key, out var v) ? v : "";

        private static int GetInt(Dictionary<string, string> map, string key)
        {
            if (!map.TryGetValue(key, out var s) ||
                !int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
                return 0;
            return v;
        }

        private static bool GetBool(Dictionary<string, string> map, string key)
        {
            if (!map.TryGetValue(key, out var s) ||
                !bool.TryParse(s, out bool v))
                return false;
            return v;
        }

        private static decimal GetDec(Dictionary<string, string> map, string key)
        {
            if (!map.TryGetValue(key, out var s) ||
                !decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v))
                return 0m;
            return v;
        }

        private static string ToInv(decimal v) => v.ToString(CultureInfo.InvariantCulture);
        private static string Num(decimal v) => v.ToString("0.00", CultureInfo.InvariantCulture);
        private static string Pad(string s, int width) => (s ?? "").PadRight(width);
    }
}
