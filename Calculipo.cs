using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Calculipo
{
    public partial class Calculipo : Form
    {
        private readonly Calculation _calc = new Calculation();
        private readonly Loader _loader = new Loader();
        //Храним последний рассчитанный график для выгрузки в файл
        private IReadOnlyList<PaymentRow>? _lastSchedule;
        //Создаём элементы формы и задаём начальный вид полей
        public Calculipo()
        {
            InitializeComponent();
            termUnits.SelectedIndex = 0;

            //опционально: чтобы поле досрочки не жило своей жизнью при старте
            earlypaymentPanel.Visible = earlyPaymentCheck.Checked;
            earlyPayment.Enabled = earlyPaymentCheck.Checked;
        }

        private void earlyPaymentCheck_CheckedChanged(object sender, EventArgs e)
        {
            earlypaymentPanel.Visible = earlyPaymentCheck.Checked;
            earlyPayment.Enabled = earlyPaymentCheck.Checked;

            if (!earlyPaymentCheck.Checked)
                earlyPayment.Value = 0;
        }

        //Кнопка «Рассчитать». Собираем параметры формы, вызываем Calculation и показываем результат.
        private void evaluate_Click(object sender, EventArgs e)
        {
            try
            {
                int termMonths = GetTermMonths();

                var loanType =
                    creditType1.Checked ? LoanType.Annuity :
                    creditType2.Checked ? LoanType.Differential :
                    throw new InvalidOperationException("Выберите тип кредита.");

                decimal earlyMonthly = earlyPaymentCheck.Checked ? earlyPayment.Value : 0m;

                var p = new LoanParameters(
                    Price: price.Value,
                    Contribution: contribution.Value,
                    AnnualRatePercent: interestRate.Value,
                    TermMonths: termMonths,
                    EarlyPaymentMonthly: earlyMonthly
                );

                IReadOnlyList<PaymentRow> schedule = _calc.BuildSchedule(p, loanType);

                _lastSchedule = schedule;
                saveResult.Enabled = schedule.Count > 0;

                FillPaymentTable(schedule);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка расчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Приводим срок к месяцам. Для единицы «год» умножаем срок на 12
        private int GetTermMonths()
        {
            string u = (termUnits.Text ?? "").Trim().ToLowerInvariant();

            int t = (int)term.Value;
            if (t <= 0) throw new ArgumentOutOfRangeException(nameof(term), "Срок должен быть > 0.");

            if (u == "год")
                return checked(t * 12);

            if (u == "мес")
                return t;

            //на случай, если в ComboBox будут другие подписи
            throw new InvalidOperationException("Неизвестные единицы срока. Используйте 'год' или 'мес'.");
        }

        private void FillPaymentTable(IReadOnlyList<PaymentRow> schedule)
        {
            paymentTable.SuspendLayout();
            try
            {
                paymentTable.Controls.Clear();
                paymentTable.RowStyles.Clear();

                //Колонки: Месяц | Платёж | % | Тело | Досрочно | Остаток
                paymentTable.ColumnCount = 6;
                paymentTable.RowCount = schedule.Count + 1;

                //Заголовок
                AddCell(0, 0, "Месяц", bold: true);
                AddCell(1, 0, "Платёж", bold: true);
                AddCell(2, 0, "Проценты", bold: true);
                AddCell(3, 0, "Тело", bold: true);
                AddCell(4, 0, "Досрочно", bold: true);
                AddCell(5, 0, "Остаток", bold: true);

                //Строки графика
                for (int i = 0; i < schedule.Count; i++)
                {
                    var r = schedule[i];
                    int row = i + 1;

                    AddCell(0, row, r.Month.ToString(CultureInfo.InvariantCulture));
                    AddCell(1, row, Money(r.PaymentTotal));
                    AddCell(2, row, Money(r.Interest));
                    AddCell(3, row, Money(r.Principal));
                    AddCell(4, row, Money(r.EarlyPayment));
                    AddCell(5, row, Money(r.Remaining));
                }
            }
            finally
            {
                paymentTable.ResumeLayout();
            }
        }

        private void AddCell(int col, int row, string text, bool bold = false)
        {
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(6),
                Anchor = AnchorStyles.Left,
            };

            if (bold)
                lbl.Font = new System.Drawing.Font(lbl.Font, System.Drawing.FontStyle.Bold);

            paymentTable.Controls.Add(lbl, col, row);
        }

        private static string Money(decimal v)
            => v.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";

        //После подтверждения сохраняем введённые параметры формы в data.txt через Loader
        private void saveData_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Сохранить исходные данные?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res != DialogResult.Yes) return;

            var state = new LoanFormState(
                Price: price.Value,
                Contribution: contribution.Value,
                AnnualRatePercent: interestRate.Value,
                Term: (int)term.Value,
                TermUnits: termUnits.Text,
                EarlyPaymentEnabled: earlyPaymentCheck.Checked,
                EarlyPaymentMonthly: earlyPaymentCheck.Checked ? earlyPayment.Value : 0m,
                LoanType: creditType1.Checked ? LoanType.Annuity : LoanType.Differential
            );

            _loader.SaveState(state);
            MessageBox.Show("Данные сохранены.", "Ок", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Восстанавливаем параметры из data.txt. Для нового графика нужно снова нажать «Рассчитать»
        private void loadData_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Загрузить исходные данные?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res != DialogResult.Yes) return;

            var state = _loader.LoadState();
            if (state is null)
            {
                MessageBox.Show("Файл data.txt не найден.", "Нет данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Важно: NumericUpDown нельзя поставить значение вне [Min..Max]
            price.Value = ClampToNud(price, state.Price);
            contribution.Value = ClampToNud(contribution, state.Contribution);
            interestRate.Value = ClampToNud(interestRate, state.AnnualRatePercent);
            term.Value = ClampToNud(term, state.Term);

            //termUnits
            int idx = termUnits.FindStringExact(state.TermUnits);
            termUnits.SelectedIndex = idx >= 0 ? idx : 0;

            //early payment
            earlyPaymentCheck.Checked = state.EarlyPaymentEnabled; //вызовет CheckedChanged и покажет панель
            earlyPayment.Value = ClampToNud(earlyPayment, state.EarlyPaymentMonthly);

            //тип кредита
            creditType1.Checked = state.LoanType == LoanType.Annuity;
            creditType2.Checked = state.LoanType == LoanType.Differential;

            //загружены исходные данные -> старый результат неактуален
            _lastSchedule = null;
            saveResult.Enabled = false;

            MessageBox.Show("Данные загружены.", "Ок", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Ограничиваем загруженное число границами поля NumericUpDown, чтобы его можно было установить в форме
        private static decimal ClampToNud(NumericUpDown nud, decimal value)
        {
            if (value < nud.Minimum) return nud.Minimum;
            if (value > nud.Maximum) return nud.Maximum;
            return value;
        }

        //После подтверждения экспортируем уже рассчитанный непустой график в table.txt
        private void saveResult_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Сохранить таблицу?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res != DialogResult.Yes) return;

            if (_lastSchedule is null || _lastSchedule.Count == 0)
            {
                MessageBox.Show("Нет рассчитанной таблицы. Сначала нажмите 'Рассчитать'.",
                    "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _loader.SaveSchedule(_lastSchedule);
            MessageBox.Show("Таблица сохранена.", "Ок", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Calculipo_Load(object sender, EventArgs e)
        {
            //Начальные настройки выполняются в конструкторе.
        }
    }
}
