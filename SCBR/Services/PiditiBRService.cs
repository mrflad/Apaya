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


        public async Task<byte[]> CreateQRInitialWavenumber(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);

            PdfPage page = document.AddPage();
            page.Width = XUnit.FromMillimeter(50); // Misalnya, 50mm untuk lebar
            page.Height = XUnit.FromMillimeter(70); // Misalnya, 70mm untuk tinggi
            page.Orientation = PageOrientation.Portrait; // Menggunakan orientasi portrait
            XGraphics gfx = XGraphics.FromPdfPage(page);

            int x = 20; // Margin kiri
            int y = 20; // Margin atas
            int qrCodeSize = 100; // Ukuran QR Code

            // Ambil nilai "Initial" dan "Wavenumber" dari baris pertama karena semua ditampilkan dalam satu halaman
            string initial = data.Rows[0]["Initial"].ToString();
            string wavenumber = data.Rows[0]["WaveNumber"].ToString();

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(initial, QRCodeGenerator.ECCLevel.Q))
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

            // Menampilkan Wavenumber dan Initial di bawah QR Code
            string displayText = "Wave Number: " + wavenumber;
            string displayText1 = "Initial : " +initial;

            gfx.DrawString(displayText, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 10, page.Width.Point, 0), XStringFormats.TopLeft);
            gfx.DrawString(displayText1, font, XBrushes.Black, new XRect(x, y + qrCodeSize + 30, page.Width.Point, 0), XStringFormats.TopLeft);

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

        public async Task<byte[]> ReportSuratJalanKoli(DataTable data)
        {
            byte[]? result = null;
            PdfDocument document = new PdfDocument();
            XFont font = new XFont("Arial", 10, XFontStyle.Regular);
            DataRow firstRow = data.Rows[0];
            PdfPage page = document.AddPage();
            page.Orientation = PageOrientation.Landscape;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            int x = 50, y = 50;
            int numberColumnWidth = 50;
            int noKoliColumnWidth = 100; // Width for NoKoli column
            int kosongColumnWidth = 50; // Adjusted width for the kosong column

            // Menampilkan "SURAT JALAN KOLI" dan nilai "Initial"
            gfx.DrawString("SURAT JALAN KOLI : " + firstRow["Initial"].ToString(), font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);

            // Tambahkan jarak 20 atau 50 sebelum menampilkan "To Site Name"
            int spacing = 20; // Ganti dengan 50 jika diperlukan
            y += spacing; // Menyesuaikan posisi y dengan jarak yang ditambahkan

            gfx.DrawString("To Site Name : " + firstRow["ToSiteName"].ToString(), font, XBrushes.Black, new XRect(x, y, page.Width, page.Height), XStringFormats.TopLeft);

            int startY = y + 90; // Sesuaikan posisi awal untuk menampilkan data, berdasarkan penambahan jarak

            HashSet<string> displayedWaveNumbers = new HashSet<string>();

            int rowNum = 1;
            foreach (DataRow dr in data.Rows)
            {
                string waveNumber = dr["WaveNumber"].ToString();
                if (!displayedWaveNumbers.Contains(waveNumber))
                {
                    gfx.DrawString("Wave Number: " + waveNumber, font, XBrushes.Black, new XRect(x, startY, page.Width, 20), XStringFormats.TopLeft);
                    displayedWaveNumbers.Add(waveNumber);
                    startY += 20; // Pindah ke bawah setelah menampilkan
                }

                string noKoliText = dr["NoKoli"].ToString();

                gfx.DrawRectangle(XPens.Black, x, startY, numberColumnWidth, 20); // No column
                gfx.DrawString(rowNum.ToString(), font, XBrushes.Black, new XRect(x + 2, startY + 2, numberColumnWidth, 20), XStringFormats.TopLeft);

                gfx.DrawRectangle(XPens.Black, x + numberColumnWidth, startY, noKoliColumnWidth, 20); // NoKoli column
                gfx.DrawString(noKoliText, font, XBrushes.Black, new XRect(x + numberColumnWidth + 2, startY + 2, noKoliColumnWidth, 20), XStringFormats.TopLeft);

                gfx.DrawRectangle(XPens.Black, x + numberColumnWidth + noKoliColumnWidth, startY, kosongColumnWidth, 20); // Kosong column

                startY += 20; // Pindah ke baris berikutnya
                rowNum++;
            }

            // Bagian untuk tanda tangan
            int signatureWidth = (int)(page.Width - 2 * x) / 4;
            int signatureSpace = 20; // Atau gunakan 50 untuk spasi yang lebih besar
            int signatureXAdjustment = 150; // Additional space to the right

            int signatureX = x + numberColumnWidth + noKoliColumnWidth + kosongColumnWidth + signatureXAdjustment; // Adjusted position
            int signatureHeight = 60;
            string[] labels = { "Di Buat Oleh", "Diperiksa Oleh", "Disaksikan Oleh", "Penerima" };
            for (int i = 0; i < labels.Length; i++)
            {
                gfx.DrawRectangle(XPens.Black, signatureX, y + i * (signatureHeight + signatureSpace), signatureWidth, signatureHeight);
                gfx.DrawString(labels[i], font, XBrushes.Black, new XRect(signatureX + 2, y + i * (signatureHeight + signatureSpace) - 15, signatureWidth, 15), XStringFormats.TopLeft);
            }

            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream, false);
                result = stream.ToArray();
            }

            return result;
        }

        public string GenerateNoKoli(int idSite)
        {
            var timestamp = DateTime.Now.ToString("HHmmssfff");
            
            // Menggabungkan idSiteString dengan timestamp
            return $"{timestamp}";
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


    }

}




