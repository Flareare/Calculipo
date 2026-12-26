namespace Calculipo
{
    partial class Calculipo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            price = new NumericUpDown();
            contribution = new NumericUpDown();
            interestRate = new NumericUpDown();
            term = new NumericUpDown();
            earlyPayment = new NumericUpDown();
            earlyPaymentCheck = new CheckBox();
            termUnits = new ComboBox();
            earlypaymentPanel = new Panel();
            earlyPaymentLbl = new Label();
            creditTypePanel = new Panel();
            creditTypeLbl = new Label();
            creditType2 = new RadioButton();
            creditType1 = new RadioButton();
            evaluate = new Button();
            priceLbl = new Label();
            contributionLbl = new Label();
            interestRateLbl = new Label();
            termLbl = new Label();
            termUnitsLbl = new Label();
            paymentTable = new TableLayoutPanel();
            loadData = new Button();
            saveData = new Button();
            saveResult = new Button();
            ((System.ComponentModel.ISupportInitialize)price).BeginInit();
            ((System.ComponentModel.ISupportInitialize)contribution).BeginInit();
            ((System.ComponentModel.ISupportInitialize)interestRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)term).BeginInit();
            ((System.ComponentModel.ISupportInitialize)earlyPayment).BeginInit();
            earlypaymentPanel.SuspendLayout();
            creditTypePanel.SuspendLayout();
            SuspendLayout();
            // 
            // price
            // 
            price.DecimalPlaces = 1;
            price.Location = new Point(32, 75);
            price.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            price.Name = "price";
            price.Size = new Size(288, 31);
            price.TabIndex = 0;
            price.ThousandsSeparator = true;
            // 
            // contribution
            // 
            contribution.DecimalPlaces = 1;
            contribution.Location = new Point(32, 150);
            contribution.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            contribution.Name = "contribution";
            contribution.Size = new Size(288, 31);
            contribution.TabIndex = 0;
            contribution.ThousandsSeparator = true;
            // 
            // interestRate
            // 
            interestRate.DecimalPlaces = 1;
            interestRate.Location = new Point(32, 230);
            interestRate.Name = "interestRate";
            interestRate.Size = new Size(288, 31);
            interestRate.TabIndex = 0;
            interestRate.ThousandsSeparator = true;
            // 
            // term
            // 
            term.Location = new Point(32, 301);
            term.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            term.Name = "term";
            term.Size = new Size(288, 31);
            term.TabIndex = 0;
            term.ThousandsSeparator = true;
            // 
            // earlyPayment
            // 
            earlyPayment.DecimalPlaces = 1;
            earlyPayment.Location = new Point(3, 58);
            earlyPayment.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            earlyPayment.Name = "earlyPayment";
            earlyPayment.Size = new Size(288, 31);
            earlyPayment.TabIndex = 0;
            earlyPayment.ThousandsSeparator = true;
            // 
            // earlyPaymentCheck
            // 
            earlyPaymentCheck.AutoSize = true;
            earlyPaymentCheck.Font = new Font("Segoe UI", 12F);
            earlyPaymentCheck.Location = new Point(44, 420);
            earlyPaymentCheck.Name = "earlyPaymentCheck";
            earlyPaymentCheck.Size = new Size(294, 36);
            earlyPaymentCheck.TabIndex = 1;
            earlyPaymentCheck.Text = "Досрочное погашение";
            earlyPaymentCheck.UseVisualStyleBackColor = true;
            earlyPaymentCheck.CheckedChanged += earlyPaymentCheck_CheckedChanged;
            // 
            // termUnits
            // 
            termUnits.AccessibleRole = AccessibleRole.MenuBar;
            termUnits.AutoCompleteCustomSource.AddRange(new string[] { "год", "мес" });
            termUnits.DropDownStyle = ComboBoxStyle.DropDownList;
            termUnits.ImeMode = ImeMode.NoControl;
            termUnits.Items.AddRange(new object[] { "год", "мес" });
            termUnits.Location = new Point(377, 301);
            termUnits.Name = "termUnits";
            termUnits.Size = new Size(182, 33);
            termUnits.TabIndex = 2;
            // 
            // earlypaymentPanel
            // 
            earlypaymentPanel.Controls.Add(earlyPaymentLbl);
            earlypaymentPanel.Controls.Add(earlyPayment);
            earlypaymentPanel.Location = new Point(377, 364);
            earlypaymentPanel.Name = "earlypaymentPanel";
            earlypaymentPanel.Size = new Size(411, 107);
            earlypaymentPanel.TabIndex = 3;
            earlypaymentPanel.Visible = false;
            // 
            // earlyPaymentLbl
            // 
            earlyPaymentLbl.AutoSize = true;
            earlyPaymentLbl.Font = new Font("Segoe UI", 12F);
            earlyPaymentLbl.Location = new Point(7, 18);
            earlyPaymentLbl.Name = "earlyPaymentLbl";
            earlyPaymentLbl.Size = new Size(388, 32);
            earlyPaymentLbl.TabIndex = 1;
            earlyPaymentLbl.Text = "Ежемесячный досрочный платеж";
            earlyPaymentLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // creditTypePanel
            // 
            creditTypePanel.Controls.Add(creditTypeLbl);
            creditTypePanel.Controls.Add(creditType2);
            creditTypePanel.Controls.Add(creditType1);
            creditTypePanel.Location = new Point(32, 505);
            creditTypePanel.Name = "creditTypePanel";
            creditTypePanel.Size = new Size(300, 139);
            creditTypePanel.TabIndex = 4;
            // 
            // creditTypeLbl
            // 
            creditTypeLbl.AutoSize = true;
            creditTypeLbl.Font = new Font("Segoe UI", 12F);
            creditTypeLbl.Location = new Point(12, 14);
            creditTypeLbl.Name = "creditTypeLbl";
            creditTypeLbl.Size = new Size(150, 32);
            creditTypeLbl.TabIndex = 2;
            creditTypeLbl.Text = "Тип кредита";
            // 
            // creditType2
            // 
            creditType2.AutoSize = true;
            creditType2.Font = new Font("Segoe UI", 12F);
            creditType2.Location = new Point(3, 97);
            creditType2.Name = "creditType2";
            creditType2.Size = new Size(296, 36);
            creditType2.TabIndex = 1;
            creditType2.Text = "Дифференцированный";
            creditType2.UseVisualStyleBackColor = true;
            // 
            // creditType1
            // 
            creditType1.AutoSize = true;
            creditType1.Checked = true;
            creditType1.Font = new Font("Segoe UI", 12F);
            creditType1.Location = new Point(3, 50);
            creditType1.Name = "creditType1";
            creditType1.Size = new Size(186, 36);
            creditType1.TabIndex = 0;
            creditType1.TabStop = true;
            creditType1.Text = "Аннуитетный";
            creditType1.UseVisualStyleBackColor = true;
            // 
            // evaluate
            // 
            evaluate.Font = new Font("Segoe UI", 12F);
            evaluate.Location = new Point(30, 659);
            evaluate.Name = "evaluate";
            evaluate.Size = new Size(210, 45);
            evaluate.TabIndex = 5;
            evaluate.Text = "Рассчитать";
            evaluate.UseVisualStyleBackColor = true;
            evaluate.Click += evaluate_Click;
            // 
            // priceLbl
            // 
            priceLbl.AutoSize = true;
            priceLbl.Font = new Font("Segoe UI", 12F);
            priceLbl.Location = new Point(30, 35);
            priceLbl.Name = "priceLbl";
            priceLbl.Size = new Size(303, 32);
            priceLbl.TabIndex = 6;
            priceLbl.Text = "Стоимость недвижимости";
            // 
            // contributionLbl
            // 
            contributionLbl.AutoSize = true;
            contributionLbl.Font = new Font("Segoe UI", 12F);
            contributionLbl.Location = new Point(33, 116);
            contributionLbl.Name = "contributionLbl";
            contributionLbl.Size = new Size(277, 32);
            contributionLbl.TabIndex = 7;
            contributionLbl.Text = "Первоначальный взнос";
            // 
            // interestRateLbl
            // 
            interestRateLbl.AutoSize = true;
            interestRateLbl.Font = new Font("Segoe UI", 12F);
            interestRateLbl.Location = new Point(32, 192);
            interestRateLbl.Name = "interestRateLbl";
            interestRateLbl.Size = new Size(225, 32);
            interestRateLbl.TabIndex = 8;
            interestRateLbl.Text = "Процентная ставка";
            // 
            // termLbl
            // 
            termLbl.AutoSize = true;
            termLbl.Font = new Font("Segoe UI", 12F);
            termLbl.Location = new Point(32, 269);
            termLbl.Name = "termLbl";
            termLbl.Size = new Size(164, 32);
            termLbl.TabIndex = 9;
            termLbl.Text = "Срок кредита";
            // 
            // termUnitsLbl
            // 
            termUnitsLbl.AutoSize = true;
            termUnitsLbl.Font = new Font("Segoe UI", 12F);
            termUnitsLbl.Location = new Point(377, 266);
            termUnitsLbl.Name = "termUnitsLbl";
            termUnitsLbl.Size = new Size(241, 32);
            termUnitsLbl.TabIndex = 10;
            termUnitsLbl.Text = "Единицы измерения";
            // 
            // paymentTable
            // 
            paymentTable.AutoScroll = true;
            paymentTable.AutoSize = true;
            paymentTable.BackgroundImageLayout = ImageLayout.Stretch;
            paymentTable.ColumnCount = 2;
            paymentTable.ColumnStyles.Add(new ColumnStyle());
            paymentTable.ColumnStyles.Add(new ColumnStyle());
            paymentTable.Location = new Point(889, 58);
            paymentTable.MaximumSize = new Size(0, 1000);
            paymentTable.Name = "paymentTable";
            paymentTable.RowCount = 1;
            paymentTable.RowStyles.Add(new RowStyle());
            paymentTable.Size = new Size(0, 4);
            paymentTable.TabIndex = 14;
            // 
            // loadData
            // 
            loadData.Location = new Point(384, 58);
            loadData.Name = "loadData";
            loadData.Size = new Size(116, 62);
            loadData.TabIndex = 15;
            loadData.Text = "Загрузить данные";
            loadData.UseVisualStyleBackColor = true;
            loadData.Click += loadData_Click;
            // 
            // saveData
            // 
            saveData.Location = new Point(384, 150);
            saveData.Name = "saveData";
            saveData.Size = new Size(116, 62);
            saveData.TabIndex = 16;
            saveData.Text = "Сохранить данные";
            saveData.UseVisualStyleBackColor = true;
            saveData.Click += saveData_Click;
            // 
            // saveResult
            // 
            saveResult.Enabled = false;
            saveResult.Location = new Point(672, 58);
            saveResult.Name = "saveResult";
            saveResult.Size = new Size(116, 62);
            saveResult.TabIndex = 17;
            saveResult.Text = "Сохранить таблицу";
            saveResult.UseVisualStyleBackColor = true;
            saveResult.Click += saveResult_Click;
            // 
            // Calculipo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1773, 1057);
            Controls.Add(saveResult);
            Controls.Add(saveData);
            Controls.Add(loadData);
            Controls.Add(paymentTable);
            Controls.Add(termUnitsLbl);
            Controls.Add(termLbl);
            Controls.Add(interestRateLbl);
            Controls.Add(contributionLbl);
            Controls.Add(priceLbl);
            Controls.Add(evaluate);
            Controls.Add(creditTypePanel);
            Controls.Add(earlypaymentPanel);
            Controls.Add(termUnits);
            Controls.Add(earlyPaymentCheck);
            Controls.Add(term);
            Controls.Add(interestRate);
            Controls.Add(contribution);
            Controls.Add(price);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Calculipo";
            Text = "Калькулипо";
            Load += Calculipo_Load;
            ((System.ComponentModel.ISupportInitialize)price).EndInit();
            ((System.ComponentModel.ISupportInitialize)contribution).EndInit();
            ((System.ComponentModel.ISupportInitialize)interestRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)term).EndInit();
            ((System.ComponentModel.ISupportInitialize)earlyPayment).EndInit();
            earlypaymentPanel.ResumeLayout(false);
            earlypaymentPanel.PerformLayout();
            creditTypePanel.ResumeLayout(false);
            creditTypePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown price;
        private NumericUpDown contribution;
        private NumericUpDown interestRate;
        private NumericUpDown term;
        private NumericUpDown earlyPayment;
        private CheckBox earlyPaymentCheck;
        private ComboBox termUnits;
        private Panel earlypaymentPanel;
        private Panel creditTypePanel;
        private RadioButton creditType2;
        private RadioButton creditType1;
        private Label earlyPaymentLbl;
        private Label creditTypeLbl;
        private Button evaluate;
        private Label priceLbl;
        private Label contributionLbl;
        private Label interestRateLbl;
        private Label termLbl;
        private Label termUnitsLbl;
        private TableLayoutPanel paymentTable;
        private Button loadData;
        private Button saveData;
        private Button saveResult;
    }
}
