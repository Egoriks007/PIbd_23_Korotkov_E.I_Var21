
using System;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using LabWork1.Reports;

namespace LabWork1.Forms
{
    public partial class FormDealPdfReport : Form
    {
        private readonly DealPdfReport _report;
        private readonly ILogger<FormDealPdfReport> _logger;

        public FormDealPdfReport(
            DealPdfReport report,
            ILogger<FormDealPdfReport> logger)
        {
            InitializeComponent();

            _report = report;
            _logger = logger;
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "PDF-файл (*.pdf)|*.pdf";
            saveFileDialog.Title = "Сохранение отчёта";
            saveFileDialog.FileName = "Отчет_по_сделкам.pdf";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                DateTime selectedDate = datePicker.Value.Date;

                // Создаём PDF-отчёт за выбранную дату
                _report.Generate(
                    saveFileDialog.FileName,
                    selectedDate);

                _logger.LogInformation(
                    "Создан PDF-отчёт за дату {SelectedDate}",
                    selectedDate);

                MessageBox.Show(
                    "Отчёт PDF успешно создан.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании PDF-отчёта");

                MessageBox.Show(
                    "Не удалось создать отчёт:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}