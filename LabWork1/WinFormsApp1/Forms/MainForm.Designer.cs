
namespace LabWork1
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStripMain;

        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;

        private ToolStripMenuItem клиентыToolStripMenuItem;
        private ToolStripMenuItem квартирыToolStripMenuItem;
        private ToolStripMenuItem услугиToolStripMenuItem;

        private ToolStripMenuItem сделкиToolStripMenuItem;
        private ToolStripMenuItem оказанныеУслугиToolStripMenuItem;

        // Новые пункты меню отчётов
        private ToolStripMenuItem wordReportToolStripMenuItem;
        private ToolStripMenuItem excelReportToolStripMenuItem;
        private ToolStripMenuItem pdfReportToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStripMain = new MenuStrip();

            справочникиToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();

            клиентыToolStripMenuItem = new ToolStripMenuItem();
            квартирыToolStripMenuItem = new ToolStripMenuItem();
            услугиToolStripMenuItem = new ToolStripMenuItem();

            сделкиToolStripMenuItem = new ToolStripMenuItem();
            оказанныеУслугиToolStripMenuItem = new ToolStripMenuItem();

            wordReportToolStripMenuItem = new ToolStripMenuItem();
            excelReportToolStripMenuItem = new ToolStripMenuItem();
            pdfReportToolStripMenuItem = new ToolStripMenuItem();

            // Главное меню
            menuStripMain.Items.AddRange(new ToolStripItem[]
            {
                справочникиToolStripMenuItem,
                операцииToolStripMenuItem,
                отчетыToolStripMenuItem
            });

            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Size = new Size(800, 24);

            // Меню справочников
            справочникиToolStripMenuItem.DropDownItems.AddRange(
                new ToolStripItem[]
                {
                    клиентыToolStripMenuItem,
                    квартирыToolStripMenuItem,
                    услугиToolStripMenuItem
                });

            справочникиToolStripMenuItem.Text = "Справочники";

            // Меню операций
            операцииToolStripMenuItem.DropDownItems.AddRange(
                new ToolStripItem[]
                {
                    сделкиToolStripMenuItem,
                    оказанныеУслугиToolStripMenuItem
                });

            операцииToolStripMenuItem.Text = "Операции";

            // Меню отчётов
            отчетыToolStripMenuItem.DropDownItems.AddRange(
                new ToolStripItem[]
                {
                    wordReportToolStripMenuItem,
                    excelReportToolStripMenuItem,
                    pdfReportToolStripMenuItem
                });

            отчетыToolStripMenuItem.Text = "Отчёты";

            // Пункты справочников
            клиентыToolStripMenuItem.Text = "Клиенты";
            клиентыToolStripMenuItem.Click += ClientsMenuItem_Click;

            квартирыToolStripMenuItem.Text = "Квартиры";
            квартирыToolStripMenuItem.Click += ApartmentsMenuItem_Click;

            услугиToolStripMenuItem.Text = "Услуги";
            услугиToolStripMenuItem.Click += ServicesMenuItem_Click;

            // Пункты операций
            сделкиToolStripMenuItem.Text = "Сделки";
            сделкиToolStripMenuItem.Click += DealsMenuItem_Click;

            оказанныеУслугиToolStripMenuItem.Text = "Оказанные услуги";
            оказанныеУслугиToolStripMenuItem.Click += ProvidedServicesMenuItem_Click;

            // Пункты отчётов
            wordReportToolStripMenuItem.Text = "Отчёт Word";
            wordReportToolStripMenuItem.Click += WordReportMenuItem_Click;

            excelReportToolStripMenuItem.Text = "Отчёт Excel";
            excelReportToolStripMenuItem.Click += ExcelReportMenuItem_Click;

            pdfReportToolStripMenuItem.Text = "Отчёт PDF";
            pdfReportToolStripMenuItem.Click += PdfReportMenuItem_Click;

            // Главное окно
            Controls.Add(menuStripMain);

            MainMenuStrip = menuStripMain;

            Text = "Агентство недвижимости";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(800, 450);
        }
    }
}