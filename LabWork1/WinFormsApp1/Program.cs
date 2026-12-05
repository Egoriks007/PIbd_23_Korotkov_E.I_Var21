using PdfSharp;
using PdfSharp.Fonts;
using LabWork1.Data;
using LabWork1.Forms;
using LabWork1.Reports;
using LabWork1.Repositories;
using LabWork1.Repositories.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace LabWork1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            PdfSharpLicense.SetAgplLicense();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            ApplicationConfiguration.Initialize();

            using var container = CreateContainer();

            try
            {
                Application.Run(container.Resolve<MainForm>());
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddSerilog(Log.Logger);
            });

            container.RegisterInstance<ILoggerFactory>(
                loggerFactory);

            // Контекст базы данных
            container.RegisterType<AppDbContext>(new TransientLifetimeManager());

            // Репозитории
            container.RegisterType<IClientRepository,ClientRepository>(new TransientLifetimeManager());

            container.RegisterType<IApartmentRepository,ApartmentRepository>(new TransientLifetimeManager());

            container.RegisterType<IServiceRepository,ServiceRepository>(new TransientLifetimeManager());

            container.RegisterType<IDealRepository,DealRepository>(new TransientLifetimeManager());

            container.RegisterType<IProvidedServiceRepository,ProvidedServiceRepository>(new TransientLifetimeManager());

            // Логгеры репозиториев
            container.RegisterFactory<ILogger<ClientRepository>>(c => loggerFactory.CreateLogger<ClientRepository>());

            container.RegisterFactory<ILogger<ApartmentRepository>>(c => loggerFactory.CreateLogger<ApartmentRepository>());

            container.RegisterFactory<ILogger<ServiceRepository>>(c => loggerFactory.CreateLogger<ServiceRepository>());

            container.RegisterFactory<ILogger<DealRepository>>(c => loggerFactory.CreateLogger<DealRepository>());

            container.RegisterFactory<ILogger<ProvidedServiceRepository>>(c => loggerFactory.CreateLogger<ProvidedServiceRepository>());

            // Логгеры отчетов
            container.RegisterFactory<ILogger<DirectoryReport>>(c => loggerFactory.CreateLogger<DirectoryReport>());

            container.RegisterFactory<ILogger<DealExcelReport>>(c => loggerFactory.CreateLogger<DealExcelReport>());

            container.RegisterFactory<ILogger<DealPdfReport>>(c => loggerFactory.CreateLogger<DealPdfReport>());

            // Логгеры форм
            container.RegisterFactory<ILogger<FormDirectoryReport>>(c => loggerFactory.CreateLogger<FormDirectoryReport>());

            container.RegisterFactory<ILogger<FormDealExcelReport>>(c => loggerFactory.CreateLogger<FormDealExcelReport>());

            container.RegisterFactory<ILogger<FormDealPdfReport>>(c => loggerFactory.CreateLogger<FormDealPdfReport>());

            // Построители документов
            container.RegisterType<LabWork1.Builders.WordBuilder>();
            container.RegisterType<LabWork1.Builders.ExcelBuilder>();
            container.RegisterType<LabWork1.Builders.PdfBuilder>();

            // Классы отчетов
            container.RegisterType<DirectoryReport>();
            container.RegisterType<DealExcelReport>();
            container.RegisterType<DealPdfReport>();

            // Формы отчетов
            container.RegisterType<FormDirectoryReport>();
            container.RegisterType<FormDealExcelReport>();
            container.RegisterType<FormDealPdfReport>();

            // Главное окно
            container.RegisterType<MainForm>();

            container.RegisterInstance<IUnityContainer>(container);

            return container;
        }
    }
}