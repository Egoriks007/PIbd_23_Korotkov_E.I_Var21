
using System;
using System.Windows.Forms;
using Unity;
using LabWork1.Forms;

namespace LabWork1
{
    public partial class MainForm : Form
    {
        private readonly IUnityContainer _container;

        public MainForm(IUnityContainer container)
        {
            InitializeComponent();

            _container = container ??
                throw new ArgumentNullException(nameof(container));
        }

        // Открытие формы клиентов
        private void ClientsMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormClients>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие формы квартир
        private void ApartmentsMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormApartments>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие формы услуг
        private void ServicesMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormServices>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие формы сделок
        private void DealsMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormDeals>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие формы оказанных услуг
        private void ProvidedServicesMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormProvidedServices>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие Word-отчёта
        private void WordReportMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormDirectoryReport>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие Excel-отчёта
        private void ExcelReportMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormDealExcelReport>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие PDF-отчёта
        private void PdfReportMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormDealPdfReport>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}