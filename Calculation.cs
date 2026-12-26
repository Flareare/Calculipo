using System;
using System.Collections.Generic;

public enum LoanType
{
    Annuity,        //аннуитетный
    Differential    //дифференцированный
}

public sealed record LoanParameters(
    decimal Price,
    decimal Contribution,
    decimal AnnualRatePercent,
    int TermMonths,
    decimal EarlyPaymentMonthly //0 если досрочки нет
);

public sealed record PaymentRow(
    int Month,
    decimal PaymentTotal, //включает проценты, плановое погашение тела и досрочный взнос.
    decimal Interest,
    decimal Principal,
    decimal EarlyPayment,
    decimal Remaining //остаток основного долга после обоих погашений
);

//Расчётный модуль. Получает параметры и возвращает строки графика, поэтому его можно вызывать отдельно от формы
public sealed class Calculation
{
    //Общая точка входа для обеих схем: проверяем параметры, вычисляем начальный долг и выбираем алгоритм
    public IReadOnlyList<PaymentRow> BuildSchedule(LoanParameters p, LoanType type)
    {
        if (p.TermMonths <= 0) throw new ArgumentOutOfRangeException(nameof(p.TermMonths));
        if (p.Price < 0 || p.Contribution < 0) throw new ArgumentOutOfRangeException("Price/Contribution");
        if (p.AnnualRatePercent < 0) throw new ArgumentOutOfRangeException(nameof(p.AnnualRatePercent));
        if (p.EarlyPaymentMonthly < 0) throw new ArgumentOutOfRangeException(nameof(p.EarlyPaymentMonthly));

        //В кредит берётся разница между стоимостью объекта и первоначальным взносом.
        //Если взнос покрывает цену, график платежей пуст.
        decimal principal0 = p.Price - p.Contribution;
        if (principal0 <= 0) return Array.Empty<PaymentRow>();

        //Деление на 100 переводит проценты в долю, а деление на 12 — годовую ставку в месячную.
        decimal r = (p.AnnualRatePercent / 100m) / 12m; //месячная ставка
        var rows = new List<PaymentRow>(capacity: Math.Min(p.TermMonths, 600));

        decimal remaining = principal0;

        switch (type)
        {
            case LoanType.Annuity:
                BuildAnnuity(rows, remaining, r, p.TermMonths, p.EarlyPaymentMonthly);
                break;

            case LoanType.Differential:
                BuildDifferential(rows, remaining, r, p.TermMonths, p.EarlyPaymentMonthly);
                break;
        }

        return rows;
    }

    //Аннуитет. Базовый платёж рассчитывается один раз. С меньшего остатка начисляется меньше процентов,
    //поэтому большая часть базового платежа идёт на основной долг.
    private static void BuildAnnuity(List<PaymentRow> rows, decimal remaining0, decimal r, int n, decimal early)
    {
        decimal remaining = remaining0;
        decimal basePayment = CalcAnnuityPayment(remaining0, r, n); //"обычный" аннуитетный платёж без учёта досрочки

        for (int month = 1; month <= n && remaining > 0m; month++)
        {
            decimal interest = Round2(remaining * r);
            decimal principalPart = Round2(basePayment - interest);

            if (principalPart < 0m) principalPart = 0m;

            //последний платёж/или если расчёт округления "перелез" за остаток
            if (principalPart > remaining) principalPart = remaining;

            //досрочный взнос ограничен остатком долга после планового погашения.
            decimal earlyPart = 0m;
            if (early > 0m && remaining - principalPart > 0m)
            {
                earlyPart = Math.Min(early, remaining - principalPart);
                earlyPart = Round2(earlyPart);
            }
            //проценты входят в платёж. Остаток долга уменьшают только две суммы погашения тела.
            decimal paymentTotal = Round2(interest + principalPart + earlyPart);
            remaining = Round2(remaining - principalPart - earlyPart);
            if (remaining < 0m) remaining = 0m;

            rows.Add(new PaymentRow(month, paymentTotal, interest, principalPart, earlyPart, remaining));

            if (remaining <= 0m) break; //досрочка может закрыть раньше срока
        }
    }

    //Дифференцированная схема. Плановая часть тела равна долгу, делённому на срок.
    //Проценты начисляются на текущий остаток, поэтому общий платёж постепенно уменьшается.
    private static void BuildDifferential(List<PaymentRow> rows, decimal remaining0, decimal r, int n, decimal early)
    {
        decimal remaining = remaining0;
        decimal basePrincipal = remaining0 / n; //базовая часть долга (без округления)

        for (int month = 1; month <= n && remaining > 0m; month++)
        {
            decimal interest = Round2(remaining * r);

            decimal principalPart = Round2(basePrincipal);
            if (principalPart > remaining) principalPart = remaining;

            //Досрочный взнос ограничен остатком долга после планового погашения.
            decimal earlyPart = 0m;
            if (early > 0m && remaining - principalPart > 0m)
            {
                earlyPart = Math.Min(early, remaining - principalPart);
                earlyPart = Round2(earlyPart);
            }
            //Проценты входят в платёж. Остаток долга уменьшают только две суммы погашения тела.
            decimal paymentTotal = Round2(interest + principalPart + earlyPart);
            remaining = Round2(remaining - principalPart - earlyPart);
            if (remaining < 0m) remaining = 0m;

            rows.Add(new PaymentRow(month, paymentTotal, interest, principalPart, earlyPart, remaining));

            if (remaining <= 0m) break;
        }
    }

    //Находим базовый аннуитетный платёж. При нулевой ставке делим долг на число месяцев.
    //Для степени используем Math.Pow с double и переводим коэффициент обратно в decimal.
    private static decimal CalcAnnuityPayment(decimal principal, decimal monthlyRate, int months)
    {
        if (months <= 0) return 0m;
        if (principal <= 0m) return 0m;

        if (monthlyRate == 0m)
            return Round2(principal / months);

        // A = P * r * (1+r)^n / ((1+r)^n - 1)
        double r = (double)monthlyRate;
        double pow = Math.Pow(1.0 + r, months);

        decimal k = (decimal)(r * pow / (pow - 1.0));
        return Round2(principal * k);
    }

    //Округление до копеек. При точном попадании на середину округляем от нуля.
    //Отдельной корректировки последнего платежа нет, поэтому возможен небольшой остаток.
    private static decimal Round2(decimal v) => decimal.Round(v, 2, MidpointRounding.AwayFromZero);
}