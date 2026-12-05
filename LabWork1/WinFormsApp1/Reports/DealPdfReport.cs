using System;
using System.Linq;
using LabWork1.Builders;
using LabWork1.Repositories;
using Microsoft.Extensions.Logging;

namespace LabWork1.Reports
{
    public class DealPdfReport
    {
        private readonly IDealRepository _dealRepository;
        private readonly ILogger<DealPdfReport> _logger;

        public DealPdfReport(
            IDealRepository dealRepository,
            ILogger<DealPdfReport> logger)
        {
            _dealRepository = dealRepository
                ?? throw new ArgumentNullException(nameof(dealRepository));

            _logger = logger
                ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Generate(
            string filePath,
            DateTime selectedDate)
        {
            _logger.LogInformation(
                "Формирование PDF-отчета. Дата: {Date}",
                selectedDate.Date);

            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new ArgumentException(
                        "Не указан путь сохранения PDF.");
                }

                var deals = _dealRepository
                    .ReadDeals()
                    .Where(d =>
                        d.DealDate.Date == selectedDate.Date)
                    .ToList();

                decimal totalAmount = deals.Sum(
                    d => d.TotalAmount);

                var builder = new PdfBuilder(filePath);

                builder.AddHeader(
                    "Отчет по сделкам агентства недвижимости");

                builder.AddText(
                    "Дата отчета: " +
                    selectedDate.ToString("dd.MM.yyyy"));

                builder.AddText(
                    "Количество сделок: " +
                    deals.Count);

                builder.AddText(
                    "Общая сумма сделок: " +
                    totalAmount.ToString("N2") +
                    " руб.");

                if (deals.Count == 0)
                {
                    builder.AddText(
                        "За выбранную дату сделки отсутствуют.");

                    builder.AddText(
                        "Для построения диаграммы необходимо " +
                        "добавить сделки с этой датой.");
                }
                else
                {
                    // Формируем название каждой сделки.
                    // Оно будет одинаковым в диаграмме и сводке.
                    var chartData = deals
                        .Select(d => (
                            Caption: $"{d.Client?.FullName ?? "Клиент не указан"} — " +
                                     $"{d.Apartment?.Address ?? "Квартира не указана"}",
                            Value: (double)d.TotalAmount))
                        .ToList();

                    builder.AddText(
                        "Распределение сумм по отдельным сделкам:");

                    // Диаграмма по отдельным сделкам.
                    builder.AddPieChart(
                        "Распределение сделок по сумме",
                        chartData);

                    // Сводка по каждой сделке.
                    builder.AddText("Сводка по сделкам:");

                    foreach (var deal in deals)
                    {
                        string dealName =
                            $"{deal.Client?.FullName ?? "Клиент не указан"} — " +
                            $"{deal.Apartment?.Address ?? "Квартира не указана"}";

                        int quantity = deal.ProvidedServices?
                            .Sum(ps => ps.Quantity) ?? 0;

                        builder.AddText(
                            $"Название сделки: {dealName}; " +
                            $"Сумма: {deal.TotalAmount:N2} руб.; " +
                            $"Количество услуг: {quantity}");
                    }
                }

                builder.Build();

                _logger.LogInformation(
                    "PDF-отчет успешно сформирован. " +
                    "Дата: {Date}, сделок: {Count}, " +
                    "сумма: {Amount}, файл: {Path}",
                    selectedDate.Date,
                    deals.Count,
                    totalAmount,
                    filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка формирования PDF-отчета");

                throw;
            }
        }
    }
}