
namespace LabWork1.Forms
{
    partial class FormDirectoryReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.CheckBox checkClients;
        private System.Windows.Forms.CheckBox checkApartments;
        private System.Windows.Forms.CheckBox checkServices;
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
            checkClients = new System.Windows.Forms.CheckBox();
            checkApartments = new System.Windows.Forms.CheckBox();
            checkServices = new System.Windows.Forms.CheckBox();
            buttonCreate = new System.Windows.Forms.Button();

            SuspendLayout();

            // Заголовок
            labelTitle.AutoSize = true;
            labelTitle.Location = new System.Drawing.Point(30, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new System.Drawing.Size(220, 20);
            labelTitle.Text = "Выберите справочники:";

            // Клиенты
            checkClients.AutoSize = true;
            checkClients.Location = new System.Drawing.Point(35, 75);
            checkClients.Name = "checkClients";
            checkClients.Size = new System.Drawing.Size(85, 24);
            checkClients.Text = "Клиенты";

            // Квартиры
            checkApartments.AutoSize = true;
            checkApartments.Location = new System.Drawing.Point(35, 110);
            checkApartments.Name = "checkApartments";
            checkApartments.Size = new System.Drawing.Size(100, 24);
            checkApartments.Text = "Квартиры";

            // Услуги
            checkServices.AutoSize = true;
            checkServices.Location = new System.Drawing.Point(35, 145);
            checkServices.Name = "checkServices";
            checkServices.Size = new System.Drawing.Size(85, 24);
            checkServices.Text = "Услуги";

            // Кнопка создания отчёта
            buttonCreate.Location = new System.Drawing.Point(35, 200);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new System.Drawing.Size(200, 40);
            buttonCreate.Text = "Создать отчёт";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += ButtonCreate_Click;

            // Форма
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(300, 275);
            Controls.Add(labelTitle);
            Controls.Add(checkClients);
            Controls.Add(checkApartments);
            Controls.Add(checkServices);
            Controls.Add(buttonCreate);
            Name = "FormDirectoryReport";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Отчёт Word";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}