using ClosedXML.Excel;
using SCBR.Models.StockBalancing;
using SCBR.Models;
using System.Runtime.InteropServices;

namespace SCBR.Services
{
    public class StockBalancingService
    {
        public async Task<byte[]> StockBalancingGetUIDownload(List<StockBalancingDownload> StockBalancingDownload)
        {
            byte[]? result = null;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ShrinkageTarget");

                    worksheet.Cell(1, 1).Value = "Document No";
                    worksheet.Cell(1, 2).Value = "Repsys Date";
                    worksheet.Cell(1, 3).Value = "From Site Id";
                    worksheet.Cell(1, 4).Value = "From Site Name";
                    worksheet.Cell(1, 5).Value = "To Site Id";
                    worksheet.Cell(1, 6).Value = "To Site Name";
                    worksheet.Cell(1, 7).Value = "Category Code";
                    worksheet.Cell(1, 8).Value = "Category Name";
                    worksheet.Cell(1, 9).Value = "TR No";
                    worksheet.Cell(1, 10).Value = "Status";
                    worksheet.Cell(1, 11).Value = "Item No";
                    worksheet.Cell(1, 12).Value = "Item Name";
                    worksheet.Cell(1, 13).Value = "Qty";
                    worksheet.Cell(1, 14).Value = "UOM";

                    foreach (var dataRow in StockBalancingDownload)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.DocumentNo;
                        worksheet.Cell(row, 2).Value = dataRow.RepsysDate;
                        worksheet.Cell(row, 3).Value = dataRow.FromSiteId;
                        worksheet.Cell(row, 4).Value = dataRow.FromSiteName;
                        worksheet.Cell(row, 5).Value = dataRow.ToSiteId;
                        worksheet.Cell(row, 6).Value = dataRow.ToSiteName;
                        worksheet.Cell(row, 7).Value = dataRow.CategoryCode;
                        worksheet.Cell(row, 8).Value = dataRow.CategoryName;
                        worksheet.Cell(row, 9).Value = dataRow.TRNo;
                        worksheet.Cell(row, 10).Value = dataRow.Status;
                        worksheet.Cell(row, 11).Value = dataRow.ItemNo;
                        worksheet.Cell(row, 12).Value = dataRow.ItemName;
                        worksheet.Cell(row, 13).Value = dataRow.Qty;
                        worksheet.Cell(row, 14).Value = dataRow.UOM;

                        row++;
                    }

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

        public async Task<byte[]> StockBalancingGetUIDownloadMasterItem(List<StockBalancingMasterItem> StockBalancingMasterItem)
        {
            byte[]? result = null;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ShrinkageTarget");

                    worksheet.Cell(1, 1).Value = "Item No";
                    worksheet.Cell(1, 2).Value = "Item Name";
                    worksheet.Cell(1, 3).Value = "UOM";

                    foreach (var dataRow in StockBalancingMasterItem)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.ItemNo;
                        worksheet.Cell(row, 2).Value = dataRow.ItemName;
                        worksheet.Cell(row, 3).Value = dataRow.UOM;

                        row++;
                    }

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
