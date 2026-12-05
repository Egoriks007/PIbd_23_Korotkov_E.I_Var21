
using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace LabWork1.Builders
{
    public class WordBuilder
    {
        private readonly WordprocessingDocument _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Не указан путь сохранения Word.");

            _document = WordprocessingDocument.Create(
                filePath,
                WordprocessingDocumentType.Document);

            MainDocumentPart mainPart =
                _document.AddMainDocumentPart();

            mainPart.Document = new Document();

            _body = mainPart.Document.AppendChild(
                new Body());
        }

        public WordBuilder AddHeader(string text)
        {
            Paragraph paragraph = new Paragraph();

            paragraph.Append(
                new ParagraphProperties(
                    new Justification
                    {
                        Val = JustificationValues.Center
                    }));

            Run run = new Run();

            run.Append(
                new RunProperties(
                    new Bold(),
                    new FontSize { Val = "32" }));

            run.Append(
                new Text(text ?? string.Empty)
                {
                    Space = SpaceProcessingModeValues.Preserve
                });

            paragraph.Append(run);
            _body.Append(paragraph);

            return this;
        }

        public WordBuilder AddText(string text)
        {
            Paragraph paragraph = new Paragraph();

            Run run = new Run();

            run.Append(
                new Text(text ?? string.Empty)
                {
                    Space = SpaceProcessingModeValues.Preserve
                });

            paragraph.Append(run);
            _body.Append(paragraph);

            return this;
        }

        public WordBuilder AddSubHeader(string text)
        {
            Paragraph paragraph = new Paragraph();

            Run run = new Run();

            run.Append(
                new RunProperties(
                    new Bold(),
                    new FontSize { Val = "26" }));

            run.Append(new Text(text ?? string.Empty));

            paragraph.Append(run);
            _body.Append(paragraph);

            return this;
        }

        public WordBuilder AddTable(
            string[] columns,
            List<string[]> rows)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentException(
                    "Таблица должна содержать столбцы.");

            rows ??= new List<string[]>();

            foreach (var row in rows)
            {
                if (row == null ||
                    row.Length != columns.Length)
                {
                    throw new ArgumentException(
                        "Количество значений строки не совпадает " +
                        "с количеством столбцов.");
                }
            }

            Table table = new Table();

            int totalWidth = 9360;

            int baseWidth = totalWidth / columns.Length;

            int remainder = totalWidth % columns.Length;

            int[] widths = Enumerable
                .Range(0, columns.Length)
                .Select(i =>
                    baseWidth + (i == columns.Length - 1
                        ? remainder
                        : 0))
                .ToArray();

            TableProperties properties = new TableProperties(
                new TableWidth
                {
                    Width = totalWidth.ToString(),
                    Type = TableWidthUnitValues.Dxa
                },
                new TableLayout
                {
                    Type = TableLayoutValues.Fixed
                },
                new TableBorders(
                    new TopBorder
                    {
                        Val = BorderValues.Single,
                        Size = 8,
                        Color = "4472C4"
                    },
                    new BottomBorder
                    {
                        Val = BorderValues.Single,
                        Size = 8,
                        Color = "4472C4"
                    },
                    new LeftBorder
                    {
                        Val = BorderValues.Single,
                        Size = 8,
                        Color = "4472C4"
                    },
                    new RightBorder
                    {
                        Val = BorderValues.Single,
                        Size = 8,
                        Color = "4472C4"
                    },
                    new InsideHorizontalBorder
                    {
                        Val = BorderValues.Single,
                        Size = 4,
                        Color = "B4C7E7"
                    },
                    new InsideVerticalBorder
                    {
                        Val = BorderValues.Single,
                        Size = 4,
                        Color = "B4C7E7"
                    }));

            table.Append(properties);

            TableGrid grid = new TableGrid();

            foreach (int width in widths)
            {
                grid.Append(
                    new GridColumn
                    {
                        Width = width.ToString()
                    });
            }

            table.Append(grid);

            // Заголовок таблицы.
            // First() и Skip() используются непосредственно
            // при формировании настоящей таблицы.

            TableRow headerRow = new TableRow();

            var headerCells = new[]
            {
                CreateHeaderCell(
                    columns.First(),
                    widths.First())
            }
            .Concat(
                columns.Skip(1).Select((column, index) =>
                    CreateHeaderCell(
                        column,
                        widths[index + 1])))
            .ToList();

            foreach (var cell in headerCells)
            {
                headerRow.Append(cell);
            }

            table.Append(headerRow);

            // Добавление строк данных через LINQ Select.

            var tableRows = rows.Select(row =>
                new TableRow(
                    row.Select((value, index) =>
                        CreateDataCell(
                            value,
                            widths[index]))
                    .ToArray()))
                .ToList();

            foreach (var row in tableRows)
            {
                table.Append(row);
            }

            _body.Append(table);

            AddText("");

            return this;
        }

        private TableCell CreateHeaderCell(
            string text,
            int width)
        {
            TableCell cell = new TableCell();

            cell.Append(
                new TableCellProperties(
                    new TableCellWidth
                    {
                        Width = width.ToString(),
                        Type = TableWidthUnitValues.Dxa
                    },
                    new Shading
                    {
                        Fill = "D9EAF7",
                        Val = ShadingPatternValues.Clear
                    }));

            Paragraph paragraph = new Paragraph();

            Run run = new Run();

            run.Append(
                new RunProperties(
                    new Bold()));

            run.Append(
                new Text(text ?? string.Empty)
                {
                    Space = SpaceProcessingModeValues.Preserve
                });

            paragraph.Append(run);

            cell.Append(paragraph);

            return cell;
        }

        private TableCell CreateDataCell(
            string text,
            int width)
        {
            TableCell cell = new TableCell();

            cell.Append(
                new TableCellProperties(
                    new TableCellWidth
                    {
                        Width = width.ToString(),
                        Type = TableWidthUnitValues.Dxa
                    }));

            Paragraph paragraph = new Paragraph();

            Run run = new Run();

            run.Append(
                new Text(text ?? string.Empty)
                {
                    Space = SpaceProcessingModeValues.Preserve
                });

            paragraph.Append(run);

            cell.Append(paragraph);

            return cell;
        }

        public void Build()
        {
            try
            {
                _body.Append(
                    new SectionProperties(
                        new PageSize
                        {
                            Width = 11906,
                            Height = 16838
                        },
                        new PageMargin
                        {
                            Top = 1134,
                            Bottom = 1134,
                            Left = 850,
                            Right = 850
                        }));

                _document.MainDocumentPart.Document.Save();
            }
            finally
            {
                _document.Dispose();
            }
        }
    }
}