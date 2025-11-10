using ClosedXML.Excel;
using System.Data;

namespace SCBR.Services
{
    public class BISTockSalesBRService
    {
        public async Task<byte[]> BIStockSalesGetDownload(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("BIStockSales");

                    worksheet.Cell(row, 1).Value = "LocationCode";
                    worksheet.Cell(row, 2).Value = "LocationName";
                    worksheet.Cell(row, 3).Value = "Consignment";
                    worksheet.Cell(row, 4).Value = "CategoryDescription";
                    worksheet.Cell(row, 5).Value = "ItemMasterBrand";
                    worksheet.Cell(row, 6).Value = "ItemFunction";
                    worksheet.Cell(row, 7).Value = "ItemSubFunction";
                    worksheet.Cell(row, 8).Value = "ItemCode";
                    worksheet.Cell(row, 9).Value = "ItemName";
                    worksheet.Cell(row, 10).Value = "TransactionCost";
                    worksheet.Cell(row, 11).Value = "QtyBaseUOM";
                    worksheet.Cell(row, 12).Value = "StockValue";
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["LocationCode"].ToString();
                        worksheet.Cell(row, 2).Value = item["LocationName"].ToString();
                        worksheet.Cell(row, 3).Value = item["Consignment"].ToString();
                        worksheet.Cell(row, 4).Value = item["CategoryDescription"].ToString();
                        worksheet.Cell(row, 5).Value = item["ItemMasterBrand"].ToString();
                        worksheet.Cell(row, 6).Value = item["ItemFunction"].ToString();
                        worksheet.Cell(row, 7).Value = item["ItemSubFunction"].ToString();
                        worksheet.Cell(row, 8).Value = item["ItemCode"].ToString();
                        worksheet.Cell(row, 9).Value = item["ItemName"].ToString();
                        worksheet.Cell(row, 10).Value = item["TransactionCost"].ToString();
                        worksheet.Cell(row, 11).Value = item["QtyBaseUOM"].ToString();
                        worksheet.Cell(row, 12).Value = item["StockValue"].ToString();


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
