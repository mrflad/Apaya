using ClosedXML.Excel;
using SCBR.Models.ELogBook;

namespace SCBR.Services
{
    public class ElogBookService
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
                string fullFolderPath = Path.Combine(path, datePath +"\\" + IdSite);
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


        public async Task<byte[]> GetLogBookExportExcel(List<LogBook> LogBook)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("LogBook");

                    worksheet.Cell(1, 1).Value = "Id Code";
                    worksheet.Cell(1, 2).Value = "Event Date";
                    worksheet.Cell(1, 3).Value = "Event Time";
                    worksheet.Cell(1, 4).Value = "Id Site";
                    worksheet.Cell(1, 5).Value = "Site Name";
                    worksheet.Cell(1, 6).Value = "Location Name";
                    worksheet.Cell(1, 7).Value = "Type Name";
                    worksheet.Cell(1, 8).Value = "Category Header Name";
                    worksheet.Cell(1, 9).Value = "Category Detail Name";
                    worksheet.Cell(1, 10).Value = "Position Name";
                    worksheet.Cell(1, 11).Value = "Division Name";
                    worksheet.Cell(1, 12).Value = "Information Name";
                    worksheet.Cell(1, 13).Value = "Status Name";
                    worksheet.Cell(1, 14).Value = "Event Detail";
                    worksheet.Cell(1, 15).Value = "Created By";

                    if (LogBook != null)
                    {
                        foreach (LogBook dataRow in LogBook)
                        {
                            worksheet.Cell(row, 1).Value = dataRow.IdCode;
                            if (dataRow.EventDate == DateTime.MinValue)
                            {
                                worksheet.Cell(row, 2).Value = "";
                            }
                            else
                            {
                                worksheet.Cell(row, 2).Value = dataRow.EventDate;
                            }
                            if (dataRow.EventTime == DateTime.MinValue)
                            {
                                worksheet.Cell(row, 3).Value = "";
                            }
                            else
                            {
                                worksheet.Cell(row, 3).Value = dataRow.EventTime;
                            }
                            worksheet.Cell(row, 4).Value = dataRow.IdSite;
                            worksheet.Cell(row, 5).Value = dataRow.SiteName;
                            worksheet.Cell(row, 6).Value = dataRow.LocationName;
                            worksheet.Cell(row, 7).Value = dataRow.TypeName;
                            worksheet.Cell(row, 8).Value = dataRow.CategoryHeaderName;
                            worksheet.Cell(row, 9).Value = dataRow.CategoryDetailName;
                            worksheet.Cell(row, 10).Value = dataRow.PositionName;
                            worksheet.Cell(row, 11).Value = dataRow.DivisionName;
                            worksheet.Cell(row, 12).Value = dataRow.InformationName;
                            worksheet.Cell(row, 13).Value = dataRow.StatusName;
                            worksheet.Cell(row, 14).Value = dataRow.EventDetail;
                            worksheet.Cell(row, 15).Value = dataRow.CreatedBy;

                            row++;
                            inttmp++;
                        }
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
                ex.Message.ToString();
                throw;
            }
            return result;

        }



    }
}
