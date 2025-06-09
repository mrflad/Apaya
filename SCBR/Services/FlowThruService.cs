using ClosedXML.Excel;
using SCBR.Models.FlowThru;
using SCBR.Models.StockBalancing;

namespace SCBR.Services
{
    public class FlowThruService
    {
        public byte[] ExportFlowThruDownloadAll(List<ModelFlowThruDownloadAll> data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("CrossDock Data");

                    worksheet.Cell(row, 1).Value = "Document No";
                    worksheet.Cell(row, 2).Value = "Vendor No";
                    worksheet.Cell(row, 3).Value = "Category Name";
                    worksheet.Cell(row, 4).Value = "Repsys Date";
                    worksheet.Cell(row, 5).Value = "PO Status";
                    worksheet.Cell(row, 6).Value = "PO Item";
                    worksheet.Cell(row, 7).Value = "PO Quantity";
                    worksheet.Cell(row, 8).Value = "From Site Id Store";
                    worksheet.Cell(row, 9).Value = "From Site Name Store";
                    worksheet.Cell(row, 10).Value = "To Site Id Store";
                    worksheet.Cell(row, 11).Value = "To Site Name Store";
                    worksheet.Cell(row, 12).Value = "Store Status";
                    worksheet.Cell(row, 13).Value = "Store Item";
                    worksheet.Cell(row, 14).Value = "Store Quantity";
                    worksheet.Cell(row, 15).Value = "TR Document No Store";
                    worksheet.Cell(row, 16).Value = "TR No Nav Store";
                    worksheet.Cell(row, 17).Value = "TR Status Store";
                    worksheet.Cell(row, 18).Value = "TR Item Store";
                    worksheet.Cell(row, 19).Value = "TR Quantity Store";
                    worksheet.Cell(row, 20).Value = "From Site Id DC";
                    worksheet.Cell(row, 21).Value = "From Site Name DC";
                    worksheet.Cell(row, 22).Value = "To Site Id DC";
                    worksheet.Cell(row, 23).Value = "To Site Name DC";
                    worksheet.Cell(row, 24).Value = "DC Status";
                    worksheet.Cell(row, 25).Value = "DC Item";
                    worksheet.Cell(row, 26).Value = "DC Quantity";
                    worksheet.Cell(row, 27).Value = "TR Document No DC";
                    worksheet.Cell(row, 28).Value = "TR No Nav DC";
                    worksheet.Cell(row, 29).Value = "TR Status DC";
                    worksheet.Cell(row, 30).Value = "TR Item DC";
                    worksheet.Cell(row, 31).Value = "TR Quantity DC";

                    foreach (var item in data)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item.DocumentNo;
                        worksheet.Cell(row, 2).Value = item.VendorNo;
                        worksheet.Cell(row, 3).Value = item.CategoryName;
                        worksheet.Cell(row, 4).Value = item.RepsysDate != DateTime.MinValue ? item.RepsysDate.ToString("yyyy-MM-dd") : "";
                        worksheet.Cell(row, 5).Value = item.POStatus;
                        worksheet.Cell(row, 6).Value = item.POItem;
                        worksheet.Cell(row, 7).Value = item.POQuantity;
                        worksheet.Cell(row, 8).Value = item.FromSiteId_Store;
                        worksheet.Cell(row, 9).Value = item.FromSiteName_Store;
                        worksheet.Cell(row, 10).Value = item.ToSiteId_Store;
                        worksheet.Cell(row, 11).Value = item.ToSiteName_Store;
                        worksheet.Cell(row, 12).Value = item.StoreStatus;
                        worksheet.Cell(row, 13).Value = item.StoreItem;
                        worksheet.Cell(row, 14).Value = item.StoreQuantity;
                        worksheet.Cell(row, 15).Value = item.TRDocumentNo_Store;
                        worksheet.Cell(row, 16).Value = item.TRNoNav_Store;
                        worksheet.Cell(row, 17).Value = item.TRStatus_Store;
                        worksheet.Cell(row, 18).Value = item.TRItem_Store;
                        worksheet.Cell(row, 19).Value = item.TRQuantity_Store;
                        worksheet.Cell(row, 20).Value = item.FromSiteId_DC;
                        worksheet.Cell(row, 21).Value = item.FromSiteName_DC;
                        worksheet.Cell(row, 22).Value = item.ToSiteId_DC;
                        worksheet.Cell(row, 23).Value = item.ToSiteName_DC;
                        worksheet.Cell(row, 24).Value = item.DCStatus;
                        worksheet.Cell(row, 25).Value = item.DCItem;
                        worksheet.Cell(row, 26).Value = item.DCQuantity;
                        worksheet.Cell(row, 27).Value = item.TRDocumentNo_DC;
                        worksheet.Cell(row, 28).Value = item.TRNoNav_DC;
                        worksheet.Cell(row, 29).Value = item.TRStatus_DC;
                        worksheet.Cell(row, 30).Value = item.TRItem_DC;
                        worksheet.Cell(row, 31).Value = item.TRQuantity_DC;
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

        public byte[] ExportFlowThruDownloadAll_ItemDetail(List<ModelFlowThruDownloadAll_ItemDetail> data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("FlowThru Data");


                    worksheet.Cell(row, 1).Value = "Document No";
                    worksheet.Cell(row, 2).Value = "From Site Id";
                    worksheet.Cell(row, 3).Value = "From Site Name";
                    worksheet.Cell(row, 4).Value = "To Site Id";
                    worksheet.Cell(row, 5).Value = "To Site Name";
                    worksheet.Cell(row, 6).Value = "Item No";
                    worksheet.Cell(row, 7).Value = "Unit of Measure Code";
                    worksheet.Cell(row, 8).Value = "Quantity";
                    worksheet.Cell(row, 9).Value = "Type";


                    foreach (var item in data)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item.DocumentNo;
                        worksheet.Cell(row, 2).Value = item.FromSiteId;
                        worksheet.Cell(row, 3).Value = item.FromSiteName;
                        worksheet.Cell(row, 4).Value = item.ToSiteId;
                        worksheet.Cell(row, 5).Value = item.ToSiteName;
                        worksheet.Cell(row, 6).Value = item.ItemNo;
                        worksheet.Cell(row, 7).Value = item.UnitofMeasureCode;
                        worksheet.Cell(row, 8).Value = item.Quantity;
                        worksheet.Cell(row, 9).Value = item.Type;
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
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
            return result;
        }

        public byte[] ExportFlowThruMasterItem(List<ModelFlowThruMasterSupplier> data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("CrossDock Data");

                    worksheet.Cell(row, 1).Value = "Site Master";
                    worksheet.Cell(row, 2).Value = "Vendor No";
                    worksheet.Cell(row, 3).Value = "Id Category";
                    worksheet.Cell(row, 4).Value = "Item No";
                    worksheet.Cell(row, 5).Value = "Unit of Measure Code";
                  

                    foreach (var item in data)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item.SiteMaster;
                        worksheet.Cell(row, 2).Value = item.VendorNo;
                        worksheet.Cell(row, 3).Value = item.IdCategory;
                        worksheet.Cell(row, 4).Value = item.ItemNo;
                        worksheet.Cell(row, 5).Value = item.UnitofMeasureCode;                   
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

        public byte[] ExportFlowThruTemplateUpload()
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("CrossDock Data");

                    worksheet.Cell(row, 1).Value = "Site Master";
                    worksheet.Cell(row, 2).Value = "Vendor No";
                    worksheet.Cell(row, 3).Value = "Id Category";
                    worksheet.Cell(row, 4).Value = "Item No";
                    worksheet.Cell(row, 5).Value = "Unit of Measure Code";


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
