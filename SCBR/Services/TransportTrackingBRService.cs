using ClosedXML.Excel;
using System.Data;

namespace SCBR.Services
{

    public class TransportTrackingBRService
    {
        public string getDateFolder()
        {
            string datePath = DateTime.Now.ToString(@"yyyy\\MM\\dd");

            return datePath;
        }

        public void SaveFile(string path, byte[] content, string filename, string IdSite)
        {
            try
            {
                string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                string fullFolderPath = Path.Combine(path, datePath + "\\" + IdSite);
                string filePath = Path.Combine(fullFolderPath, filename);

                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Create a new file     
                using (FileStream fs = System.IO.File.Create(filePath))
                {
                    fs.Write(content, 0, content.Length);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
        }


        public bool CalculateBalance(DataTable data)
        {
            // Loop untuk mengecek setiap baris di dalam DataTable
            foreach (DataRow row in data.Rows)
            {
              
                var noLMLP = row["NoLMLP"].ToString();
                var noLMModelnya = row["NoLMModelnya"].ToString();

               
                if (!noLMLP.Equals(noLMModelnya, StringComparison.OrdinalIgnoreCase))
                {
                    return false; 
                }
            }

            return true; 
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
        public async Task<byte[]> ExportReportExpedition(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Report Berita Acara");



                    worksheet.Cell(row, 1).Value = "TransporterName";
                    worksheet.Cell(row, 2).Value = "Plat Nomor";
                    worksheet.Cell(row, 3).Value = "Type Mobil";
                    worksheet.Cell(row, 4).Value = "Jenis Mobil";
                    worksheet.Cell(row, 5).Value = "Tujuan";
                    worksheet.Cell(row, 6).Value = "Status Terakhir";
                    worksheet.Cell(row, 7).Value = "AuditDateTime";





                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["TransporterName"].ToString();
                        worksheet.Cell(row, 2).Value = item["Plat_Nomor"].ToString();
                        worksheet.Cell(row, 3).Value = item["Type"].ToString();
                        worksheet.Cell(row, 4).Value = item["Jenis_Kendaraan"].ToString();
                        worksheet.Cell(row, 5).Value = item["ToSideId"].ToString();
                        worksheet.Cell(row, 6).Value = item["Nama_Status"].ToString();
                        worksheet.Cell(row, 7).Value = item["AuditDateTime"].ToString();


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


        public async Task<byte[]> ExportReportSupplier(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Report Supplier IN & OUT DC");



                    worksheet.Cell(row, 1).Value = "Nama Supplier";
                    worksheet.Cell(row, 2).Value = "Plat Nomor";
                    worksheet.Cell(row, 3).Value = "AuditDateTime";





                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["NamaSupplier"].ToString();
                   
                        worksheet.Cell(row, 2).Value = item["Plat_Nomor"].ToString();
                        worksheet.Cell(row, 3).Value = item["AuditDateTime"].ToString();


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
