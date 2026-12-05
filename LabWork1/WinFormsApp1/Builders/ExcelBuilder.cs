
using System;
using System.Collections.Generic;
using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using SpreadsheetFont = DocumentFormat.OpenXml.Spreadsheet.Font;
using SpreadsheetColor = DocumentFormat.OpenXml.Spreadsheet.Color;

namespace LabWork1.Builders
{
    public class ExcelBuilder : IDisposable
    {
        private readonly SpreadsheetDocument _document;
        private readonly WorksheetPart _worksheetPart;
        private readonly SheetData _sheetData;
        private readonly Columns _columns;

        private bool _isBuilt;
        private bool _isDisposed;

        public ExcelBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Не указан путь сохранения Excel.");

            _document = SpreadsheetDocument.Create(
                filePath,
                SpreadsheetDocumentType.Workbook);

            WorkbookPart workbookPart =  _document.AddWorkbookPart();

            workbookPart.Workbook = new Workbook();

            _worksheetPart = workbookPart.AddNewPart<WorksheetPart>();

            _sheetData = new SheetData();
            _columns = new Columns();

            _worksheetPart.Worksheet = new Worksheet(_columns, _sheetData);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

            Sheet sheet = new Sheet
            {
                Id = workbookPart.GetIdOfPart(_worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            };

            sheets.Append(sheet);

            AddStyles(workbookPart);
        }

        private void AddStyles(WorkbookPart workbookPart)
        {
            WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();

            Fonts fonts = new Fonts( new SpreadsheetFont( new FontSize { Val = 11 }, new FontName { Val = "Arial" }),

                new SpreadsheetFont( new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Arial" })
            );

            fonts.Count = 2;

            Fills fills = new Fills(
                new Fill(
                    new PatternFill
                    {
                        PatternType = PatternValues.None
                    }),

                new Fill(
                    new PatternFill
                    {
                        PatternType = PatternValues.Gray125
                    }),

                new Fill(
                    new PatternFill(
                        new ForegroundColor
                        {
                            Rgb = "FFD9EAF7"
                        })
                    {
                        PatternType = PatternValues.Solid
                    })
            );

            fills.Count = 3;

            Borders borders = new Borders(
                new Border(),

                new Border(
                    new LeftBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new SpreadsheetColor
                        {
                            Rgb = "FFB4C7E7"
                        }
                    },

                    new RightBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new SpreadsheetColor
                        {
                            Rgb = "FFB4C7E7"
                        }
                    },

                    new TopBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new SpreadsheetColor
                        {
                            Rgb = "FFB4C7E7"
                        }
                    },

                    new BottomBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new SpreadsheetColor
                        {
                            Rgb = "FFB4C7E7"
                        }
                    },

                    new DiagonalBorder()
                )
            );

            borders.Count = 2;

            CellStyleFormats cellStyleFormats =
                new CellStyleFormats(
                    new CellFormat());

            cellStyleFormats.Count = 1;

            CellFormats cellFormats = new CellFormats(
                // 0 - обычный стиль
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 0,
                    ApplyFont = true
                },

                // 1 - заголовок
                new CellFormat
                {
                    FontId = 1,
                    FillId = 2,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    Alignment = new Alignment
                    {
                        Horizontal =
                            HorizontalAlignmentValues.Center,
                        Vertical =
                            VerticalAlignmentValues.Center,
                        WrapText = true
                    }
                },

                // 2 - данные
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    ApplyBorder = true,
                    Alignment = new Alignment
                    {
                        Vertical =
                            VerticalAlignmentValues.Center,
                        WrapText = true
                    }
                },

                // 3 - итоги
                new CellFormat
                {
                    FontId = 1,
                    FillId = 2,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    Alignment = new Alignment
                    {
                        Horizontal =
                            HorizontalAlignmentValues.Center,
                        Vertical =
                            VerticalAlignmentValues.Center,
                        WrapText = true
                    }
                }
            );

            cellFormats.Count = 4;

            CellStyles cellStyles = new CellStyles(
                new CellStyle
                {
                    Name = "Normal",
                    FormatId = 0,
                    BuiltinId = 0
                });

            cellStyles.Count = 1;

            Stylesheet stylesheet = new Stylesheet(
                fonts,
                fills,
                borders,
                cellStyleFormats,
                cellFormats,
                cellStyles);

            stylesPart.Stylesheet = stylesheet;
            stylesheet.Save();
        }

        public ExcelBuilder AddHeader(string text)
        {
            Row row = new Row();

            row.Append(CreateCell(text, 1));

            _sheetData.Append(row);

            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            Row row = new Row();

            row.Append(CreateCell(text, 0));

            _sheetData.Append(row);

            return this;
        }

        public ExcelBuilder AddTable(
            string[] columns,
            List<string[]> rows)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentException(
                    "Таблица должна содержать столбцы.");

            rows ??= new List<string[]>();

            foreach (string[] row in rows)
            {
                if (row == null ||
                    row.Length != columns.Length)
                {
                    throw new ArgumentException(
                        "Количество значений не совпадает " +
                        "с количеством столбцов.");
                }
            }

            // Настраиваем ширину столбцов.
            for (int i = 0; i < columns.Length; i++)
            {
                double width = Math.Min(
                    36,
                    Math.Max(12, columns[i].Length * 1.5));

                _columns.Append(
                    new Column
                    {
                        Min = (uint)(i + 1),
                        Max = (uint)(i + 1),
                        Width = width,
                        CustomWidth = true
                    });
            }

            // Заголовок таблицы.
            Row headerRow = new Row
            {
                Height = 30,
                CustomHeight = true
            };

            foreach (string column in columns)
            {
                headerRow.Append(
                    CreateCell(column, 1));
            }

            _sheetData.Append(headerRow);

            // Строки данных.
            foreach (string[] values in rows)
            {
                Row dataRow = new Row();

                foreach (string value in values)
                {
                    dataRow.Append(
                        CreateCell(value, 2));
                }

                _sheetData.Append(dataRow);
            }

            return this;
        }

        public ExcelBuilder AddTotalRow(string[] values)
        {
            if (values == null || values.Length == 0)
                throw new ArgumentException(
                    "Строка итогов не может быть пустой.");

            Row row = new Row
            {
                Height = 25,
                CustomHeight = true
            };

            foreach (string value in values)
            {
                row.Append(
                    CreateCell(value, 3));
            }

            _sheetData.Append(row);

            return this;
        }

        private Cell CreateCell(
            string value,
            uint styleIndex)
        {
            value ??= string.Empty;

            Cell cell = new Cell
            {
                StyleIndex = styleIndex
            };

            // Числа записываем как числовые значения Excel.
            if (decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal number))
            {
                cell.DataType = CellValues.Number;

                cell.CellValue = new CellValue(
                    number.ToString(
                        CultureInfo.InvariantCulture));
            }
            else
            {
                cell.DataType = CellValues.InlineString;

                cell.InlineString = new InlineString(
                    new Text(value)
                    {
                        Space =
                            SpaceProcessingModeValues.Preserve
                    });
            }

            return cell;
        }

        public void Build()
        {
            if (_isBuilt)
                return;

            try
            {
                _worksheetPart.Worksheet.Save();

                _document.WorkbookPart.Workbook.Save();

                _isBuilt = true;
            }
            finally
            {
                Dispose();
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _document.Dispose();

            _isDisposed = true;
        }
    }
}