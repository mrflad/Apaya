using ClosedXML.Excel;
using PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using QRCoder;
using SCBR.Models.Piditi;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SCBR.Services
{
    public class PiditiBRService
    {
		// Metode untuk menghasilkan file Excel dari data
	

		public async Task<byte[]> ExportProgress(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Import Progress");



                    worksheet.Cell(row, 1).Value = "Wave Number";
                    worksheet.Cell(row, 2).Value = "ShipmentId";
                    worksheet.Cell(row, 3).Value = "Item No";
                    worksheet.Cell(row, 4).Value = "Description";
                    worksheet.Cell(row, 5).Value = "Internal Shipment Number";
                    worksheet.Cell(row, 6).Value = "Original Total Qty Picklist";
                    //worksheet.Cell(row, 7).Value = "Adjusted QtyPicklist";
                    worksheet.Cell(row, 7).Value = "Diferent";
                    worksheet.Cell(row, 8).Value = "Lottable2";
                    worksheet.Cell(row, 9).Value = "NoContainer";
                    worksheet.Cell(row, 10).Value = "NoContainerExcISN";
                    worksheet.Cell(row, 11).Value = "StatusScaleDC";



                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["WaveNumber"].ToString();
                        worksheet.Cell(row, 2).Value = item["ShipmentId"].ToString();
                        worksheet.Cell(row, 3).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 4).Value = item["Description"].ToString();
                        worksheet.Cell(row, 5).Value = item["InternalShipmentNumber"].ToString();
                        worksheet.Cell(row, 6).Value = Convert.ToInt32(item["OriginalTotalQtyPicklist"]);
                       // worksheet.Cell(row, 7).Value = Convert.ToInt32(item["AdjustedQtyPicklist"]);
                        worksheet.Cell(row, 7).Value = Convert.ToInt32(item["Diferent"]);
                        worksheet.Cell(row, 8).Value = item["Lottable2"].ToString();
                        worksheet.Cell(row, 9).Value = item["NoContainer"].ToString();
                        worksheet.Cell(row, 10).Value = item["NoContainerExcISN"].ToString();
                        worksheet.Cell(row, 11).Value = item["StatusScaleDC"].ToString();
                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;
        }





        public async Task<byte[]> KertasKoliToPdf(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);

            var groupedData = data.AsEnumerable().GroupBy(row => row.Field<string>("NoKoli"));

            foreach (var group in groupedData)
            {
                PdfPage page = null;
                XGraphics gfx = null;
                int x = 50, y = 50, qrCodeSize = 100, headerHeight = 20, rowHeight = 15, spacing = 10;
                int tableWidth = 0;
                int tableStartY = 0;

                void CreateNewPage()
                {
                    page = document.AddPage();
                    page.Orientation = PageOrientation.Landscape;
                    gfx = XGraphics.FromPdfPage(page);
                    tableWidth = (int)(page.Width - 2 * x);
                    tableStartY = y + qrCodeSize + 40 + 25 + spacing;

                    string noKoli = group.Key;
                    string firstToSiteName = group.AsEnumerable()
                                   .Select(row => row.Field<string>("ToSiteName"))
                                   .FirstOrDefault();
                    string Initial = group.AsEnumerable()
                                  .Select(row => row.Field<string>("Initial"))
                                  .FirstOrDefault();


                    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                    {
                        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(noKoli, QRCodeGenerator.ECCLevel.Q))
                        {
                            using (QRCode qrCode = new QRCode(qrCodeData))
                            {
                                using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
                                {
                                    using (MemoryStream ms = new MemoryStream())
                                    {
                                        qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                        ms.Position = 0;
                                        XImage xImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
                                        gfx.DrawImage(xImage, x, y, qrCodeSize, qrCodeSize);
                                    }
                                }
                            }
                        }
                    }

                    gfx.DrawString("Initial: " + Initial, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width, page.Height), XStringFormats.TopLeft);
                    gfx.DrawString("No Koli: " + noKoli, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 25, page.Width, page.Height), XStringFormats.TopLeft);
                    gfx.DrawString("To Site: " + firstToSiteName, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 40, page.Width, page.Height), XStringFormats.TopLeft);
                    gfx.DrawString("Print Date: " + DateTime.Now.ToString("dd-MMM-yyyy"), font, XBrushes.Black, new XRect(x, y + qrCodeSize + 55, page.Width, page.Height), XStringFormats.TopLeft);
                    DrawHeader();
                }

                void DrawHeader()
                {
                    int itemNoWidth = tableWidth / 6;
                    int descriptionWidth = tableWidth / 6 * 3;
                    int lottable2Width = tableWidth / 6;
                    int uomWidth = tableWidth / 6;

                    // Draw headers with text
                    gfx.DrawString("ItemNo", font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, headerHeight), XStringFormats.TopLeft);
                    gfx.DrawString("Description", font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, headerHeight), XStringFormats.TopLeft);
                    gfx.DrawString("Lottable2", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, headerHeight), XStringFormats.TopLeft);
                    gfx.DrawString("UOM", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, headerHeight), XStringFormats.TopLeft);

                    // Draw only horizontal lines for the header
                    gfx.DrawLine(XPens.Black, x, tableStartY, x + tableWidth, tableStartY); // Top line
                    gfx.DrawLine(XPens.Black, x, tableStartY + headerHeight, x + tableWidth, tableStartY + headerHeight); // Bottom line

                    tableStartY += headerHeight; // Adjust startY position for next row
                }



                CreateNewPage();

                foreach (DataRow item in group)
                {
                    if (tableStartY + rowHeight > page.Height - 50) // Check if there is enough space to add another row
                    {
                        CreateNewPage(); // Create new page if not enough space
                    }

                    int itemNoWidth = tableWidth / 6;
                    int descriptionWidth = tableWidth / 6 * 3;
                    int lottable2Width = tableWidth / 6;
                    int uomWidth = tableWidth / 6;

                    // Draw text without borders for each cell
                    gfx.DrawString(item["ItemNo"].ToString(), font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["Description"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["Lottable2"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["UOM"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, rowHeight), XStringFormats.TopLeft);

                    tableStartY += rowHeight; // Adjust startY position for the next row
                }

            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }


        //public async Task<byte[]> KertasKoliToPdf(DataTable data)
        //{
        //    byte[]? result = null;
        //    PdfDocument document = new PdfDocument();
        //    XFont font = new XFont("Arial", 10, XFontStyle.Regular);

        //    var groupedData = data.AsEnumerable().GroupBy(row => row.Field<string>("NoKoli"));

        //    foreach (var group in groupedData)
        //    {
        //        PdfPage page = document.AddPage();
        //        page.Orientation = PageOrientation.Landscape;
        //        XGraphics gfx = XGraphics.FromPdfPage(page);

        //        int x = 50, y = 50, qrCodeSize = 100, headerHeight = 20, rowHeight = 15, spacing = 10;
        //        int tableStartY = y + qrCodeSize + 30 + 15 + spacing;
        //        int tableWidth = (int)(page.Width - 2 * x);

        //        string noKoli = group.Key;
        //        string firstToSiteName = group.AsEnumerable()
        //                           .Select(row => row.Field<string>("ToSiteName"))
        //                           .FirstOrDefault();
        //        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        //        {
        //            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(noKoli, QRCodeGenerator.ECCLevel.Q))
        //            {
        //                using (QRCode qrCode = new QRCode(qrCodeData))
        //                {
        //                    using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
        //                    {
        //                        using (MemoryStream ms = new MemoryStream())
        //                        {
        //                            qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        //                            ms.Position = 0;
        //                            XImage xImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
        //                            gfx.DrawImage(xImage, x, y, qrCodeSize, qrCodeSize);
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        gfx.DrawString("No Koli: " + noKoli, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width, page.Height), XStringFormats.TopLeft);
        //        gfx.DrawString("To Site: " + firstToSiteName, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 25, page.Width, page.Height), XStringFormats.TopLeft);
        //        //gfx.DrawString("Wave Number: " + group.First()["WaveNumber"].ToString(), font, XBrushes.Black, new XRect(x, y + qrCodeSize + 30, page.Width, page.Height), XStringFormats.TopLeft);

        //        int itemNoWidth = tableWidth / 6;
        //        int lottable2Width = tableWidth / 6;
        //        int uomWidth = tableWidth / 6;
        //        int descriptionWidth = tableWidth - itemNoWidth - lottable2Width - uomWidth;

        //        gfx.DrawString("ItemNo", font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, headerHeight), XStringFormats.TopLeft);
        //        gfx.DrawString("Description", font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, headerHeight), XStringFormats.TopLeft);
        //        gfx.DrawString("Lottable2", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, headerHeight), XStringFormats.TopLeft);
        //        gfx.DrawString("UOM", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, headerHeight), XStringFormats.TopLeft);
        //        tableStartY += headerHeight;

        //        foreach (DataRow item in group)
        //        {
        //            gfx.DrawString(item["ItemNo"].ToString(), font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, rowHeight), XStringFormats.TopLeft);
        //            gfx.DrawString(item["Description"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, rowHeight), XStringFormats.TopLeft);
        //            gfx.DrawString(item["Lottable2"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, rowHeight), XStringFormats.TopLeft);
        //            gfx.DrawString(item["UOM"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, rowHeight), XStringFormats.TopLeft);
        //            tableStartY += rowHeight;
        //        }

        //        // Gambar garis hanya di atas dan bawah header, serta di bawah baris terakhir
        //        gfx.DrawLine(XPens.Black, x, y + qrCodeSize + 30 + 15 + spacing, x + tableWidth, y + qrCodeSize + 30 + 15 + spacing);
        //        gfx.DrawLine(XPens.Black, x, y + qrCodeSize + 30 + 15 + spacing + headerHeight, x + tableWidth, y + qrCodeSize + 30 + 15 + spacing + headerHeight);
        //        gfx.DrawLine(XPens.Black, x, tableStartY, x + tableWidth, tableStartY);
        //    }

        //    using (MemoryStream stream = new MemoryStream())
        //    {
        //        document.Save(stream, false);
        //        result = stream.ToArray();
        //    }

        //    return result;
        //}



        public async Task<byte[]> KertasKoliToPdfToko(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);

            var groupedData = data.AsEnumerable().GroupBy(row => row.Field<string>("NoKoli"));

            foreach (var group in groupedData)
            {
                PdfPage page = null;
                XGraphics gfx = null;
                int x = 50, y = 50, qrCodeSize = 100, headerHeight = 20, rowHeight = 15, spacing = 10;
                int tableWidth = 0;
                int tableStartY = 0;

                void CreateNewPage()
                {
                    page = document.AddPage();
                    page.Orientation = PageOrientation.Landscape;
                    gfx = XGraphics.FromPdfPage(page);
                    tableWidth = (int)(page.Width - 2 * x);
                    tableStartY = y + qrCodeSize + 30 + 25 + spacing;

                    string noKoli = group.Key;
                   
                    string Initial = group.AsEnumerable()
                                  .Select(row => row.Field<string>("Initial"))
                                  .FirstOrDefault();


                    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                    {
                        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(noKoli, QRCodeGenerator.ECCLevel.Q))
                        {
                            using (QRCode qrCode = new QRCode(qrCodeData))
                            {
                                using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
                                {
                                    using (MemoryStream ms = new MemoryStream())
                                    {
                                        qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                        ms.Position = 0;
                                        XImage xImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
                                        gfx.DrawImage(xImage, x, y, qrCodeSize, qrCodeSize);
                                    }
                                }
                            }
                        }
                    }

                    gfx.DrawString("Initial: " + Initial, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width, page.Height), XStringFormats.TopLeft);
                    gfx.DrawString("No Koli: " + noKoli, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 25, page.Width, page.Height), XStringFormats.TopLeft);
                    DrawHeader();
                }

                void DrawHeader()
                {
                    int itemNoWidth = tableWidth / 6;
                    int descriptionWidth = tableWidth / 6 * 3;
                    int lottable2Width = tableWidth / 6;
                    int uomWidth = tableWidth / 6;

                    // Draw headers with text
                    gfx.DrawString("ItemNo", font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, headerHeight), XStringFormats.TopLeft);
                    gfx.DrawString("Description", font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, headerHeight), XStringFormats.TopLeft);
                    gfx.DrawString("Lottable2", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, headerHeight), XStringFormats.TopLeft);
                    gfx.DrawString("UOM", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, headerHeight), XStringFormats.TopLeft);

                    // Draw only horizontal lines for the header
                    gfx.DrawLine(XPens.Black, x, tableStartY, x + tableWidth, tableStartY); // Top line
                    gfx.DrawLine(XPens.Black, x, tableStartY + headerHeight, x + tableWidth, tableStartY + headerHeight); // Bottom line

                    tableStartY += headerHeight; // Adjust startY position for next row
                }



                CreateNewPage();

                foreach (DataRow item in group)
                {
                    if (tableStartY + rowHeight > page.Height - 50) // Check if there is enough space to add another row
                    {
                        CreateNewPage(); // Create new page if not enough space
                    }

                    int itemNoWidth = tableWidth / 6;
                    int descriptionWidth = tableWidth / 6 * 3;
                    int lottable2Width = tableWidth / 6;
                    int uomWidth = tableWidth / 6;

                    // Draw text without borders for each cell
                    gfx.DrawString(item["ItemNo"].ToString(), font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["Description"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["Lottable2"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["UOM"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, rowHeight), XStringFormats.TopLeft);

                    tableStartY += rowHeight; // Adjust startY position for the next row
                }

            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }

        public async Task<byte[]> CreateQRInitialWavenumber(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);

            PdfPage page = document.AddPage();
            page.Width = XUnit.FromMillimeter(70);
            page.Height = XUnit.FromMillimeter(90);
            XGraphics gfx = XGraphics.FromPdfPage(page);

            int x = 40;
            int y = 40;
            int qrCodeSize = 120;
            int lineSpacing = 15;

            string initial = data.Rows[0]["Initial"].ToString();
            string ToSiteName = data.Rows[0]["ToSiteName"].ToString();
            var waveNumbers = data.AsEnumerable().Select(row => row["WaveNumber"].ToString()).Distinct();
            string combinedWaveNumbers = string.Join(", ", waveNumbers);

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                //using (QRCodeData qrCodeData = qrGenerator.CreateQrCode($"{initial} - {ToSiteName}, Wave Numbers: {combinedWaveNumbers}", QRCodeGenerator.ECCLevel.Q))
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode($"{initial}", QRCodeGenerator.ECCLevel.Q))
                {
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        using (Bitmap qrCodeImage = qrCode.GetGraphic(30))
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                qrCodeImage.Save(ms, ImageFormat.Png);
                                ms.Position = 0;
                                XImage xImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
                                gfx.DrawImage(xImage, x, y, qrCodeSize, qrCodeSize);
                            }
                        }
                    }
                }
            }

            gfx.DrawString($"Initial: {initial}", font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width.Point, 0), XStringFormats.TopLeft);
            y += qrCodeSize + 25;

            gfx.DrawString($"To: {ToSiteName}", font, XBrushes.Black, new XRect(x, y, page.Width.Point, 0), XStringFormats.TopLeft);
            y += lineSpacing;

            gfx.DrawString("Wave Numbers:", font, XBrushes.Black, new XRect(x, y, page.Width.Point, 0), XStringFormats.TopLeft);
            y += lineSpacing;

            XStringFormat centerFormat = new XStringFormat
            {
                Alignment = XStringAlignment.Center
            };
            DrawStringInLines(combinedWaveNumbers, gfx, font, XBrushes.Black, new XRect(0, y, page.Width, 0), lineSpacing, centerFormat);

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }



        //public async Task<byte[]> CreateQRInitialWavenumber(DataTable data)
        //{
        //    byte[]? result = null;
        //    PdfDocument document = new PdfDocument();
        //    XFont font = new XFont("Arial", 10, XFontStyle.Regular);

        //    PdfPage page = document.AddPage();
        //    page.Width = XUnit.FromMillimeter(50);
        //    page.Height = XUnit.FromMillimeter(70);
        //    XGraphics gfx = XGraphics.FromPdfPage(page);

        //    int x = 20;
        //    int y = 20;
        //    int qrCodeSize = 100;
        //    int lineSpacing = 15;

        //    string initial = data.Rows[0]["Initial"].ToString();
        //    var waveNumbers = data.AsEnumerable().Select(row => row["WaveNumber"].ToString()).Distinct();
        //    string combinedWaveNumbers = string.Join(", ", waveNumbers);

        //    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        //    {
        //        //using (QRCodeData qrCodeData = qrGenerator.CreateQrCode($"Initial: {initial}, WaveNumbers: {combinedWaveNumbers}", QRCodeGenerator.ECCLevel.Q))
        //        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode($"{initial}", QRCodeGenerator.ECCLevel.Q))
        //        {
        //            using (QRCode qrCode = new QRCode(qrCodeData))
        //            {
        //                using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
        //                {
        //                    using (MemoryStream ms = new MemoryStream())
        //                    {
        //                        qrCodeImage.Save(ms, ImageFormat.Png);
        //                        ms.Position = 0;
        //                        XImage xImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
        //                        gfx.DrawImage(xImage, x, y, qrCodeSize, qrCodeSize);
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    gfx.DrawString("Initial: " + initial, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width.Point, 0), XStringFormats.TopLeft);
        //    y += qrCodeSize + 25;

        //    XStringFormat centerFormat = new XStringFormat
        //    {
        //        Alignment = XStringAlignment.Center
        //    };
        //    gfx.DrawString("Wave Numbers:", font, XBrushes.Black, new XRect(0, y, page.Width, 0), centerFormat);

        //    y += lineSpacing;
        //    DrawStringInLines(combinedWaveNumbers, gfx, font, XBrushes.Black, new XRect(0, y, page.Width, 0), lineSpacing, centerFormat);

        //    using (MemoryStream stream = new MemoryStream())
        //    {
        //        document.Save(stream, false);
        //        result = stream.ToArray();
        //    }

        //    return result;
        //}

        private void DrawStringInLines(string text, XGraphics graphics, XFont font, XBrush brush, XRect rect, int lineSpacing, XStringFormat format)
        {
            var words = text.Split(new[] { ", " }, StringSplitOptions.None);
            var line = string.Empty;
            int y = (int)rect.Y;
            foreach (var word in words)
            {
                if (graphics.MeasureString(line + word, font).Width > rect.Width)
                {
                    graphics.DrawString(line.TrimEnd(','), font, brush, new XRect(rect.X, y, rect.Width, 0), format);
                    line = word + ", ";
                    y += lineSpacing;
                }
                else
                {
                    line += word + ", ";
                }
            }

            if (!string.IsNullOrEmpty(line))
            {
                graphics.DrawString(line.TrimEnd(','), font, brush, new XRect(rect.X, y, rect.Width, 0), format);
            }
        }





        public bool CalculateBalance(DataTable data)
        {
            int totalOriginalQty = 0;
            int totalAdjustedQty = 0;

            foreach (DataRow row in data.Rows)
            {
                int originalQty = row["OriginalTotalQtyPicklist"] != DBNull.Value ? Convert.ToInt32(row["OriginalTotalQtyPicklist"]) : 0;
                int adjustedQty = row["AdjustedQtyPicklist"] != DBNull.Value ? Convert.ToInt32(row["AdjustedQtyPicklist"]) : 0;

                totalOriginalQty += originalQty;
                totalAdjustedQty += adjustedQty;
            }

            // Membandingkan total kedua nilai
            return totalOriginalQty == totalAdjustedQty;
        }


        public bool CalculateBalanceToko(DataTable data)
        {
            int totalOriginalQty = 0;
            int totalAdjustedQty = 0;

            foreach (DataRow row in data.Rows)
            {
                int originalQty = row["OriginalTotalQtyPicklist"] != DBNull.Value ? Convert.ToInt32(row["OriginalTotalQtyPicklist"]) : 0;
                int adjustedQty = row["AdjustedQtyPicklist"] != DBNull.Value ? Convert.ToInt32(row["AdjustedQtyPicklist"]) : 0;

                totalOriginalQty += originalQty;
                totalAdjustedQty += adjustedQty;
            }

            // Membandingkan total kedua nilai
            return totalOriginalQty == totalAdjustedQty;
        }

        public async Task<byte[]> ReportSuratJalanKoli(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);

            PdfPage page = new PdfPage();
            XGraphics gfx = null;
            int x = 50, y = 50;
            int numberColumnWidth = 50;
            int noKoliColumnWidth = 150;
            int kosongColumnWidth = 50;
            int spacing = 20;
            int startY = 0;
            int pageHeight = 0;
            int currentY = 0;
            int maxLineWidth = 500; // Adjust this to match the width available for text

            void CreateNewPage()
            {
                page = document.AddPage();
                page.Orientation = PageOrientation.Landscape;
                gfx = XGraphics.FromPdfPage(page);
                pageHeight = (int)page.Height;
                y = 50;
                startY = y + 90;
                currentY = startY;

                DataRow firstRow = data.Rows[0];
                gfx.DrawString($"SURAT JALAN KOLI : {firstRow["Initial"]}", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);
                y += spacing;
                gfx.DrawString($"To Site Name : {firstRow["ToSiteName"]}", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);
                y += spacing;
                gfx.DrawString($"Total Qty : {firstRow["TotalQty"]}", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);
                y += spacing;
                gfx.DrawString($"Total TR : {firstRow["TotalTR"]}", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);
                startY = y + 30;
                currentY = startY;

                // Add signature section
                int signatureY = currentY + 50;
                int signatureWidth = (int)(page.Width - 2 * x) / 4;
                int signatureSpace = 20; // Or use 50 for larger space
                int signatureXAdjustment = 150; // Additional space to the right
                int signatureX = x + numberColumnWidth + noKoliColumnWidth + kosongColumnWidth + signatureXAdjustment;
                int signatureHeight = 60;
                string[] labels = { "Di Buat Oleh", "Diperiksa Oleh", "Disaksikan Oleh", "Penerima" };

                for (int i = 0; i < labels.Length; i++)
                {
                    gfx.DrawRectangle(XPens.Black, signatureX, signatureY + i * (signatureHeight + signatureSpace), signatureWidth, signatureHeight);
                    gfx.DrawString(labels[i], font, XBrushes.Black, new XRect(signatureX + 2, signatureY + i * (signatureHeight + signatureSpace) - 15, signatureWidth, 15), XStringFormats.TopLeft);
                }
            }

            void DrawWrappedText(string text, int maxWidth, ref int yPos)
            {
                int lineHeight = 20;
                string[] words = text.Split(' ');
                StringBuilder line = new StringBuilder();
                foreach (string word in words)
                {
                    string testLine = line.Length == 0 ? word : line + " " + word;
                    XSize size = gfx.MeasureString(testLine, font);
                    if (size.Width > maxWidth)
                    {
                        gfx.DrawString(line.ToString(), font, XBrushes.Black, new XRect(x, yPos, page.Width, lineHeight), XStringFormats.TopLeft);
                        line.Clear();
                        line.Append(word);
                        yPos += lineHeight;

                        if (yPos + lineHeight > pageHeight - 60)
                        {
                            CreateNewPage();
                            yPos = startY;
                        }
                    }
                    else
                    {
                        line.Append(line.Length == 0 ? word : " " + word);
                    }
                }
                if (line.Length > 0)
                {
                    gfx.DrawString(line.ToString(), font, XBrushes.Black, new XRect(x, yPos, page.Width, lineHeight), XStringFormats.TopLeft);
                    yPos += lineHeight;
                }
            }

            CreateNewPage();  

            HashSet<string> displayedWaveNumbers = new HashSet<string>();
            int rowNum = 1;

            foreach (DataRow dr in data.Rows)
            {
                if (currentY + 20 > pageHeight - 60) // Check if new page is needed, reserve space for footer
                {
                    CreateNewPage();
                }

                string waveNumber = dr["WaveNumber"].ToString();
                if (!displayedWaveNumbers.Contains(waveNumber))
                {
                    DrawWrappedText($"Wave Number: {waveNumber}", maxLineWidth, ref currentY);
                    displayedWaveNumbers.Add(waveNumber);
                }

                string[] noKolis = dr["NoKoli"].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var noKoli in noKolis)
                {
                    if (currentY + 20 > pageHeight - 60) // Check again for each sub-item
                    {
                        CreateNewPage();
                    }

                    gfx.DrawRectangle(XPens.Black, x, currentY, numberColumnWidth, 20);
                    gfx.DrawString(rowNum.ToString(), font, XBrushes.Black, new XRect(x + 2, currentY + 2, numberColumnWidth, 20), XStringFormats.TopLeft);
                    gfx.DrawRectangle(XPens.Black, x + numberColumnWidth, currentY, noKoliColumnWidth, 20);
                    gfx.DrawString(noKoli.Trim(), font, XBrushes.Black, new XRect(x + numberColumnWidth + 2, currentY + 2, noKoliColumnWidth, 20), XStringFormats.TopLeft);
                    gfx.DrawRectangle(XPens.Black, x + numberColumnWidth + noKoliColumnWidth, currentY, kosongColumnWidth, 20);

                    currentY += 20;
                    rowNum++;
                }
            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }




        //public async Task<byte[]> ReportSuratJalanKoli(DataTable data)
        //{
        //    byte[]? result = null;
        //    PdfDocument document = new PdfDocument();
        //    XFont font = new XFont("Arial", 10, XFontStyle.Regular);
        //    DataRow firstRow = data.Rows[0];
        //    PdfPage page = document.AddPage();
        //    page.Orientation = PageOrientation.Landscape;
        //    XGraphics gfx = XGraphics.FromPdfPage(page);

        //    int x = 50, y = 50;
        //    int numberColumnWidth = 50;
        //    int noKoliColumnWidth = 150; // Width for NoKoli column
        //    int kosongColumnWidth = 50; // Adjusted width for the kosong column

        //    // Menampilkan "SURAT JALAN KOLI" dan nilai "Initial"
        //    gfx.DrawString($"SURAT JALAN KOLI : {firstRow["Initial"]}", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);

        //    // Tambahkan jarak 20 atau 50 sebelum menampilkan "To Site Name"
        //    int spacing = 20; // Ganti dengan 50 jika diperlukan
        //    y += spacing; // Menyesuaikan posisi y dengan jarak yang ditambahkan

        //    gfx.DrawString($"To Site Name : {firstRow["ToSiteName"]}", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);

        //    int startY = y + 90; // Sesuaikan posisi awal untuk menampilkan data, berdasarkan penambahan jarak

        //    HashSet<string> displayedWaveNumbers = new HashSet<string>();

        //    int rowNum = 1;
        //    foreach (DataRow dr in data.Rows)
        //    {
        //        string waveNumber = dr["WaveNumber"].ToString();
        //        if (!displayedWaveNumbers.Contains(waveNumber))
        //        {
        //            gfx.DrawString($"Wave Number: {waveNumber}", font, XBrushes.Black, new XRect(x, startY, page.Width, 20), XStringFormats.TopLeft);
        //            displayedWaveNumbers.Add(waveNumber);
        //            startY += 20; // Pindah ke bawah setelah menampilkan
        //        }

        //        // Karena NoKoli mungkin berisi string gabungan, kita perlu memisahkannya
        //        string[] noKolis = dr["NoKoli"].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //        foreach (var noKoli in noKolis)
        //        {
        //            gfx.DrawRectangle(XPens.Black, x, startY, numberColumnWidth, 20); // No column
        //            gfx.DrawString(rowNum.ToString(), font, XBrushes.Black, new XRect(x + 2, startY + 2, numberColumnWidth, 20), XStringFormats.TopLeft);

        //            gfx.DrawRectangle(XPens.Black, x + numberColumnWidth, startY, noKoliColumnWidth, 20); // NoKoli column
        //            gfx.DrawString(noKoli.Trim(), font, XBrushes.Black, new XRect(x + numberColumnWidth + 2, startY + 2, noKoliColumnWidth, 20), XStringFormats.TopLeft);

        //            gfx.DrawRectangle(XPens.Black, x + numberColumnWidth + noKoliColumnWidth, startY, kosongColumnWidth, 20); // Kosong column

        //            startY += 20; // Pindah ke baris berikutnya untuk NoKoli berikutnya
        //            rowNum++;
        //        }
        //    }

        //    // Bagian untuk tanda tangan
        //    int signatureWidth = (int)(page.Width - 2 * x) / 4;
        //    int signatureSpace = 20; // Atau gunakan 50 untuk spasi yang lebih besar
        //    int signatureXAdjustment = 150; // Additional space to the right

        //    int signatureX = x + numberColumnWidth + noKoliColumnWidth + kosongColumnWidth + signatureXAdjustment; // Adjusted position
        //    int signatureHeight = 60;
        //    string[] labels = { "Di Buat Oleh", "Diperiksa Oleh", "Disaksikan Oleh", "Penerima" };
        //    for (int i = 0; i < labels.Length; i++)
        //    {
        //        gfx.DrawRectangle(XPens.Black, signatureX, y + i * (signatureHeight + signatureSpace), signatureWidth, signatureHeight);
        //        gfx.DrawString(labels[i], font, XBrushes.Black, new XRect(signatureX + 2, y + i * (signatureHeight + signatureSpace) - 15, signatureWidth, 15), XStringFormats.TopLeft);
        //    }

        //    using (MemoryStream stream = new MemoryStream())
        //    {
        //        document.Save(stream, false);
        //        result = stream.ToArray();
        //    }

        //    return result;
        //}



        public string GenerateNoKoli(int idSite)
        {
			var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");

			// Menggabungkan idSiteString dengan timestamp
			return $"{"KL"}{idSite}{timestamp}";
		}

        public async Task<byte[]> DownloadHistoryInitial(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("History Progress");



                    worksheet.Cell(row, 1).Value = "Status Name";
                    worksheet.Cell(row, 2).Value = "Initial";
                    worksheet.Cell(row, 3).Value = "AuditUsername";
                    worksheet.Cell(row, 4).Value = "AuditDateTime";


                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["StatusName"].ToString();
                        worksheet.Cell(row, 2).Value = item["Initial"].ToString();
                        worksheet.Cell(row, 3).Value = item["AuditUsername"].ToString();
                        worksheet.Cell(row, 4).Value = item["AuditDateTime"].ToString();

                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;
        }


        public async Task<byte[]> GetDetailSuggestBarangRusakDownloadPDF(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);
            XFont boldFont = new XFont("Arial", 10, XFontStyle.Bold);
            DataRow firstRowBarsak = data.Rows[0];

            int x = 50, y = 50, headerHeight = 25, rowHeight = 15, spacing = 30;
            int tableStartY = y + 30 + 15 + spacing + 80;

            // Initialize a new page
            PdfPage page = document.AddPage();
            page.Orientation = PageOrientation.Landscape;
            XGraphics gfx = XGraphics.FromPdfPage(page);
            int pageHeight = (int)page.Height;
            int tableWidth = (int)(page.Width - 2 * x);

            gfx.DrawString("BERITA ACARA ", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopCenter);
            y += 20;
            gfx.DrawString("INVESTIGASI PENERIMAAN BARANG BERMASALAH", font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopCenter);
            y += 20;
            gfx.DrawString($"NOMOR BERITA ACARA : {firstRowBarsak["NomorBA"]}", boldFont, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopCenter);
            y += 20;
            gfx.DrawString($"INITIAL : {firstRowBarsak["Initial"]}", boldFont, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopCenter);
            y += 20;
           

            int maxShipmentIdWidth = 170;
            int maxItemNoWidth = 70;
            int maxDescriptionWidth = 280;
            int maxQTYWidth = 30;
            int maxKeteranganBarangWidth = 100;
            int maxDecisionWidth = 60;

            string DottedLine(int startX, int endX, string prefixText)
            {
                int textWidth = (int)gfx.MeasureString(prefixText, font).Width;
                int adjustedWidth = 2 * maxDecisionWidth;
                int availableWidth = endX - startX - textWidth - adjustedWidth;
                int dotWidth = (int)gfx.MeasureString(".", font).Width;
                int numberOfDots = Math.Max(0, availableWidth / dotWidth);
                return new string('.', numberOfDots);
            }

            int z = 50;  // Margin kiri
            int rightMargin = (int)page.Width - z - maxDecisionWidth;  // Kurangi margin kanan juga

            // Implementasi garis putus-putus dengan fungsi yang diperbarui






            string dottedLineSupplier = DottedLine(z, rightMargin, "Supplier / Vendor: ");
            gfx.DrawString($"Supplier / Vendor: {dottedLineSupplier}", font, XBrushes.Black, new XRect(z, y, page.Width, headerHeight), XStringFormats.TopLeft);
            y += 20;

            string dottedLineTransporter = DottedLine(z, rightMargin, "Nama Transporter: ");
            gfx.DrawString($"Nama Transporter: {dottedLineTransporter}", font, XBrushes.Black, new XRect(z, y, page.Width, headerHeight), XStringFormats.TopLeft);
            y += 20;

            string dottedLineVehicleNumber = DottedLine(z, rightMargin, "Nomor Kendaraan: ");
            gfx.DrawString($"Nomor Kendaraan: {dottedLineVehicleNumber}", font, XBrushes.Black, new XRect(z, y, page.Width, headerHeight), XStringFormats.TopLeft);
            y += 20;

            gfx.DrawString($"Tanggal DiBuat:    {Convert.ToDateTime(firstRowBarsak["AuditDateTime"]).ToString("dd MMMM yyyy HH:mm:ss")}", boldFont, XBrushes.Black, new XRect(z, y, page.Width, headerHeight), XStringFormats.TopLeft);
            y += 40; // Ubah dari 20 menjadi 40 agar ada jarak lebih antara tanggal dan tabel

            // Pastikan posisi awal tabel tidak terlalu mepet
            tableStartY = y + 20;  // Tambahkan lagi jarak untuk awal tabel

            int textMargin = 3;

            int totalWidth = maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth + maxDecisionWidth;
            if (totalWidth > tableWidth)
            {
                double scaleFactor = (double)tableWidth / totalWidth;
                maxShipmentIdWidth = (int)(maxShipmentIdWidth * scaleFactor);
                maxItemNoWidth = (int)(maxItemNoWidth * scaleFactor);
                maxDescriptionWidth = (int)(maxDescriptionWidth * scaleFactor);
                maxQTYWidth = (int)(maxQTYWidth * scaleFactor);
                maxKeteranganBarangWidth = (int)(maxKeteranganBarangWidth * scaleFactor);
                maxDecisionWidth = (int)(maxDecisionWidth * scaleFactor);
            }

            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x, tableStartY, maxShipmentIdWidth, headerHeight); // Rectangle dulu
            gfx.DrawString("Shipment Id", boldFont, XBrushes.Black, new XRect(x + textMargin, tableStartY, maxShipmentIdWidth, headerHeight), XStringFormats.TopLeft); // Lalu teks

            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth, tableStartY, maxItemNoWidth, headerHeight);
            gfx.DrawString("Item No", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + textMargin, tableStartY, maxItemNoWidth, headerHeight), XStringFormats.TopLeft);

            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth, tableStartY, maxDescriptionWidth, headerHeight);
            gfx.DrawString("Description", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + textMargin, tableStartY, maxDescriptionWidth, headerHeight), XStringFormats.TopLeft);

            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth, tableStartY, maxQTYWidth, headerHeight);
            gfx.DrawString("Qty", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + textMargin, tableStartY, maxQTYWidth, headerHeight), XStringFormats.TopLeft);

            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth, tableStartY, maxKeteranganBarangWidth, headerHeight);
            gfx.DrawString("Keterangan Barang", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + textMargin, tableStartY, maxKeteranganBarangWidth, headerHeight), XStringFormats.TopLeft);


           

            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth, tableStartY, maxDecisionWidth, headerHeight);
            gfx.DrawString("Keputusan", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth + textMargin, tableStartY, maxDecisionWidth, headerHeight), XStringFormats.TopLeft);
           
            tableStartY += headerHeight;

            foreach (DataRow item in data.Rows)
            {
                int totalQty = Convert.ToInt32(item["TotalQty"]);
                if (totalQty != 0)
                {
                    // Handle text wrapping for each column
                    string shipmentIdText = item["ShipmentId"].ToString();
                    var shipmentIdLines = WrapText(gfx, shipmentIdText, font, maxShipmentIdWidth);
                    int shipmentIdHeight = shipmentIdLines.Count * rowHeight;

                    string itemNoText = item["ItemNo"].ToString();
                    var itemNoLines = WrapText(gfx, itemNoText, font, maxItemNoWidth);
                    int itemNoHeight = itemNoLines.Count * rowHeight;

                    string descriptionText = item["Description"].ToString();
                    var descriptionLines = WrapText(gfx, descriptionText, font, maxDescriptionWidth);
                    int descriptionHeight = descriptionLines.Count * rowHeight;

                    string totalQtyText = item["TotalQty"].ToString();
                    var totalQtyLines = WrapText(gfx, totalQtyText, font, maxQTYWidth);
                    int totalQtyHeight = totalQtyLines.Count * rowHeight;

                    string keteranganText = item["KeteranganBarang"].ToString();

                    // Check and replace value of "KeteranganBarang"
                    if (keteranganText == "BARANG NORMAL")
                    {
                        if (totalQty < 0)
                        {
                            keteranganText = "BARANG KURANG";
                        }
                        else if (totalQty > 0)
                        {
                            keteranganText = "BARANG LEBIH";
                        }
                    }

                    var keteranganLines = WrapText(gfx, keteranganText, font, maxKeteranganBarangWidth);
                    int keteranganHeight = keteranganLines.Count * rowHeight;

                    string decisionText = item["Decision"].ToString();
                    var decisionLines = WrapText(gfx, decisionText, font, maxDecisionWidth);
                    int decisionHeight = decisionLines.Count * rowHeight;

                    // Determine the maximum height of the row
                    int maxHeight = Math.Max(Math.Max(Math.Max(shipmentIdHeight, itemNoHeight), Math.Max(descriptionHeight, totalQtyHeight)), Math.Max(keteranganHeight, decisionHeight));

                    // Check if adding the current row will exceed the page height
                    if (tableStartY + maxHeight > pageHeight - 50) // Leave some space at the bottom
                    {
                        // Add a new page
                        page = document.AddPage();
                        page.Orientation = PageOrientation.Landscape;
                        gfx = XGraphics.FromPdfPage(page);
                        tableStartY = 50; // Reset tableStartY to a smaller value for the new page

                        // Re-draw the table header on the new page
                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x, tableStartY, maxShipmentIdWidth, headerHeight);
                        gfx.DrawString("Shipment Id", boldFont, XBrushes.Black, new XRect(x + textMargin, tableStartY, maxShipmentIdWidth, headerHeight), XStringFormats.TopLeft);

                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth, tableStartY, maxItemNoWidth, headerHeight);
                        gfx.DrawString("Item No", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + textMargin, tableStartY, maxItemNoWidth, headerHeight), XStringFormats.TopLeft);

                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth, tableStartY, maxDescriptionWidth, headerHeight);
                        gfx.DrawString("Description", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + textMargin, tableStartY, maxDescriptionWidth, headerHeight), XStringFormats.TopLeft);

                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth, tableStartY, maxQTYWidth, headerHeight);
                        gfx.DrawString("Qty", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + textMargin, tableStartY, maxQTYWidth, headerHeight), XStringFormats.TopLeft);

                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth, tableStartY, maxKeteranganBarangWidth, headerHeight);
                        gfx.DrawString("Keterangan Barang", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + textMargin, tableStartY, maxKeteranganBarangWidth, headerHeight), XStringFormats.TopLeft);

                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth, tableStartY, maxDecisionWidth, headerHeight);
                        gfx.DrawString("Keputusan", boldFont, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth + textMargin, tableStartY, maxDecisionWidth, headerHeight), XStringFormats.TopLeft);
                        
                        tableStartY += headerHeight;
                    }

                    // Draw each column with the same height
                    int currentY = tableStartY;

                    foreach (var line in shipmentIdLines)
                    {
                        gfx.DrawString(line, font, XBrushes.Black, new XRect(x + textMargin, currentY, maxShipmentIdWidth, rowHeight), XStringFormats.TopLeft);
                        currentY += rowHeight;
                    }

                    currentY = tableStartY;
                    foreach (var line in itemNoLines)
                    {
                        gfx.DrawString(line, font, XBrushes.Black, new XRect(x + maxShipmentIdWidth + textMargin, currentY, maxItemNoWidth, rowHeight), XStringFormats.TopLeft);
                    }

                    currentY = tableStartY;
                    foreach (var line in descriptionLines)
                    {
                        gfx.DrawString(line, font, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + textMargin, currentY, maxDescriptionWidth, rowHeight), XStringFormats.TopLeft);
                        currentY += rowHeight;
                    }

                    currentY = tableStartY;
                    foreach (var line in totalQtyLines)
                    {
                        gfx.DrawString(line, font, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + textMargin, currentY, maxQTYWidth, rowHeight), XStringFormats.TopLeft);
                    }

                    currentY = tableStartY;
                    foreach (var line in keteranganLines)
                    {
                        gfx.DrawString(line, font, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + textMargin, currentY, maxKeteranganBarangWidth, rowHeight), XStringFormats.TopLeft);
                        currentY += rowHeight;
                    }

                    currentY = tableStartY;
                    foreach (var line in decisionLines)
                    {
                        gfx.DrawString(line, font, XBrushes.Black, new XRect(x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth + textMargin, currentY, maxDecisionWidth, rowHeight), XStringFormats.TopLeft);
                        currentY += rowHeight;
                    }

                    // Draw a single border for each cell that encompasses all lines of text
                    gfx.DrawRectangle(XPens.Black, x, tableStartY, maxShipmentIdWidth, maxHeight);
                    gfx.DrawRectangle(XPens.Black, x + maxShipmentIdWidth, tableStartY, maxItemNoWidth, maxHeight);
                    gfx.DrawRectangle(XPens.Black, x + maxShipmentIdWidth + maxItemNoWidth, tableStartY, maxDescriptionWidth, maxHeight);
                    gfx.DrawRectangle(XPens.Black, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth, tableStartY, maxQTYWidth, maxHeight);
                    gfx.DrawRectangle(XPens.Black, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth, tableStartY, maxKeteranganBarangWidth, maxHeight);
                    gfx.DrawRectangle(XPens.Black, x + maxShipmentIdWidth + maxItemNoWidth + maxDescriptionWidth + maxQTYWidth + maxKeteranganBarangWidth, tableStartY, maxDecisionWidth, maxHeight);

                    tableStartY += maxHeight; // Adjust row height based on the wrapped text height
                }
            }

            tableStartY += spacing;

            int signatureCount = 4;
            int signatureWidth = (int)(page.Width - 2 * x) / signatureCount;
            int signatureSpace = 10;

            string[] labels = { "Di Buat Oleh", "Diperiksa Oleh", "Diketahui Oleh", "Transporter" };
            for (int i = 0; i < signatureCount; i++)
            {
                int signatureStartX = x + i * (signatureWidth + signatureSpace);
                gfx.DrawRectangle(XPens.Black, signatureStartX, tableStartY, signatureWidth, 60);
                gfx.DrawString(labels[i], font, XBrushes.Black, new XRect(signatureStartX + 2, tableStartY + 15, signatureWidth, 15), XStringFormats.TopLeft);
            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }

       

        private List<string> WrapText(XGraphics gfx, string text, XFont font, int maxWidth)
        {
            List<string> lines = new List<string>();
            string[] words = text.Split(' ');
            string currentLine = "";

            foreach (var word in words)
            {
                string testLine = (currentLine.Length == 0) ? word : currentLine + " " + word;
                double testWidth = gfx.MeasureString(testLine, font).Width;

                if (testWidth < maxWidth)
                {
                    currentLine = testLine;
                }
                else
                {
                    lines.Add(currentLine);
                    currentLine = word;
                }
            }

            if (currentLine.Length > 0)
            {
                lines.Add(currentLine);
            }

            return lines;
        }

        public string GenerateNoBA(int idSite, string runningNumber)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddhhmmss");
            return $"{idSite}{timestamp}";
        }


        public async Task<byte[]> ExportBeritaAcara(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Report Berita Acara");



                    worksheet.Cell(row, 1).Value = "Initial";
                    worksheet.Cell(row, 2).Value = "Wave Number";
                    worksheet.Cell(row, 3).Value = "Store";
                    worksheet.Cell(row, 4).Value = "Nomor Berita Acara";
                    worksheet.Cell(row, 5).Value = "Nomor Berita Acara Sistem";
                    worksheet.Cell(row, 6).Value = "Shipment ID";
                    worksheet.Cell(row, 7).Value = "Transfer Request Terbentuk";
                    worksheet.Cell(row, 8).Value = "Item No";
                    worksheet.Cell(row, 9).Value = "Description";
                    //worksheet.Cell(row, 7).Value = "Adjusted QtyPicklist";
                    worksheet.Cell(row, 10).Value = "Seri";
                    worksheet.Cell(row, 11).Value = "Total Qty";
                    worksheet.Cell(row, 12).Value = "UOM";
                    worksheet.Cell(row, 13).Value = "Keterangan Barang";
                    worksheet.Cell(row, 14).Value = "Status Barang";
                    worksheet.Cell(row, 15).Value = "Tanggal";
                    worksheet.Cell(row, 16).Value = "Status";

                    worksheet.Cell(row, 17).Value = "Comment";




                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["Initial"].ToString();
                        worksheet.Cell(row, 2).Value = item["WaveNumber"].ToString();
                        worksheet.Cell(row, 3).Value = item["ToSiteId"].ToString();
                        worksheet.Cell(row, 4).Value = item["NomorBA"].ToString();
                        worksheet.Cell(row, 5).Value = item["NoBA"].ToString();
                        worksheet.Cell(row, 6).Value = item["ShipmentId"].ToString();
                        worksheet.Cell(row, 7).Value = item["OriginalTRNo"].ToString();
                        worksheet.Cell(row, 8).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 9).Value = item["Description"].ToString();
                        worksheet.Cell(row, 10).Value = item["Lottable2"].ToString();
                        worksheet.Cell(row, 11).Value = Convert.ToInt32(item["TotalQty"]);
                        worksheet.Cell(row, 12).Value = item["UOM"].ToString();
                        worksheet.Cell(row, 13).Value = item["KeteranganBarang"].ToString();
                        worksheet.Cell(row, 14).Value = item["StatusBarang"].ToString();
                        worksheet.Cell(row, 15).Value = item["AuditDateTime"].ToString();
                        worksheet.Cell(row, 16).Value = item["StatusName"].ToString();
                        worksheet.Cell(row, 17).Value = item["Keterangan_Comment"].ToString();

                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;
        }


        public async Task<byte[]> GetDatCheckerDC(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Piditi Checker DC");



                    worksheet.Cell(row, 1).Value = "Initial";
                    worksheet.Cell(row, 2).Value = "Departure Site";
                    worksheet.Cell(row, 3).Value = "Item No";
                    worksheet.Cell(row, 4).Value = "Description";
                    worksheet.Cell(row, 5).Value = "Seri";
                    worksheet.Cell(row, 6).Value = "TotalQty";
              
                    worksheet.Cell(row, 7).Value = "Tanggal";
                    worksheet.Cell(row, 8).Value = "Checker";
                    worksheet.Cell(row, 9).Value = "Status";




                   
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["Initial"].ToString();
                        worksheet.Cell(row, 2).Value = item["DepartureSite"].ToString();
                        worksheet.Cell(row, 3).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 4).Value = item["Description"].ToString();
                        worksheet.Cell(row, 5).Value = item["Lottable2"].ToString();
                        worksheet.Cell(row, 6).Value = item["TotalQty"].ToString();
                        worksheet.Cell(row, 7).Value = item["AuditDateTime"].ToString();
                        worksheet.Cell(row, 8).Value = item["AuditUsername"].ToString();
                        worksheet.Cell(row, 9).Value = item["StatusName"].ToString();
                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;
        }



        public async Task<byte[]> GetDataScaleDC(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Piditi Checker DC");




                    worksheet.Cell(row, 1).Value = "Initial";
                    worksheet.Cell(row, 2).Value = "Wave Number";
                    worksheet.Cell(row, 3).Value = "Line Number";
                    worksheet.Cell(row, 4).Value = "To Site Name";
                    worksheet.Cell(row, 5).Value = "Item No";
                    worksheet.Cell(row, 6).Value = "Internal Shipment Line Number";
                    worksheet.Cell(row, 7).Value = "Internal Shipment Number";
                    worksheet.Cell(row, 8).Value = "Shipment Id";
                    worksheet.Cell(row, 9).Value = "No Container";
                    worksheet.Cell(row, 10).Value = "Total Qty Picklist";
                    
                    worksheet.Cell(row, 11).Value = "Diferent";
                    worksheet.Cell(row, 12).Value = "Lottable2";
                    worksheet.Cell(row, 13).Value = "Description";
                    worksheet.Cell(row, 14).Value = "UOM";
              
                    worksheet.Cell(row, 15).Value = "StatusName";
                    worksheet.Cell(row, 16).Value = "Remark";
                   
                    worksheet.Cell(row, 17).Value = "AuditDateTime";
                  





                    foreach (DataRow item in data.Rows)
                    {
                        row++;

                        worksheet.Cell(row, 1).Value = item["Initial"].ToString();
                        worksheet.Cell(row, 2).Value = item["WaveNumber"].ToString();
                        worksheet.Cell(row, 3).Value = item["LineNumber"].ToString();
                        worksheet.Cell(row, 4).Value = item["ToSiteName"].ToString();
                        worksheet.Cell(row, 5).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 6).Value = item["InternalShipmentLineNumber"].ToString();
                        worksheet.Cell(row, 7).Value = item["InternalShipmentNumber"].ToString();
                        worksheet.Cell(row, 8).Value = item["ShipmentId"].ToString();
                        worksheet.Cell(row, 9).Value = item["NoKoli"].ToString();
                        worksheet.Cell(row, 10).Value = item["OriginalTotalQtyPicklist"].ToString();
                   
                        worksheet.Cell(row, 11).Value = item["Diferent"].ToString();
                        worksheet.Cell(row, 12).Value = item["Lottable2"].ToString();
                        worksheet.Cell(row, 13).Value = item["Description"].ToString();
                        worksheet.Cell(row, 14).Value = item["UOM"].ToString();
                        
                        worksheet.Cell(row, 15).Value = item["StatusName"].ToString();
                        worksheet.Cell(row, 16).Value = item["Remark"].ToString();
                        worksheet.Cell(row, 17).Value = item["AuditDateTime"].ToString();
                       
                        
                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;
        }

        public static void StampBANewByFirst2Digits(List<ADetailNoBA> rows)
        {
            if (rows == null || rows.Count == 0) return;

            var lastBA = rows.First().BATerakhir?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(lastBA)) return;

            // Coba match suffix 3 digit di ujung, sisanya dianggap prefix
            var regex = new Regex(@"^(.*?)(\d{3})$");
            var prefix = lastBA;
            int lastSeq = 0;

            var m = regex.Match(lastBA);
            if (m.Success)
            {
                prefix = m.Groups[1].Value;           // bagian sebelum 3 digit terakhir
                lastSeq = int.Parse(m.Groups[2].Value); // 3 digit terakhir
            }
            // kalau tidak match, prefix = seluruh lastBA, lastSeq tetap 0

            var prefixMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in rows)
            {
                var itemNo = r.ItemNo?.Trim() ?? string.Empty;
                var key = itemNo.Length >= 2 ? itemNo.Substring(0, 2) : itemNo;

                if (!prefixMap.ContainsKey(key))
                {
                    lastSeq++;
                    prefixMap[key] = $"{prefix}{lastSeq:D3}";
                }

                r.BANew = prefixMap[key];
            }
        }

        public static void StampBANewByFirst2DigitsNew(List<DetailDataInsertReturn> rows)
        {
            if (rows == null || rows.Count == 0) return;

            // Sumber penomoran
            string autoTR = rows.FirstOrDefault(r => !string.IsNullOrWhiteSpace(r.AutoTRBARunningNumber))
                                ?.AutoTRBARunningNumber?.Trim();
            string message = rows.FirstOrDefault(r => !string.IsNullOrWhiteSpace(r.MESSAGE))
                                ?.MESSAGE?.Trim();

            string prefix;
            int seq; // akan dinaikkan sebelum dipakai

            if (!string.IsNullOrEmpty(autoTR))
            {

                var m = Regex.Match(autoTR, @"^(.*?)(\d{3})$");
                if (m.Success)
                {
                    prefix = m.Groups[1].Value;
                    seq = int.Parse(m.Groups[2].Value);
                }
                else
                {
                    // Fallback: pakai full sebagai prefix, mulai dari 001
                    prefix = autoTR;
                    seq = 0;
                }
            }
            else
            {
                // AutoTR kosong -> pakai MESSAGE
                if (!string.IsNullOrEmpty(message))
                {
                    // Format dengan plus: BA...+001  -> ambil BA... sebagai prefix
                    var mPlus = Regex.Match(message, @"^(.*?)[+](\d{3})$");
                    if (mPlus.Success)
                    {
                        prefix = mPlus.Groups[1].Value;
                        seq = 0; // mulai 001
                    }
                    else
                    {
                        // ⚠️ Perbaikan penting:
                        // JANGAN potong 3 digit terakhir; gunakan FULL MESSAGE sebagai prefix.
                        // Contoh: MESSAGE = "BA10038202522223" -> BANew pertama "BA10038202522223001"
                        prefix = message;
                        seq = 0;
                    }
                }
                else
                {
                    // Tidak ada sumber prefix -> tidak stamping
                    return;
                }
            }

            // Kelompok per kategori = 2 digit depan ItemNo, urutan kemunculan
            string KeyFrom(DetailDataInsertReturn r)
            {
                var item = r.ItemNo?.Trim() ?? string.Empty;
                return item.Length >= 2 ? item.Substring(0, 2) : item;
            }

            var categoryOrder = new List<string>();
            foreach (var r in rows)
            {
                var key = KeyFrom(r);
                if (!categoryOrder.Any(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase)))
                    categoryOrder.Add(key);
            }

            // Assign BANew berurutan, TIDAK reset per kategori (running global)
            foreach (var cat in categoryOrder)
            {
                foreach (var r in rows.Where(x => string.Equals(KeyFrom(x), cat, StringComparison.OrdinalIgnoreCase)))
                {
                    seq++;
                    r.BANew = $"{prefix}{seq:D3}";
                }
            }
        }

        public static void StampItemLotFromJsonIsiData(List<AGetReportSentTRList> rows)
        {
            if (rows == null || rows.Count == 0) return;

            // Cache parsing per JsonIsiData + pointer round-robin per JsonIsiData
            var cache = new Dictionary<string, List<(string itemNo, string lotNo, string qty)>>(StringComparer.Ordinal);
            var nextIndex = new Dictionary<string, int>(StringComparer.Ordinal);

            foreach (var r in rows)
            {
                if (r == null) continue;
                var json = r.JsonIsiData?.Trim();
                if (string.IsNullOrWhiteSpace(json)) continue;

                if (!cache.TryGetValue(json, out var lineList))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(json);

                        JsonElement first = doc.RootElement;
                        if (first.ValueKind == JsonValueKind.Array)
                        {
                            if (first.GetArrayLength() == 0) continue;
                            first = first[0];
                        }

                        if (!first.TryGetProperty("SourceLines", out var src) ||
                            src.ValueKind != JsonValueKind.Array ||
                            src.GetArrayLength() == 0)
                        {
                            continue;
                        }

                        lineList = new List<(string itemNo, string lotNo, string qty)>(src.GetArrayLength());
                        foreach (var line in src.EnumerateArray())
                        {
                            var itemNo = line.TryGetProperty("ItemNo", out var itemNoEl) ? itemNoEl.GetString() : null;
                            var lotNo = line.TryGetProperty("LotNo", out var lotNoEl) ? lotNoEl.GetString() : null;

                            string qty = null;
                            if (line.TryGetProperty("Quantity", out var qtyEl))
                            {
                                qty = qtyEl.ValueKind == JsonValueKind.Number
                                      ? qtyEl.GetRawText()       // aman untuk int/decimal, tetap dalam bentuk string angka
                                      : qtyEl.GetString();
                            }

                            lineList.Add((itemNo, lotNo, qty));
                        }

                        cache[json] = lineList;
                        nextIndex[json] = 0;
                    }
                    catch (JsonException)
                    {
                        // JSON tidak valid -> biarkan baris ini apa adanya
                        continue;
                    }
                }

                if (lineList == null || lineList.Count == 0) continue;

                // Distribusikan per kemunculan (round-robin) agar tidak semua mengambil index 0
                var idx = nextIndex[json];
                var pick = lineList[idx % lineList.Count];
                nextIndex[json] = idx + 1;

                r.ItemNo = pick.itemNo;
                r.LotNo = pick.lotNo;
                r.Qty = pick.qty;   // <<-- Quantity ikut diisi ke properti string Qty
            }
        }
    }

}




