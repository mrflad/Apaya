using System.Drawing.Imaging;
using System.Drawing;
using ClosedXML.Excel;
using SCBR.Models.ReceiveWMS;
using SCBR.Models;
using QRCoder;


namespace SCBR.Services
{
    public class ReceiveWMSService
    {

        public async Task<byte[]> GetReceiveWMSDetailDownload(List<ReceiveWMSDetailDownload> Data, List<ReceiveWMSStatus> Status)
        {
            byte[]? result = null;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ReceiveDetail");

                    worksheet.Cell(1, 1).Value = "TrailerId";
                    worksheet.Cell(1, 2).Value = "Warehouse";
                    worksheet.Cell(1, 3).Value = "WarehouseName";
                    worksheet.Cell(1, 4).Value = "SourceName";
                    worksheet.Cell(1, 5).Value = "StatusHeader";
                    worksheet.Cell(1, 6).Value = "ReceiptId";
                    worksheet.Cell(1, 7).Value = "ReceiptType";
                    worksheet.Cell(1, 8).Value = "PurchaseOrderId";
                    worksheet.Cell(1, 9).Value = "ItemNo";
                    worksheet.Cell(1, 10).Value = "ItemName";
                    worksheet.Cell(1, 11).Value = "OriginalTotalQuantity";
                    worksheet.Cell(1, 12).Value = "OpenQty";
                    worksheet.Cell(1, 13).Value = "UOM";
                    worksheet.Cell(1, 14).Value = "LotControlled";
                    worksheet.Cell(1, 15).Value = "Notes";
                    worksheet.Cell(1, 16).Value = "StatusDetail";
                    worksheet.Cell(1, 17).Value = "Remarks";
                    worksheet.Cell(1, 18).Value = "AuditDateTime";
                    worksheet.Cell(1, 19).Value = "AuditUsername";
                    worksheet.Cell(1, 20).Value = "NoSuratJalan";

                    foreach (ReceiveWMSDetailDownload dataRow in Data)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.TrailerId;
                        worksheet.Cell(row, 2).Value = dataRow.Warehouse;
                        worksheet.Cell(row, 3).Value = dataRow.WarehouseName;
                        worksheet.Cell(row, 4).Value = dataRow.SourceName;
                        worksheet.Cell(row, 5).Value = Status.Where(x => x.Status == dataRow.StatusHeader).FirstOrDefault()?.StatusName ?? string.Empty ;
                        worksheet.Cell(row, 6).Value = dataRow.ReceiptId;
                        worksheet.Cell(row, 7).Value = dataRow.ReceiptType;
                        worksheet.Cell(row, 8).Value = dataRow.PurchaseOrderId;
                        worksheet.Cell(row, 9).Value = dataRow.ItemNo;
                        worksheet.Cell(row, 10).Value = dataRow.ItemName;
                        worksheet.Cell(row, 11).Value = dataRow.OriginalTotalQuantity;
                        worksheet.Cell(row, 12).Value = dataRow.OpenQty;
                        worksheet.Cell(row, 13).Value = dataRow.UOM;
                        worksheet.Cell(row, 14).Value = dataRow.LotControlled;
                        worksheet.Cell(row, 15).Value = dataRow.Notes;
                        worksheet.Cell(row, 16).Value = Status.Where(x => x.Status == dataRow.StatusDetail).FirstOrDefault()?.StatusName ?? string.Empty;
                        worksheet.Cell(row, 17).Value = dataRow.Remarks;
                        worksheet.Cell(row, 18).Value = dataRow.AuditDateTime.AddHours(7);
                        worksheet.Cell(row, 19).Value = dataRow.AuditUsername;
                        worksheet.Cell(row, 20).Value = dataRow.NoSuratJalan;
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return result;
        }

