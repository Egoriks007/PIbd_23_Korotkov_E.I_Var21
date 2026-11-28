using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LabWork1.Entities;
using LabWork1.Repositories;

namespace LabWork1.Forms
{
    public partial class FormServiceEdit : Form
    {
        private readonly IServiceRepository _serviceRepository;
        private int? _serviceId;

        public int Id
        {
            set
            {
                try
                {
                    var service = _serviceRepository.ReadServiceById(value);
                    if (service == null) throw new InvalidDataException(nameof(service));

                    textBoxName.Text = service.Name;
                    numericUpDownCost.Value = service.Cost;
                    _serviceId = value;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        public FormServiceEdit(IServiceRepository serviceRepository)
        {
            InitializeComponent();
            _serviceRepository = serviceRepository ?? throw new ArgumentNullException(nameof(serviceRepository));
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBoxName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show(
                        "Введите название услуги",
                        "Проверка данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                decimal cost = numericUpDownCost.Value;

                var service = Service.CreateEntity(
                    _serviceId ?? 0,
                    name,
                    cost);

                if (_serviceId.HasValue)
                {
                    _serviceRepository.UpdateService(service);
                }
                else
                {
                    _serviceRepository.CreateService(service);
                }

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

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();
    }
}