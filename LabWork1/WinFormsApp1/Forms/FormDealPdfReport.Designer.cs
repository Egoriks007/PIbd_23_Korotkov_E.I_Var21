
namespace LabWork1.Forms
{
    partial class FormDealPdfReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker datePicker;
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
            labelDate = new System.Windows.Forms.Label();
            datePicker = new System.Windows.Forms.DateTimePicker();
            buttonCreate = new System.Windows.Forms.Button();

            SuspendLayout();

            // Заголовок
            labelTitle.AutoSize = true;
            labelTitle.Location = new System.Drawing.Point(25, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new System.Drawing.Size(180, 20);
            labelTitle.Text = "Параметры PDF-отчёта";

            // Дата
            labelDate.AutoSize = true;
            labelDate.Location = new System.Drawing.Point(25, 80);
            labelDate.Name = "labelDate";
            labelDate.Size = new System.Drawing.Size(115, 20);
            labelDate.Text = "Выберите дату:";

            datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            datePicker.Location = new System.Drawing.Point(145, 77);
            datePicker.Name = "datePicker";
            datePicker.Size = new System.Drawing.Size(180, 22);

            // Кнопка
            buttonCreate.Location = new System.Drawing.Point(105, 135);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new System.Drawing.Size(220, 40);
            buttonCreate.Text = "Создать отчёт";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += ButtonCreate_Click;

            // Форма
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(370, 215);
            Controls.Add(labelTitle);
            Controls.Add(labelDate);
            Controls.Add(datePicker);
            Controls.Add(buttonCreate);
            Name = "FormDealPdfReport";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Отчёт PDF";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}