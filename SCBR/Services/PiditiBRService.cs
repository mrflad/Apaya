using ClosedXML.Excel;
using PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using QRCoder;
using System.Data;
using System.Drawing;
using System.IO;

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
                    worksheet.Cell(row, 2).Value = "Item No";
                    worksheet.Cell(row, 3).Value = "Description";
                    worksheet.Cell(row, 4).Value = "Internal Shipment Number";
                    worksheet.Cell(row, 5).Value = "Original Total Qty Picklist";
                    worksheet.Cell(row, 6).Value = "Adjusted QtyPicklist";
                    worksheet.Cell(row, 7).Value = "Diferent";
                    worksheet.Cell(row, 8).Value = "Lottable2";



                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["WaveNumber"].ToString();
                        worksheet.Cell(row, 2).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 3).Value = item["Description"].ToString();
                        worksheet.Cell(row, 4).Value = item["InternalShipmentNumber"].ToString();
                        worksheet.Cell(row, 5).Value = Convert.ToInt32(item["OriginalTotalQtyPicklist"]);
                        worksheet.Cell(row, 6).Value = Convert.ToInt32(item["AdjustedQtyPicklist"]);
                        worksheet.Cell(row, 7).Value = Convert.ToInt32(item["Diferent"]);
                        worksheet.Cell(row, 8).Value = item["Lottable2"].ToString();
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
                PdfPage page = document.AddPage();
                page.Orientation = PageOrientation.Landscape;
                XGraphics gfx = XGraphics.FromPdfPage(page);

                int x = 50, y = 50, qrCodeSize = 100, headerHeight = 20, rowHeight = 15, spacing = 10;
                int tableStartY = y + qrCodeSize + 30 + 15 + spacing;
                int tableWidth = (int)(page.Width - 2 * x);

                string noKoli = group.Key;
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

                gfx.DrawString("No Koli: " + noKoli, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width, page.Height), XStringFormats.TopLeft);
                //gfx.DrawString("Wave Number: " + group.First()["WaveNumber"].ToString(), font, XBrushes.Black, new XRect(x, y + qrCodeSize + 30, page.Width, page.Height), XStringFormats.TopLeft);

                int itemNoWidth = tableWidth / 6;
                int lottable2Width = tableWidth / 6;
                int uomWidth = tableWidth / 6;
                int descriptionWidth = tableWidth - itemNoWidth - lottable2Width - uomWidth;

                gfx.DrawString("ItemNo", font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, headerHeight), XStringFormats.TopLeft);
                gfx.DrawString("Description", font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, headerHeight), XStringFormats.TopLeft);
                gfx.DrawString("Lottable2", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, headerHeight), XStringFormats.TopLeft);
                gfx.DrawString("UOM", font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, headerHeight), XStringFormats.TopLeft);
                tableStartY += headerHeight;

                foreach (DataRow item in group)
                {
                    gfx.DrawString(item["ItemNo"].ToString(), font, XBrushes.Black, new XRect(x, tableStartY, itemNoWidth, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["Description"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth, tableStartY, descriptionWidth, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["Lottable2"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth, tableStartY, lottable2Width, rowHeight), XStringFormats.TopLeft);
                    gfx.DrawString(item["UOM"].ToString(), font, XBrushes.Black, new XRect(x + itemNoWidth + descriptionWidth + lottable2Width, tableStartY, uomWidth, rowHeight), XStringFormats.TopLeft);
                    tableStartY += rowHeight;
                }

                // Gambar garis hanya di atas dan bawah header, serta di bawah baris terakhir
                gfx.DrawLine(XPens.Black, x, y + qrCodeSize + 30 + 15 + spacing, x + tableWidth, y + qrCodeSize + 30 + 15 + spacing);
                gfx.DrawLine(XPens.Black, x, y + qrCodeSize + 30 + 15 + spacing + headerHeight, x + tableWidth, y + qrCodeSize + 30 + 15 + spacing + headerHeight);
                gfx.DrawLine(XPens.Black, x, tableStartY, x + tableWidth, tableStartY);
            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }


        public async Task<byte[]> CreateQRInitial(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);

            var groupedData = data.AsEnumerable().GroupBy(row => row.Field<string>("Initial"));

            foreach (var group in groupedData)
            {
                PdfPage page = document.AddPage();
                page.Width = XUnit.FromMillimeter(50); // Misalnya, 50mm untuk lebar
                page.Height = XUnit.FromMillimeter(50); // Misalnya, 50mm untuk tinggi
                page.Orientation = PageOrientation.Portrait; // Menggunakan orientasi potrait
                XGraphics gfx = XGraphics.FromPdfPage(page);

                int x = 0; // Koordinat x dimulai dari 0 karena ingin QR code menempati seluruh halaman
                int y = 0; // Koordinat y dimulai dari 0 karena ingin QR code menempati seluruh halaman
                int qrCodeSize = (int)page.Width; // Ukuran QR code sesuai dengan lebar halaman

                string noKoli = group.Key;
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
            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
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


    }
}




