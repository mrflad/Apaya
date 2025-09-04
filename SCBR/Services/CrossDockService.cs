using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using QRCoder;
using SCBR.Models.CrossDock;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using System.Drawing;
using System.Drawing.Imaging;
using Image = SixLabors.ImageSharp.Image;

namespace SCBR.Services
{
    public class CrossDockService
    {
        public string getDateFolder()
        {
            string datePath = DateTime.Now.ToString(@"yyyy\\MM\\dd");

            return datePath;
        }

        //public void SaveFile(string path, byte[] content, string filename, string IdSite)
        //{
        //    try
        //    {
        //        string datePath = DateTime.Now.ToString("yyyy/MM/dd");
        //        string fullFolderPath = Path.Combine(path, datePath + "\\" + IdSite);
        //        string filePath = Path.Combine(fullFolderPath, filename);

        //        if (!Directory.Exists(fullFolderPath))
        //        {
        //            Directory.CreateDirectory(fullFolderPath);
        //        }

        //        // Create a new file     
        //        using (FileStream fs = System.IO.File.Create(filePath))
        //        {
        //            fs.Write(content, 0, content.Length);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.Message.ToString();
        //        throw;
        //    }
        //}

        public static (string FileName, byte[] CompressedBytes, long Size) SaveFile(
            string path,
            byte[] content,
            string filename,
            string IdSite)
        {
            try
            {
                using (var image = Image.Load(content, out IImageFormat format))
                {
                    int width = image.Width;
                    int height = image.Height;

                    // Resize 70% dari ukuran asli
                    int newWidth = (int)(width * 0.5);
                    int newHeight = (int)(height * 0.5);

                    image.Mutate(x => x.Resize(newWidth, newHeight));

                    using (var ms = new MemoryStream())
                    {
                        if (format == JpegFormat.Instance)
                        {
                            var encoder = new JpegEncoder { Quality = 50 };
                            image.Save(ms, encoder);
                        }
                        else
                        {
                            image.Save(ms, format);
                        }

                        byte[] resizedBytes = ms.ToArray();

                        // Simpan fisik ke folder
                        var finalFileName = SavePhysicalFile(path, resizedBytes, filename, IdSite);

                        return (finalFileName, resizedBytes, resizedBytes.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SaveFile error: {ex.Message}");
                throw;
            }
        }
        private static string SavePhysicalFile(string path, byte[] content, string filename, string IdSite)
        {
            string datePath = DateTime.Now.ToString("yyyy/MM/dd");
            string fullFolderPath = Path.Combine(path, datePath, IdSite);
            string filePath = Path.Combine(fullFolderPath, filename);

            if (!Directory.Exists(fullFolderPath))
            {
                Directory.CreateDirectory(fullFolderPath);
            }

            // Cek duplikat filename
            int fileCounter = 1;
            string originalFileName = Path.GetFileNameWithoutExtension(filename);
            string fileExtension = Path.GetExtension(filename);

            while (System.IO.File.Exists(filePath))
            {
                filename = $"{originalFileName} ({fileCounter}){fileExtension}";
                filePath = Path.Combine(fullFolderPath, filename);
                fileCounter++;
            }

            File.WriteAllBytes(filePath, content);

            return filename;
        }


        public byte[] DownloadFile(string path)
        {
            byte[]? fileBytes = null;
            try
            {
                fileBytes = System.IO.File.ReadAllBytes(path);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return fileBytes;
        }

        public string GenerateQRCode(string NoKoli)
        {
            string value = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(NoKoli))
                {
                    using MemoryStream ms = new();
                    QRCodeGenerator qrCodeGenerate = new();
                    QRCodeData qrCodeData = qrCodeGenerate.CreateQrCode(NoKoli, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new(qrCodeData);
                    using Bitmap qrBitMap = qrCode.GetGraphic(20);
                    qrBitMap.Save(ms, ImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    value = string.Format("data:image/png;base64,{0}", base64);
                }
            }
            catch (Exception ex)
            { 
                value= ex.Message;
            }
            return value;


        }

        public byte[] ExportDataCrossDock(List<CrossDockDownloadData> data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("CrossDock Data");

                    worksheet.Cell(row, 1).Value = "Id Code";
                    worksheet.Cell(row, 2).Value = "VendorName";
                    worksheet.Cell(row, 3).Value = "FromSiteName";
                    worksheet.Cell(row, 4).Value = "ToSiteName";
                    worksheet.Cell(row, 5).Value = "NoLMVendor";
                    worksheet.Cell(row, 6).Value = "TotalKoli";
                    worksheet.Cell(row, 7).Value = "TotalDocument";
                    worksheet.Cell(row, 8).Value = "CreateDate";
                    worksheet.Cell(row, 9).Value = "FromSiteNameTransit";
                    worksheet.Cell(row, 10).Value = "ToSiteNameTransit";
                    worksheet.Cell(row, 11).Value = "NoLM";
                    worksheet.Cell(row, 12).Value = "Status";
                    worksheet.Cell(row, 13).Value = "ProcessSent";
                    worksheet.Cell(row, 14).Value = "EndStatus";

                    foreach (var item in data)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item.IdCode;
                        worksheet.Cell(row, 2).Value = item.VendorName;
                        worksheet.Cell(row, 3).Value = item.FromSiteName;
                        worksheet.Cell(row, 4).Value = item.ToSiteName;
                        worksheet.Cell(row, 5).Value = item.NoLMVendor;
                        worksheet.Cell(row, 6).Value = item.TotalKoli;
                        worksheet.Cell(row, 7).Value = item.TotalDocument;
                        worksheet.Cell(row, 8).Value = (item.CreateDate != DateTime.MinValue) ? Convert.ToDateTime(item.CreateDate).AddHours(7) : "";
                        worksheet.Cell(row, 9).Value = item.FromSiteNameTransit;
                        worksheet.Cell(row, 10).Value = item.ToSiteNameTransit;
                        worksheet.Cell(row, 11).Value = item.NoLM;
                        worksheet.Cell(row, 12).Value = item.Status;
                        worksheet.Cell(row, 13).Value = (item.ProcessSent != DateTime.MinValue) ? Convert.ToDateTime(item.ProcessSent).AddHours(7) : "";
                        worksheet.Cell(row, 14).Value = item.EndStatus;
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

        public byte[] DownloadYear(List<respCrossDockDownloadReportYear> data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("CrossDock Report Year");

                    worksheet.Cell(row, 1).Value = "Id Code";
                    worksheet.Cell(row, 2).Value = "VendorName";
                    worksheet.Cell(row, 3).Value = "FromSiteName";
                    worksheet.Cell(row, 4).Value = "ToSiteName";
                    worksheet.Cell(row, 5).Value = "NoLMVendor";
                    worksheet.Cell(row, 6).Value = "TotalKoli";
                    worksheet.Cell(row, 7).Value = "TotalDocument";
                    worksheet.Cell(row, 8).Value = "CreateDate";
                    worksheet.Cell(row, 9).Value = "FromSiteNameTransit";
                    worksheet.Cell(row, 10).Value = "ToSiteNameTransit";
                    worksheet.Cell(row, 11).Value = "NoLM";
                    worksheet.Cell(row, 12).Value = "Status";
                    worksheet.Cell(row, 13).Value = "ProcessSent";
                    worksheet.Cell(row, 14).Value = "EndStatus";
                    worksheet.Cell(row, 15).Value = "NoTr";
                    worksheet.Cell(row, 16).Value = "ItemNo";
                    worksheet.Cell(row, 17).Value = "Description";
                    worksheet.Cell(row, 18).Value = "Qty";
                    worksheet.Cell(row, 19).Value = "CostAmount";
                    worksheet.Cell(row, 20).Value = "EndStAmountSupplieratus";

                    foreach (var item in data)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item.IdCode;
                        worksheet.Cell(row, 2).Value = item.VendorName;
                        worksheet.Cell(row, 3).Value = item.FromSiteName;
                        worksheet.Cell(row, 4).Value = item.ToSiteName;
                        worksheet.Cell(row, 5).Value = item.NoLmVendor;
                        worksheet.Cell(row, 6).Value = item.TotalKoli;
                        worksheet.Cell(row, 7).Value = item.TotalDocument;
                        worksheet.Cell(row, 8).Value = (item.CreateDate != string.Empty) ? Convert.ToDateTime(item.CreateDate).AddHours(7) : "";
                        worksheet.Cell(row, 9).Value = item.FromSiteNameTransit;
                        worksheet.Cell(row, 10).Value = item.ToSiteNameTransit;
                        worksheet.Cell(row, 11).Value = item.NoLm;
                        worksheet.Cell(row, 12).Value = item.Status;
                        worksheet.Cell(row, 13).Value = (item.ProcessSent != string.Empty) ? Convert.ToDateTime(item.ProcessSent).AddHours(7) : "";
                        worksheet.Cell(row, 14).Value = item.EndStatus;
                        worksheet.Cell(row, 15).Value = item.NoTr;
                        worksheet.Cell(row, 16).Value = item.ItemNo;
                        worksheet.Cell(row, 17).Value = item.Description;
                        worksheet.Cell(row, 18).Value = item.Qty;
                        worksheet.Cell(row, 19).Value = item.CostAmount;
                        worksheet.Cell(row, 20).Value = item.AmountSupplier;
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
            catch(Exception ex)
            {

            }
            return result;
        }
    }
}
