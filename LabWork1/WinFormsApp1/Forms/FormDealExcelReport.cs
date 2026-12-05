
using LabWork1.Reports;
using LabWork1.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LabWork1.Forms
{
    public partial class FormDealExcelReport : Form
    {
        private readonly DealExcelReport _report;
        private readonly IServiceRepository _serviceRepository;
        private readonly ILogger<FormDealExcelReport> _logger;

        public FormDealExcelReport(
            DealExcelReport report,
            IServiceRepository serviceRepository,
            ILogger<FormDealExcelReport> logger)
        {
            InitializeComponent();

            _report = report;
            _serviceRepository = serviceRepository;
            _logger = logger;

            LoadServices();
        }

        // Загружаем услуги в выпадающий список
        private void LoadServices()
        {
            try
            {
                comboServices.DataSource = _serviceRepository.ReadServices();
                comboServices.DisplayMember = "Name";
                comboServices.ValueMember = "Id";
                comboServices.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка загрузки услуг");

                MessageBox.Show(
                    "Не удалось загрузить список услуг:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            // Проверяем выбор услуги
            if (comboServices.SelectedValue == null)
            {
                MessageBox.Show(
                    "Выберите услугу.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Проверяем даты
            if (dateFrom.Value.Date > dateTo.Value.Date)
            {
                MessageBox.Show(
                    "Начальная дата не может быть позже конечной.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "Файл Excel (*.xlsx)|*.xlsx";
            saveFileDialog.Title = "Сохранение отчёта";
            saveFileDialog.FileName = "Отчет_по_сделкам.xlsx";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                int serviceId = Convert.ToInt32(comboServices.SelectedValue);

                // Создаём Excel-отчёт
                _report.Generate(
                    saveFileDialog.FileName,
                    serviceId,
                    dateFrom.Value.Date,
                    dateTo.Value.Date);

                _logger.LogInformation(
                    "Создан Excel-отчёт. Услуга: {ServiceId}, период: {DateFrom} - {DateTo}",
                    serviceId,
                    dateFrom.Value.Date,
                    dateTo.Value.Date);

                MessageBox.Show(
                    "Отчёт Excel успешно создан.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании Excel-отчёта");

                MessageBox.Show(
                    "Не удалось создать отчёт:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}