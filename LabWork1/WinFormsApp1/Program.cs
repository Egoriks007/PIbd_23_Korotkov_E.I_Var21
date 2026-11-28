
using LabWork1.Data;
using LabWork1.Forms;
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
            ApplicationConfiguration.Initialize();

            var container = CreateContainer();

            Application.Run(container.Resolve<MainForm>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            // Загружаем настройки из appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            // Создаем Serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            // Создаем фабрику логгеров
            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddSerilog(Log.Logger);
            });

            container.RegisterInstance<ILoggerFactory>(loggerFactory);

            // Регистрируем контекст базы данных
            container.RegisterType<AppDbContext>(
                new TransientLifetimeManager());

            // Регистрируем логгеры репозиториев
            container.RegisterFactory<ILogger<ClientRepository>>(c => loggerFactory.CreateLogger<ClientRepository>());

            container.RegisterFactory<ILogger<ApartmentRepository>>(c => loggerFactory.CreateLogger<ApartmentRepository>());

            container.RegisterFactory<ILogger<ServiceRepository>>(c => loggerFactory.CreateLogger<ServiceRepository>());

            container.RegisterFactory<ILogger<DealRepository>>(c => loggerFactory.CreateLogger<DealRepository>());

            container.RegisterFactory<ILogger<ProvidedServiceRepository>>(c => loggerFactory.CreateLogger<ProvidedServiceRepository>());

            // Регистрируем репозитории
            container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());

            container.RegisterType<IApartmentRepository, ApartmentRepository>(new TransientLifetimeManager());

            container.RegisterType<IServiceRepository, ServiceRepository>(new TransientLifetimeManager());

            container.RegisterType<IDealRepository, DealRepository>(new TransientLifetimeManager());

            container.RegisterType<IProvidedServiceRepository, ProvidedServiceRepository>(new TransientLifetimeManager());

            // Регистрируем Unity-контейнер
            container.RegisterInstance<IUnityContainer>(container);

            return container;
        }
    }
}
