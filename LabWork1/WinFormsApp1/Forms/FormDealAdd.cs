
using LabWork1.Entities;
using LabWork1.Repositories;

namespace LabWork1.Forms
{
    public partial class FormDealAdd : Form
    {
        private readonly IDealRepository _dealRepository;
        private readonly List<Service> _services;
        private int? _dealId;

        public int Id
        {
            set
            {
                try
                {
                    var deal = _dealRepository.ReadDealById(value);

                    if (deal == null)
                        throw new InvalidDataException(nameof(deal));

                    comboBoxClient.SelectedValue = deal.ClientId;
                    comboBoxApartment.SelectedValue = deal.ApartmentId;

                    _dealId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка при получении данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        public FormDealAdd(
            IClientRepository clientRepository,
            IApartmentRepository apartmentRepository,
            IServiceRepository serviceRepository,
            IDealRepository dealRepository,
            IProvidedServiceRepository providedServiceRepository)
        {
            InitializeComponent();

            _dealRepository = dealRepository
                ?? throw new ArgumentNullException(nameof(dealRepository));

            comboBoxClient.DataSource = clientRepository.ReadClients();
            comboBoxClient.DisplayMember = "FullName";
            comboBoxClient.ValueMember = "Id";

            comboBoxApartment.DataSource = apartmentRepository.ReadApartments();
            comboBoxApartment.DisplayMember = "Address";
            comboBoxApartment.ValueMember = "Id";

            _services = serviceRepository.ReadServices().ToList();

            ColumnService.DataSource = _services;
            ColumnService.DisplayMember = "Name";
            ColumnService.ValueMember = "Id";
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxClient.SelectedIndex < 0 ||
                    comboBoxApartment.SelectedIndex < 0)
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                // Завершаем редактирование текущей ячейки таблицы
                dataGridViewServices.EndEdit();

                // Создаём список выбранных услуг
                var services = new List<ProvidedService>();

                decimal totalAmount = 0;

                foreach (DataGridViewRow row in dataGridViewServices.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells["ColumnService"].Value == null ||
                        row.Cells["ColumnCount"].Value == null)
                        continue;

                    int serviceId = Convert.ToInt32(
                        row.Cells["ColumnService"].Value);

                    int quantity = Convert.ToInt32(
                        row.Cells["ColumnCount"].Value);

                    if (quantity <= 0)
                        throw new Exception("Количество услуги должно быть больше нуля");

                    // Находим выбранную услугу
                    var selectedService = _services.FirstOrDefault(
                        s => s.Id == serviceId);

                    if (selectedService == null)
                        throw new Exception("Выбранная услуга не найдена");

                    // Добавляем стоимость услуги с учётом количества
                    totalAmount += selectedService.Cost * quantity;

                    var service = ProvidedService.CreateElement(
                        0,
                        0,
                        serviceId,
                        quantity);

                    services.Add(service);
                }

                // Создаём сделку с рассчитанной суммой
                var deal = Deal.CreateOperation(
                    _dealId ?? 0,
                    (int)comboBoxClient.SelectedValue!,
                    (int)comboBoxApartment.SelectedValue!,
                    totalAmount);

                // Сохраняем сделку и связанные с ней услуги
                _dealRepository.SaveDealWithServices(deal, services);

                Close();
            }
            catch (Exception ex)
            {
                Exception error = ex;

                while (error.InnerException != null)
                {
                    error = error.InnerException;
                }

                MessageBox.Show(
                    error.Message,
                    "Подробная ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
