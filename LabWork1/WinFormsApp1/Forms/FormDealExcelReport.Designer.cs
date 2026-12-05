
namespace LabWork1.Forms
{
    partial class FormDealExcelReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelService;
        private System.Windows.Forms.Label labelDateFrom;
        private System.Windows.Forms.Label labelDateTo;
        private System.Windows.Forms.ComboBox comboServices;
        private System.Windows.Forms.DateTimePicker dateFrom;
        private System.Windows.Forms.DateTimePicker dateTo;
        private System.Windows.Forms.Button buttonCreate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTitle = new System.Windows.Forms.Label();
            labelService = new System.Windows.Forms.Label();
            labelDateFrom = new System.Windows.Forms.Label();
            labelDateTo = new System.Windows.Forms.Label();
            comboServices = new System.Windows.Forms.ComboBox();
            dateFrom = new System.Windows.Forms.DateTimePicker();
            dateTo = new System.Windows.Forms.DateTimePicker();
            buttonCreate = new System.Windows.Forms.Button();

            SuspendLayout();

            // Заголовок
            labelTitle.AutoSize = true;
            labelTitle.Location = new System.Drawing.Point(25, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new System.Drawing.Size(220, 20);
            labelTitle.Text = "Параметры отчёта Excel";

            // Услуга
            labelService.AutoSize = true;
            labelService.Location = new System.Drawing.Point(25, 65);
            labelService.Name = "labelService";
            labelService.Size = new System.Drawing.Size(55, 20);
            labelService.Text = "Услуга:";

            comboServices.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboServices.Location = new System.Drawing.Point(130, 62);
            comboServices.Name = "comboServices";
            comboServices.Size = new System.Drawing.Size(220, 24);

            // Начальная дата
            labelDateFrom.AutoSize = true;
            labelDateFrom.Location = new System.Drawing.Point(25, 110);
            labelDateFrom.Name = "labelDateFrom";
            labelDateFrom.Size = new System.Drawing.Size(95, 20);
            labelDateFrom.Text = "Дата начала:";

            dateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dateFrom.Location = new System.Drawing.Point(130, 107);
            dateFrom.Name = "dateFrom";
            dateFrom.Size = new System.Drawing.Size(220, 22);

            // Конечная дата
            labelDateTo.AutoSize = true;
            labelDateTo.Location = new System.Drawing.Point(25, 155);
            labelDateTo.Name = "labelDateTo";
            labelDateTo.Size = new System.Drawing.Size(85, 20);
            labelDateTo.Text = "Дата конца:";

            dateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dateTo.Location = new System.Drawing.Point(130, 152);
            dateTo.Name = "dateTo";
            dateTo.Size = new System.Drawing.Size(220, 22);

            // Кнопка
            buttonCreate.Location = new System.Drawing.Point(130, 205);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new System.Drawing.Size(220, 40);
            buttonCreate.Text = "Создать отчёт";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += ButtonCreate_Click;

            // Форма
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(390, 280);
            Controls.Add(labelTitle);
            Controls.Add(labelService);
            Controls.Add(comboServices);
            Controls.Add(labelDateFrom);
            Controls.Add(dateFrom);
            Controls.Add(labelDateTo);
            Controls.Add(dateTo);
            Controls.Add(buttonCreate);
            Name = "FormDealExcelReport";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Отчёт Excel";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}