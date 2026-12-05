
using System;
using System.Globalization;
using System.Linq;
using LabWork1.Builders;
using LabWork1.Repositories;
using Microsoft.Extensions.Logging;

namespace LabWork1.Reports
{
    public class DealExcelReport
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IDealRepository _dealRepository;
        private readonly ILogger<DealExcelReport> _logger;

        public DealExcelReport(
            IServiceRepository serviceRepository,
            IDealRepository dealRepository,
            ILogger<DealExcelReport> logger)
        {
            _serviceRepository = serviceRepository;
            _dealRepository = dealRepository;
            _logger = logger;
        }

        public void Generate(
            string filePath,
            int serviceId,
            DateTime dateFrom,
            DateTime dateTo)
        {
            _logger.LogInformation( "Формирование Excel-отчета. " + "Услуга: {ServiceId}, период: {DateFrom} - {DateTo}",
                serviceId,
                dateFrom,
                dateTo);

            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    throw new ArgumentException("Не указан путь сохранения.");

                if (dateFrom.Date > dateTo.Date)
                    throw new ArgumentException("Начальная дата не может быть позже конечной.");

                var selectedService =
                    _serviceRepository.ReadServiceById(serviceId);

                if (selectedService == null)
                    throw new InvalidOperationException("Выбранная услуга не найдена.");

                // Получаем сделки за указанный период.
                var deals = _dealRepository
                    .ReadDeals()
                    .Where(d =>
                        d.DealDate.Date >= dateFrom.Date &&
                        d.DealDate.Date <= dateTo.Date)
                    .ToList();

                // Получаем только оказанные услуги,
                // соответствующие выбранному справочнику.
                var reportData = deals
                    .SelectMany(d =>
                        d.ProvidedServices
                            .Where(ps =>
                                ps.ServiceId == serviceId)
                            .Select(ps => new
                            {
                                DealId = d.Id,
                                Date = d.DealDate,
                                Client = d.Client.FullName,
                                Apartment = d.Apartment.Address,
                                Quantity = ps.Quantity,
                                ServiceCost = ps.Service.Cost,
                                ServiceTotal =
                                    ps.Quantity * ps.Service.Cost,
                                DealTotal = d.TotalAmount
                            }))
                    .ToList();

                // Формируем строки Excel.
                var rows = reportData
                    .Select(x => new string[]
                    {
                        x.DealId.ToString(),

                        x.Date.ToString("dd.MM.yyyy"),

                        x.Client,

                        x.Apartment,

                        x.Quantity.ToString(),

                        x.ServiceCost.ToString("0.00", CultureInfo.InvariantCulture),

                        x.ServiceTotal.ToString("0.00", CultureInfo.InvariantCulture),

                        x.DealTotal.ToString("0.00", CultureInfo.InvariantCulture)
                    })
                    .ToList();

                // Итоги по оказанным услугам.
                int totalQuantity = reportData.Sum(x => x.Quantity);

                decimal totalServiceCost = reportData.Sum(x => x.ServiceTotal);

                // Сумма сделок считается по уникальным ID.
                decimal totalDealsAmount = reportData
                    .GroupBy(x => x.DealId)
                    .Select(g => g.First().DealTotal)
                    .Sum();

                using ExcelBuilder builder =
                    new ExcelBuilder(filePath);

                builder.AddHeader("Отчет по операциям агентства недвижимости");

                builder.AddText("Выбранная услуга: " + selectedService.Name);

                builder.AddText("Период: " + dateFrom.ToString("dd.MM.yyyy") + " - " + dateTo.ToString("dd.MM.yyyy"));

                builder.AddText( "Количество записей: " + reportData.Count);

                string[] columns =
                {
                    "ID сделки",
                    "Дата",
                    "Клиент",
                    "Квартира",
                    "Количество",
                    "Цена услуги",
                    "Стоимость услуги",
                    "Сумма сделки"
                };

                if (rows.Count == 0)
                {
                    builder.AddText("За выбранный период операций " + "с указанной услугой не найдено.");
                }

                builder.AddTable(columns, rows);

                string[] totalRow =
                {
                    "",
                    "",
                    "ИТОГО:",
                    "",
                    totalQuantity.ToString(),
                    "",
                    totalServiceCost.ToString("0.00", CultureInfo.InvariantCulture),
                    totalDealsAmount.ToString("0.00", CultureInfo.InvariantCulture)
                };

                builder.AddTotalRow(totalRow);

                builder.Build();

                _logger.LogInformation(
                    "Excel-отчет успешно сформирован. " +
                    "Путь: {Path}. Количество записей: {Count}. " +
                    "Количество услуг: {Quantity}. " +
                    "Стоимость услуг: {Cost}",
                    filePath,
                    reportData.Count,
                    totalQuantity,
                    totalServiceCost);
            }
            catch (Exception ex)
            {
                _logger.LogError( ex, "Ошибка формирования Excel-отчета");

                throw;
            }
        }
    }
}