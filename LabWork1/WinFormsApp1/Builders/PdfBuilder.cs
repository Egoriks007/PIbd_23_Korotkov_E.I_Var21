
using System;
using System.Collections.Generic;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace LabWork1.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;
        private readonly string _filePath;

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Не указан путь сохранения PDF.");

            _filePath = filePath;

            _document = new Document();

            _document.Info.Title =
                "Отчет агентства недвижимости";

            _document.Info.Subject =
                "Отчет по сделкам";

            DefineStyles();

            _section = _document.AddSection();

            _section.PageSetup.PageFormat = PageFormat.A4;

            _section.PageSetup.TopMargin =
                Unit.FromCentimeter(2);

            _section.PageSetup.BottomMargin =
                Unit.FromCentimeter(2);

            _section.PageSetup.LeftMargin =
                Unit.FromCentimeter(2);

            _section.PageSetup.RightMargin =
                Unit.FromCentimeter(2);
        }

        private void DefineStyles()
        {
            Style normal = _document.Styles["Normal"];

            normal.Font.Name = "Arial";
            normal.Font.Size = 10;

            Style heading = _document.Styles.AddStyle(
                "ReportHeader",
                "Normal");

            heading.Font.Name = "Arial";
            heading.Font.Size = 18;
            heading.Font.Bold = true;

            heading.ParagraphFormat.Alignment =
                ParagraphAlignment.Center;

            heading.ParagraphFormat.SpaceAfter =
                Unit.FromCentimeter(0.7);
        }

        public PdfBuilder AddHeader(string text)
        {
            Paragraph paragraph =
                _section.AddParagraph(text, "ReportHeader");

            paragraph.Format.SpaceAfter =
                Unit.FromCentimeter(0.5);

            return this;
        }

        public PdfBuilder AddText(string text)
        {
            Paragraph paragraph =
                _section.AddParagraph(text ?? string.Empty);

            paragraph.Format.SpaceAfter =
                Unit.FromCentimeter(0.3);

            return this;
        }

        public PdfBuilder AddPieChart(
            string title,
            List<(string Caption, double Value)> data)
        {
            var validData = (data ?? new())
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.Caption) &&
                    x.Value > 0 &&
                    !double.IsNaN(x.Value) &&
                    !double.IsInfinity(x.Value))
                .ToList();

            if (validData.Count == 0)
            {
                AddText(
                    "Нет положительных данных для построения диаграммы.");

                return this;
            }

            var chart = new Chart(ChartType.Pie2D);

            var series = chart.SeriesCollection.AddSeries();

            series.Add(
                validData
                    .Select(x => x.Value)
                    .ToArray());

            var xseries = chart.XValues.AddXSeries();

            xseries.Add(
                validData
                    .Select(x => x.Caption)
                    .ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;

            chart.DataLabel.Position =
                DataLabelPosition.OutsideEnd;

            chart.Width = Unit.FromCentimeter(16);

            chart.Height = Unit.FromCentimeter(12);

            Paragraph chartTitle = chart.TopArea.AddParagraph(title);

            chartTitle.Format.Font.Bold = true;
            chartTitle.Format.Font.Size = 12;

            chartTitle.Format.Alignment =
                ParagraphAlignment.Center;

            chart.TopArea.AddLegend();

            _section.Add(chart);

            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer(true)
            {
                Document = _document
            };

            renderer.RenderDocument();

            renderer.PdfDocument.Save(_filePath);
        }
    }
}