        public async Task<byte[]> GetReceiveWMSCheckerDownload(List<ReceiveWMSCheckerDownload> Data, List<ReceiveWMSStatus> Status)
        {
            byte[]? result = null;
            int row = 2;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ReceiveChecker");

                    worksheet.Cell(1, 1).Value = "TrailerId";
                    worksheet.Cell(1, 2).Value = "Warehouse";
                    worksheet.Cell(1, 3).Value = "WarehouseName";
                    worksheet.Cell(1, 4).Value = "SourceName";
                    worksheet.Cell(1, 5).Value = "ItemNo";
                    worksheet.Cell(1, 6).Value = "ItemName";
                    worksheet.Cell(1, 7).Value = "Qty";
                    worksheet.Cell(1, 8).Value = "UOM";
                    worksheet.Cell(1, 9).Value = "Lottable";
                    worksheet.Cell(1, 10).Value = "LotExpiration";
                    worksheet.Cell(1, 11).Value = "LicencePlate";
                    worksheet.Cell(1, 12).Value = "Status";
                    worksheet.Cell(1, 13).Value = "DispositionCode";
                    worksheet.Cell(1, 14).Value = "DispositionCodeName";
                    worksheet.Cell(1, 15).Value = "AuditUserName";
                    worksheet.Cell(1, 16).Value = "AuditDateTime";

                    foreach (var dataRow in Data)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.TrailerId;
                        worksheet.Cell(row, 2).Value = dataRow.Warehouse;
                        worksheet.Cell(row, 3).Value = dataRow.WarehouseName;
                        worksheet.Cell(row, 4).Value = dataRow.SourceName;
                        worksheet.Cell(row, 5).Value = dataRow.ItemNo;
                        worksheet.Cell(row, 6).Value = dataRow.ItemName;
                        worksheet.Cell(row, 7).Value = dataRow.Qty;
                        worksheet.Cell(row, 8).Value = dataRow.UOM;
                        worksheet.Cell(row, 9).Value = dataRow.Lottable;
                        worksheet.Cell(row, 10).Value = dataRow.LotExpiration;
                        worksheet.Cell(row, 11).Value = dataRow.LicencePlate;
                        worksheet.Cell(row, 12).Value = Status.Where(x => x.Status == dataRow.Status).FirstOrDefault()?.StatusName ?? string.Empty; ;
                        worksheet.Cell(row, 13).Value = dataRow.DispositionCode;
                        worksheet.Cell(row, 14).Value = dataRow.DispositionCodeName;
                        worksheet.Cell(row, 15).Value = dataRow.AuditUserName;
                        worksheet.Cell(row, 16).Value = dataRow.AuditDateTime.AddHours(7);

                        row++;
                    }

                    worksheet.Columns().AdjustToContents();
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return result!;
        }

        public async Task<byte[]> GetReceiveWMSTemplateUploadTrailer()
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Upload Trailer");

                    worksheet.Cell(1, 1).Value = "TO NO";
                    worksheet.Cell(1, 2).Value = "Load Manifest No";
                    worksheet.Cell(1, 3).Value = "Transfer Order No";
                    worksheet.Cell(1, 4).Value = "GI No";
                    worksheet.Cell(1, 5).Value = "Internal Receipt Number";
                    worksheet.Cell(1, 6).Value = "Trailer Id";

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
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

        public async Task<byte[]> GetReceiveWMSTemplateUOM()
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Upload UOM");

                    worksheet.Cell(1, 1).Value = "Site Id";
                    worksheet.Cell(1, 2).Value = "Site Name";
                    worksheet.Cell(1, 3).Value = "Category Name";
                    worksheet.Cell(1, 4).Value = "Item No";
                    worksheet.Cell(1, 5).Value = "Description";
                    worksheet.Cell(1, 6).Value = "Item id";
                    worksheet.Cell(1, 7).Value = "Qty UM";
                    worksheet.Cell(1, 8).Value = "Convertion Qty";
                    worksheet.Cell(1, 9).Value = "Length";
                    worksheet.Cell(1, 10).Value = "Width";
                    worksheet.Cell(1, 11).Value = "Height";

                    worksheet.Range("L1:M1").Merge();
                    worksheet.Cell(1, 12).Value = "Weight"; 

                    worksheet.Cell(1, 14).Value = "Movement Class";
                    worksheet.Cell(1, 15).Value = "Sequence";
                    worksheet.Cell(1, 16).Value = "Treat as full Percent";
                    worksheet.Cell(1, 17).Value = "Treat as Loose in Container creation";
                    worksheet.Cell(1, 18).Value = "DimensionUm";
                    worksheet.Cell(1, 19).Value = "WeightUm";

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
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

        public string GenerateQRCode(string NoLPN)
        {
            string value = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(NoLPN))
                {
                    using MemoryStream ms = new();
                    QRCodeGenerator qrCodeGenerate = new();
                    QRCodeData qrCodeData = qrCodeGenerate.CreateQrCode(NoLPN, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new(qrCodeData);
                    using Bitmap qrBitMap = qrCode.GetGraphic(20);
                    qrBitMap.Save(ms, ImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    value = string.Format("data:image/png;base64,{0}", base64);
                }
            }
            catch (Exception ex)
            {
                value = ex.Message;
            }
            return value;


        }

        public  byte[] GenerateQRCode2(string noLPN)
        {
            if (string.IsNullOrEmpty(noLPN))
                return Array.Empty<byte>();

            using MemoryStream ms = new();
            QRCodeGenerator qrCodeGenerate = new();
            QRCodeData qrCodeData = qrCodeGenerate.CreateQrCode(noLPN, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new(qrCodeData);

            using Bitmap qrBitMap = qrCode.GetGraphic(20);
            qrBitMap.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }

    }
}
