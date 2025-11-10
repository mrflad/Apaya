using ClosedXML.Excel;
using System.Data;

namespace SCBR.Services
{
    public class PlanogramBRService
    {


        public async Task<byte[]> GetPlanogramDataDownload(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Planogram");

                    worksheet.Cell(row, 1).Value = "StoreId";
                    worksheet.Cell(row, 2).Value = "StoreName";
                    worksheet.Cell(row, 3).Value = "CategoryId";
                    worksheet.Cell(row, 4).Value = "CategoryName";
                    worksheet.Cell(row, 5).Value = "ItemNo";
                    worksheet.Cell(row, 6).Value = "Description";
                    worksheet.Cell(row, 7).Value = "Capacity";
                    worksheet.Cell(row, 8).Value = "RepsysItem";
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["StoreId"].ToString();
                        worksheet.Cell(row, 2).Value = item["StoreName"].ToString();
                        worksheet.Cell(row, 3).Value = item["CategoryId"].ToString();
                        worksheet.Cell(row, 4).Value = item["CategoryName"].ToString();
                        worksheet.Cell(row, 5).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 6).Value = item["Description"].ToString();
                        worksheet.Cell(row, 7).Value = item["Capacity"].ToString();
                        worksheet.Cell(row, 8).Value = item["RepsysItem"].ToString();
                        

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

        public async Task<byte[]> GetPlanogramRepsysDataDownload(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Planogram");

                    worksheet.Cell(row, 1).Value = "StoreId";
                    worksheet.Cell(row, 2).Value = "StoreName";
                    worksheet.Cell(row, 3).Value = "CategoryId";
                    worksheet.Cell(row, 4).Value = "CategoryName";
                    worksheet.Cell(row, 5).Value = "ItemNo";
                    worksheet.Cell(row, 6).Value = "Description";
                    worksheet.Cell(row, 7).Value = "Capacity";
                    worksheet.Cell(row, 8).Value = "PlanogramItem";

                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["StoreId"].ToString();
                        worksheet.Cell(row, 2).Value = item["StoreName"].ToString();
                        worksheet.Cell(row, 3).Value = item["CategoryId"].ToString();
                        worksheet.Cell(row, 4).Value = item["CategoryName"].ToString();
                        worksheet.Cell(row, 5).Value = item["ItemNo"].ToString();
                        worksheet.Cell(row, 6).Value = item["Description"].ToString();
                        worksheet.Cell(row, 7).Value = item["Capacity"].ToString();
                        worksheet.Cell(row, 8).Value = item["RepsysItem"].ToString();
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
