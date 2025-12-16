using ClosedXML.Excel;
using System.Data;

namespace SCBR.Services
{
    public class TransportTrackingV2BRService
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
        public static string BuildFullPath(string rootFolder, string relativeFilePath)
        {
            if (string.IsNullOrWhiteSpace(rootFolder))
                throw new ArgumentException("Root folder tidak boleh kosong.", nameof(rootFolder));

            if (string.IsNullOrWhiteSpace(relativeFilePath))
                throw new ArgumentException("Relative file path tidak boleh kosong.", nameof(relativeFilePath));

            // Buang slash berlebih
            var cleanRoot = rootFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var cleanRelative = relativeFilePath.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            return Path.Combine(cleanRoot, cleanRelative);
        }


        public static byte[] DownloadFile(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                throw new ArgumentException("Path file tidak boleh kosong.", nameof(fullPath));

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File tidak ditemukan: {fullPath}", fullPath);

            return File.ReadAllBytes(fullPath);
        }

        public async Task<byte[]> GetProsesReportTracking(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Piditi Checker DC");



                    worksheet.Cell(row, 1).Value = "SiteId";
                    worksheet.Cell(row, 2).Value = "SiteName";
                    worksheet.Cell(row, 3).Value = "Type";
                    worksheet.Cell(row, 4).Value = "Jenis";
                    worksheet.Cell(row, 5).Value = "Nopol";
                    worksheet.Cell(row, 6).Value = "DriverName";

                    worksheet.Cell(row, 7).Value = "Expedisi";
                    worksheet.Cell(row, 8).Value = "RTG";
                    worksheet.Cell(row, 9).Value = "SafetyChecklist";
                    worksheet.Cell(row, 10).Value = "Checker";
                    worksheet.Cell(row, 11).Value = "Operator";
                    worksheet.Cell(row, 12).Value = "Note";
                    worksheet.Cell(row, 13).Value = "NoLM";
                    worksheet.Cell(row, 14).Value = "JumlahTR";
                    worksheet.Cell(row, 15).Value = "QtyLD";
                    worksheet.Cell(row, 16).Value = "JumlahPalet";
                    worksheet.Cell(row, 17).Value = "JumlahKoli";
                    worksheet.Cell(row, 18).Value = "JumlahBoxKoli";
                    worksheet.Cell(row, 19).Value = "StatusName";
                  








                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["SiteId"].ToString();
                        worksheet.Cell(row, 2).Value = item["SiteName"].ToString();
                        worksheet.Cell(row, 3).Value = item["Type"].ToString();
                        worksheet.Cell(row, 4).Value = item["Jenis"].ToString();
                        worksheet.Cell(row, 5).Value = item["Nopol"].ToString();
                        worksheet.Cell(row, 6).Value = item["DriverName"].ToString();
                        worksheet.Cell(row, 7).Value = item["Expedisi"].ToString();
                        worksheet.Cell(row, 8).Value = item["RTG"].ToString();
                        worksheet.Cell(row, 9).Value = item["SafetyChecklist"].ToString();
                        worksheet.Cell(row, 10).Value = item["Checker"].ToString();
                        worksheet.Cell(row, 11).Value = item["Operator"].ToString();
                        worksheet.Cell(row, 12).Value = item["Note"].ToString();
                        worksheet.Cell(row, 13).Value = item["NoLM"].ToString();
                        worksheet.Cell(row, 14).Value = item["JumlahTR"].ToString();
                        worksheet.Cell(row, 15).Value = item["QtyLD"].ToString();
                        worksheet.Cell(row, 16).Value = item["JumlahPalet"].ToString();
                        worksheet.Cell(row, 17).Value = item["JumlahKoli"].ToString();
                        worksheet.Cell(row, 18).Value = item["JumlahBoxKoli"].ToString();
                        worksheet.Cell(row, 19).Value = item["StatusName"].ToString();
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
