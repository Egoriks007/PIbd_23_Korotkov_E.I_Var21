
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LabWork1.Builders;
using LabWork1.Repositories;
using Microsoft.Extensions.Logging;

namespace LabWork1.Reports
{
    public class DirectoryReport
    {
        private readonly IClientRepository _clientRepository;
        private readonly IApartmentRepository _apartmentRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly ILogger<DirectoryReport> _logger;

        public DirectoryReport(
            IClientRepository clientRepository,
            IApartmentRepository apartmentRepository,
            IServiceRepository serviceRepository,
            ILogger<DirectoryReport> logger)
        {
            _clientRepository = clientRepository;
            _apartmentRepository = apartmentRepository;
            _serviceRepository = serviceRepository;
            _logger = logger;
        }

        public void Generate(
            string filePath,
            bool clients,
            bool apartments,
            bool services)
        {
            _logger.LogInformation(
                "Формирование Word-отчета. " +
                "Клиенты: {Clients}, " +
                "Квартиры: {Apartments}, " +
                "Услуги: {Services}",
                clients,
                apartments,
                services);

            try
            {
                if (!clients && !apartments && !services)
                {
                    throw new ArgumentException(
                        "Необходимо выбрать хотя бы один справочник.");
                }

                WordBuilder builder = new WordBuilder(filePath);

                builder.AddHeader(
                    "Справочники агентства недвижимости");

                builder.AddText(
                    "Отчет содержит сведения о выбранных справочниках.");

                // Справочник клиентов
                if (clients)
                {
                    var data = _clientRepository
                        .ReadClients()
                        .Select(c => new string[]
                        {
                            c.Id.ToString(),
                            c.FullName,
                            c.Phone,
                            c.Type.ToString()
                        })
                        .ToList();

                    builder.AddSubHeader("Клиенты");

                    builder.AddText(
                        $"Количество записей: {data.Count}");

                    builder.AddTable(
                        new[]
                        {
                            "ID",
                            "ФИО",
                            "Телефон",
                            "Тип клиента"
                        },
                        data);
                }

                // Справочник квартир
                if (apartments)
                {
                    var data = _apartmentRepository
                        .ReadApartments()
                        .Select(a => new string[]
                        {
                            a.Id.ToString(),
                            a.Address,
                            a.Area.ToString(
                                "0.00",
                                CultureInfo.InvariantCulture),
                            a.Price.ToString(
                                "0.00",
                                CultureInfo.InvariantCulture),
                            a.Renovation.ToString()
                        })
                        .ToList();

                    builder.AddSubHeader("Квартиры");

                    builder.AddText(
                        $"Количество записей: {data.Count}");

                    builder.AddTable(
                        new[]
                        {
                            "ID",
                            "Адрес",
                            "Площадь",
                            "Цена",
                            "Тип ремонта"
                        },
                        data);
                }

                // Справочник услуг
                if (services)
                {
                    var data = _serviceRepository
                        .ReadServices()
                        .Select(s => new string[]
                        {
                            s.Id.ToString(),
                            s.Name,
                            s.Cost.ToString(
                                "0.00",
                                CultureInfo.InvariantCulture)
                        })
                        .ToList();

                    builder.AddSubHeader("Услуги");

                    builder.AddText(
                        $"Количество записей: {data.Count}");

                    builder.AddTable(
                        new[]
                        {
                            "ID",
                            "Название услуги",
                            "Стоимость"
                        },
                        data);
                }

                builder.Build();

                _logger.LogInformation(
                    "Word-отчет успешно сформирован: {Path}",
                    filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка формирования Word-отчета");

                throw;
            }
        }
    }
}