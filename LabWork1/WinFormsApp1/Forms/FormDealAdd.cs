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
                    {
                        throw new InvalidDataException(
                            "Сделка не найдена.");
                    }

                    comboBoxClient.SelectedValue = deal.ClientId;
                    comboBoxApartment.SelectedValue = deal.ApartmentId;

                    datePickerDealDate.Value = deal.DealDate.Date;

                    dataGridViewServices.Rows.Clear();

                    foreach (var providedService in deal.ProvidedServices)
                    {
                        int rowIndex = dataGridViewServices.Rows.Add();

                        dataGridViewServices
                            .Rows[rowIndex]
                            .Cells["ColumnService"]
                            .Value = providedService.ServiceId;

                        dataGridViewServices
                            .Rows[rowIndex]
                            .Cells["ColumnCount"]
                            .Value = providedService.Quantity;
                    }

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
            IDealRepository dealRepository)
        {
            InitializeComponent();

            _dealRepository = dealRepository
                ?? throw new ArgumentNullException(nameof(dealRepository));

            comboBoxClient.DataSource =
                clientRepository.ReadClients();

            comboBoxClient.DisplayMember = "FullName";
            comboBoxClient.ValueMember = "Id";

            comboBoxApartment.DataSource =
                apartmentRepository.ReadApartments();

            comboBoxApartment.DisplayMember = "Address";
            comboBoxApartment.ValueMember = "Id";

            _services = serviceRepository
                .ReadServices()
                .ToList();

            ColumnService.DataSource = _services;
            ColumnService.DisplayMember = "Name";
            ColumnService.ValueMember = "Id";

            datePickerDealDate.Value = DateTime.Today;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxClient.SelectedIndex < 0 ||
                    comboBoxApartment.SelectedIndex < 0)
                {
                    throw new Exception(
                        "Выберите клиента и квартиру.");
                }

                dataGridViewServices.EndEdit();

                var services = new List<ProvidedService>();

                decimal totalAmount = 0;

                foreach (DataGridViewRow row in dataGridViewServices.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells["ColumnService"].Value == null ||
                        row.Cells["ColumnCount"].Value == null)
                    {
                        continue;
                    }

                    int serviceId = Convert.ToInt32(
                        row.Cells["ColumnService"].Value);

                    int quantity = Convert.ToInt32(
                        row.Cells["ColumnCount"].Value);

                    if (quantity <= 0)
                    {
                        throw new Exception(
                            "Количество услуги должно быть больше нуля.");
                    }

                    var selectedService = _services.FirstOrDefault(
                        s => s.Id == serviceId);

                    if (selectedService == null)
                    {
                        throw new Exception(
                            "Выбранная услуга не найдена.");
                    }

                    totalAmount += selectedService.Cost * quantity;

                    services.Add(
                        ProvidedService.CreateElement(
                            0,
                            0,
                            serviceId,
                            quantity));
                }

                DateTime dealDate = datePickerDealDate.Value.Date;

                var deal = Deal.CreateOperation(
                    _dealId ?? 0,
                    Convert.ToInt32(comboBoxClient.SelectedValue),
                    Convert.ToInt32(comboBoxApartment.SelectedValue),
                    totalAmount,
                    dealDate);

                _dealRepository.SaveDealWithServices(
                    deal,
                    services);

                MessageBox.Show(
                    "Сделка успешно сохранена.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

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
                    "Ошибка при сохранении",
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