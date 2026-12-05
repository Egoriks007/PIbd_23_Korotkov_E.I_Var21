
using System;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using LabWork1.Reports;

namespace LabWork1.Forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly DirectoryReport _report;
        private readonly ILogger<FormDirectoryReport> _logger;

        public FormDirectoryReport(
            DirectoryReport report,
            ILogger<FormDirectoryReport> logger)
        {
            InitializeComponent();

            _report = report;
            _logger = logger;
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрал ли пользователь хотя бы один справочник
            if (!checkClients.Checked &&
                !checkApartments.Checked &&
                !checkServices.Checked)
            {
                MessageBox.Show(
                    "Выберите хотя бы один справочник.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Настраиваем сохранение Word-файла
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "Документ Word (*.docx)|*.docx";
            saveFileDialog.Title = "Сохранение отчёта";
            saveFileDialog.FileName = "Отчет_по_справочникам.docx";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                // Создаём отчёт с выбранными справочниками
                _report.Generate(
                    saveFileDialog.FileName,
                    checkClients.Checked,
                    checkApartments.Checked,
                    checkServices.Checked);

                _logger.LogInformation(
                    "Создан Word-отчёт. Клиенты: {Clients}, Квартиры: {Apartments}, Услуги: {Services}",
                    checkClients.Checked,
                    checkApartments.Checked,
                    checkServices.Checked);

                MessageBox.Show(
                    "Отчёт Word успешно создан.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании Word-отчёта");

                MessageBox.Show(
                    "Не удалось создать отчёт:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}