namespace LabWork1.Forms
{
    partial class FormDealAdd
    {
        private System.ComponentModel.IContainer components = null;

        private Label labelClient;
        private Label labelApartment;
        private Label labelDealDate;

        private ComboBox comboBoxClient;
        private ComboBox comboBoxApartment;

        private DateTimePicker datePickerDealDate;

        private DataGridView dataGridViewServices;
        private DataGridViewComboBoxColumn ColumnService;
        private DataGridViewTextBoxColumn ColumnCount;

        private Button ButtonSave;
        private Button ButtonCancel;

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
            labelClient = new Label();
            labelApartment = new Label();
            labelDealDate = new Label();

            comboBoxClient = new ComboBox();
            comboBoxApartment = new ComboBox();

            datePickerDealDate = new DateTimePicker();

            dataGridViewServices = new DataGridView();
            ColumnService = new DataGridViewComboBoxColumn();
            ColumnCount = new DataGridViewTextBoxColumn();

            ButtonSave = new Button();
            ButtonCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)dataGridViewServices)
                .BeginInit();

            SuspendLayout();

            // Клиент
            labelClient.AutoSize = true;
            labelClient.Location = new Point(20, 20);
            labelClient.Text = "Клиент:";

            comboBoxClient.DropDownStyle =
                ComboBoxStyle.DropDownList;

            comboBoxClient.Location = new Point(130, 17);
            comboBoxClient.Size = new Size(300, 28);

            // Квартира
            labelApartment.AutoSize = true;
            labelApartment.Location = new Point(20, 60);
            labelApartment.Text = "Квартира:";

            comboBoxApartment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            comboBoxApartment.Location = new Point(130, 57);
            comboBoxApartment.Size = new Size(300, 28);

            // Дата сделки
            labelDealDate.AutoSize = true;
            labelDealDate.Location = new Point(20, 100);
            labelDealDate.Text = "Дата сделки:";

            datePickerDealDate.Format =
                DateTimePickerFormat.Short;

            datePickerDealDate.Location = new Point(130, 97);
            datePickerDealDate.Size = new Size(180, 27);
            datePickerDealDate.Name = "datePickerDealDate";

            // Услуги
            dataGridViewServices.Location = new Point(20, 145);
            dataGridViewServices.Size = new Size(410, 170);

            dataGridViewServices.AllowUserToAddRows = true;
            dataGridViewServices.AllowUserToDeleteRows = true;
            dataGridViewServices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewServices.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    ColumnService,
                    ColumnCount
                });

            ColumnService.HeaderText = "Услуга";
            ColumnService.Name = "ColumnService";

            ColumnCount.HeaderText = "Количество";
            ColumnCount.Name = "ColumnCount";

            // Сохранение
            ButtonSave.Location = new Point(100, 335);
            ButtonSave.Size = new Size(130, 40);
            ButtonSave.Text = "Сохранить";
            ButtonSave.Click += ButtonSave_Click;

            // Отмена
            ButtonCancel.Location = new Point(250, 335);
            ButtonCancel.Size = new Size(130, 40);
            ButtonCancel.Text = "Отмена";
            ButtonCancel.Click += ButtonCancel_Click;

            // Форма
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;

            ClientSize = new Size(470, 400);

            Controls.Add(labelClient);
            Controls.Add(comboBoxClient);

            Controls.Add(labelApartment);
            Controls.Add(comboBoxApartment);

            Controls.Add(labelDealDate);
            Controls.Add(datePickerDealDate);

            Controls.Add(dataGridViewServices);

            Controls.Add(ButtonSave);
            Controls.Add(ButtonCancel);

            Name = "FormDealAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление сделки";

            ((System.ComponentModel.ISupportInitialize)dataGridViewServices)
                .EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}