using System.Drawing.Imaging;
using System.Drawing;
using ClosedXML.Excel;
using SCBR.Models.ImportTracking;
using SCBR.Models;
using System.Data;

namespace SCBR.Services
{
    public class ImportTrackingService
    {
        public string getDateFolder()
        {
            string datePath = DateTime.Now.ToString(@"yyyy\\MM\\dd");

            return datePath;
        }

        public void SaveFile(string path, byte[] content, string filename)
        {
            try
            {
                string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                string fullFolderPath = Path.Combine(path, datePath);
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

        public async Task<byte[]> QuotationNonCeramic(ImportPIDataV2 Data, HttpClient _http)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 15;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Quotation");

                    worksheet.Cell(2, 2).Value = Data.ImportPIHeader.VendorName;
                    worksheet.Cell(2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(2, 2).Style.Font.FontSize = 16;
                    var rangeVendor = worksheet.Range(2, 2, 2, 14);
                    rangeVendor.Merge();
                    var headerRow2 = worksheet.Row(2);
                    headerRow2.Style.Font.Bold = true;

                    worksheet.Cell(3, 2).Value = " : " + "";
                    worksheet.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeAddress = worksheet.Range(3, 2, 3, 14);
                    rangeAddress.Merge();

                    worksheet.Cell(4, 2).Value = " : " + "";
                    worksheet.Cell(4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTel = worksheet.Range(4, 2, 4, 14);
                    rangeTel.Merge();

                    worksheet.Cell(5, 2).Value = "Proforma Invoice";
                    worksheet.Cell(5, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(5, 2).Style.Font.FontSize = 14;
                    var rangeProforma = worksheet.Range(5, 2, 5, 14);
                    rangeProforma.Merge();


                    worksheet.Cell(7, 2).Value = "To:";
                    worksheet.Cell(7, 3).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeTo = worksheet.Range(7, 3, 7, 4);
                    rangeTo.Merge();

                    worksheet.Cell(8, 2).Value = "Address:";
                    worksheet.Cell(8, 3).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeAddress1 = worksheet.Range(8, 3, 8, 4);
                    rangeAddress1.Merge();

                    worksheet.Cell(9, 3).Value = "Desa Curug Sangereng Kec.Kelapa Dua";
                    var rangeAddress2 = worksheet.Range(9, 3, 9, 4);
                    rangeAddress2.Merge();

                    worksheet.Cell(10, 3).Value = "Kab Tangerang. Indonesia";
                    var rangeAddress3 = worksheet.Range(10, 3, 10, 4);
                    rangeAddress3.Merge();

                    worksheet.Cell(11, 2).Value = "No Telp:";
                    worksheet.Cell(11, 3).Value = "021-54204999";
                    var rangeTelp = worksheet.Range(11, 3, 11, 4);
                    rangeTelp.Merge();

                    worksheet.Cell(12, 2).Value = "Id System:";
                    worksheet.Cell(12, 3).Value = Data.ImportPIHeader.IdCode;
                    var rangeIdCode = worksheet.Range(12, 3, 12, 4);
                    rangeIdCode.Merge();


                    worksheet.Cell(7, 12).Value = "PI No:";
                    var rangePINo = worksheet.Range(7, 13, 7, 14);
                    rangePINo.Merge();

                    worksheet.Cell(8, 12).Value = "PI Date:";
                    var rangePIDate = worksheet.Range(8, 13, 8, 14);
                    rangePIDate.Merge();

                    worksheet.Cell(9, 12).Value = "Telp:";
                    var rangeSellerTelp = worksheet.Range(9, 13, 9, 14);
                    rangeSellerTelp.Merge();

                    worksheet.Cell(10, 12).Value = "Sales Person:";
                    var rangeSales = worksheet.Range(10, 13, 10, 14);
                    rangeSales.Merge();


                    worksheet.Cell(14, 2).Value = "No";
                    worksheet.Cell(14, 3).Value = "Id Item";
                    worksheet.Cell(14, 4).Value = "Item Name";
                    worksheet.Cell(14, 5).Value = "Quantity";
                    worksheet.Cell(14, 6).Value = "Unit Price";
                    worksheet.Cell(14, 7).Value = "UOM";
                    worksheet.Cell(14, 8).Value = "Box";
                    worksheet.Cell(14, 9).Value = "Net Weight";
                    worksheet.Cell(14, 10).Value = "Gross Weight";
                    worksheet.Cell(14, 11).Value = "Total Net Weight";
                    worksheet.Cell(14, 12).Value = "Total Gross Weight";
                    worksheet.Cell(14, 13).Value = "Total Amount";
                    worksheet.Cell(14, 14).Value = "HS Code";
                    var rangeCenter = worksheet.Range(14, 2, 14, 14);
                    rangeCenter.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var headerRow = worksheet.Row(14);
                    headerRow.Style.Font.Bold = true;

                    foreach (ImportPIDetailV2 dataRow in Data.ImportPIDetail)
                    {
                        worksheet.Cell(row, 2).Value = inttmp;
                        worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        worksheet.Cell(row, 3).Value = dataRow.IdItem.ToString();
                        worksheet.Cell(row, 4).Value = dataRow.ItemName.ToString();
                        worksheet.Cell(row, 5).Value = dataRow.Qty;
                        worksheet.Cell(row, 7).Value = dataRow.UOM;
                        worksheet.Cell(row, 14).Value = dataRow.HSCode;

                        row++;
                        inttmp++;
                    }


                    worksheet.Cell(row, 2).Value = "Total";
                    var rangeTotal = worksheet.Range(row, 2, row, 4);
                    rangeTotal.Merge();
                    rangeTotal.Style.Font.Bold = true;
                    rangeTotal.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTotal2 = worksheet.Range(row, 6, row, 8);
                    rangeTotal2.Merge();
                    int rowTotal = row;



                    row++;
                    worksheet.Cell(row, 2).Value = "Freight Cost";
                    var rangeInsurance = worksheet.Range(row, 2, row, 4);
                    rangeInsurance.Merge();
                    rangeInsurance.Style.Font.Bold = true;
                    rangeInsurance.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeInsurance2 = worksheet.Range(row, 5, row, 12);
                    rangeInsurance2.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Insurance Cost";
                    var rangeFreight = worksheet.Range(row, 2, row, 4);
                    rangeFreight.Merge();
                    rangeFreight.Style.Font.Bold = true;
                    rangeFreight.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeFreight2 = worksheet.Range(row, 5, row, 12);
                    rangeFreight2.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow1 = worksheet.Range(row, 2, row, 4);
                    rangeRow1.Merge();
                    rangeRow1.Style.Font.Bold = true;
                    rangeRow1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow1Merge = worksheet.Range(row, 5, row, 12);
                    rangeRow1Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow2 = worksheet.Range(row, 2, row, 4);
                    rangeRow2.Merge();
                    rangeRow2.Style.Font.Bold = true;
                    rangeRow2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow2Merge = worksheet.Range(row, 5, row, 12);
                    rangeRow2Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow3 = worksheet.Range(row, 2, row, 4);
                    rangeRow3.Merge();
                    rangeRow3.Style.Font.Bold = true;
                    rangeRow3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow3Merge = worksheet.Range(row, 5, row, 12);
                    rangeRow3Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Grand Total";
                    var rangeGrand = worksheet.Range(row, 2, row, 4);
                    rangeGrand.Merge();
                    rangeGrand.Style.Font.Bold = true;
                    rangeGrand.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeGrand2 = worksheet.Range(row, 5, row, 12);
                    rangeGrand2.Merge();

                    var MergeHScode = worksheet.Range(rowTotal, 14, row, 14);
                    MergeHScode.Merge();


                    var range = worksheet.Range(14, 2, row, 14);
                    range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Remarks :";

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Incoterm:";
                    //IXLRange data = await SetIncoterm(_http, workbook);
                    //worksheet.Cell(row, 4).SetDataValidation().List(data);
                    var rangeIncoterm = worksheet.Range(row, 4, row, 5);
                    rangeIncoterm.Merge();


                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Port Of Loading:";
                    //IXLRange dataLoading = await SetLoading(_http, workbook);
                    //worksheet.Cell(row, 4).SetDataValidation().List(dataLoading);
                    var rangePort = worksheet.Range(row, 4, row, 5);
                    rangePort.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Term Of Payment:";
                    //IXLRange dataTOP = await SetTOP(_http, workbook);
                    //worksheet.Cell(row, 4).SetDataValidation().List(dataTOP);
                    var rangeTerm = worksheet.Range(row, 4, row, 5);
                    rangeTerm.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Destination:";
                    //IXLRange dataDestination = await SetDestination(_http, workbook);
                    //worksheet.Cell(row, 4).SetDataValidation().List(dataDestination);
                    var rangeDestination = worksheet.Range(row, 4, row, 5);
                    rangeDestination.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Total Party:";
                    var rangeParty = worksheet.Range(row, 4, row, 5);
                    rangeParty.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Delivery Time:";
                    var rangeDelivery = worksheet.Range(row, 4, row, 5);
                    rangeDelivery.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Partial Shipment:";
                    worksheet.Cell(row, 4).Value = "NOT ALLOWED";
                    var rangePartial = worksheet.Range(row, 4, row, 5);
                    rangePartial.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 8;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Transhipment:";
                    worksheet.Cell(row, 4).Value = "ALLOWED";
                    var rangeTranshipment = worksheet.Range(row, 4, row, 5);
                    rangeTranshipment.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 9;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Brand Marks:";
                    var rangeBrand = worksheet.Range(row, 4, row, 5);
                    rangeBrand.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 10;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "EBS and CIC cost:";
                    //IXLRange dataEBSCIC = await SetEBSCIC(_http, workbook);
                    //worksheet.Cell(row, 4).SetDataValidation().List(dataEBSCIC);
                    var rangeEBS = worksheet.Range(row, 4, row, 5);
                    rangeEBS.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 11;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Consignee:";
                    worksheet.Cell(row, 4).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeConsignee1 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee1.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeConsignee2 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee2.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Desa Curug Sangereng Kec. Kelapa Dua";
                    var rangeConsignee3 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee3.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Kab. Tangerang. INDONESIA";
                    var rangeConsignee4 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee4.Merge();

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Seller's Bank Information :";
                    var rangeSeller = worksheet.Range(row, 2, row, 3);
                    rangeSeller.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Beneficiary:";
                    var rangeBeneficiary = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiary.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Address:";
                    var rangeBeneficiaryAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank:";
                    var rangeBeneficiaryBank = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBank.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank Address:";
                    var rangeBeneficiaryBankAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBankAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bill To:";
                    var rangeBeneficiaryBILLTO = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBILLTO.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Account No:";
                    var rangeBeneficiaryAccount = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAccount.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Swift Code:";
                    var rangeBeneficiarySwift = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiarySwift.Merge();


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

        public async Task<byte[]> ImportPIExport(List<ImportPIExportV2> Data)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Import Data");

                    worksheet.Cell(1, 1).Value = "Id Code";
                    worksheet.Cell(1, 2).Value = "Site Name";
                    worksheet.Cell(1, 3).Value = "Vendor Name";
                    worksheet.Cell(1, 4).Value = "Plan ETA";
                    worksheet.Cell(1, 5).Value = "Status Name";
                    worksheet.Cell(1, 6).Value = "Invoice Number";
                    worksheet.Cell(1, 7).Value = "Invoice Date";
                    worksheet.Cell(1, 8).Value = "Incoterm";
                    worksheet.Cell(1, 9).Value = "Size Container";
                    worksheet.Cell(1, 10).Value = "Total Container";
                    worksheet.Cell(1, 11).Value = "Type Container";
                    worksheet.Cell(1, 12).Value = "EBSCIC";
                    worksheet.Cell(1, 13).Value = "Delivery Time";
                    worksheet.Cell(1, 14).Value = "Term Of Payment";
                    worksheet.Cell(1, 15).Value = "Port Of Loading";
                    worksheet.Cell(1, 16).Value = "Destination";
                    worksheet.Cell(1, 17).Value = "ETD";
                    worksheet.Cell(1, 18).Value = "ETA";
                    worksheet.Cell(1, 19).Value = "DP";
                    worksheet.Cell(1, 20).Value = "Payment";
                    worksheet.Cell(1, 21).Value = "StartDate";
                    worksheet.Cell(1, 22).Value = "LastDate";
                    worksheet.Cell(1, 23).Value = "TotalDays";


                    foreach (ImportPIExportV2 dataRow in Data)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.IdCode;
                        worksheet.Cell(row, 2).Value = dataRow.SiteName;
                        worksheet.Cell(row, 3).Value = dataRow.VendorName;
                        worksheet.Cell(row, 4).Value = dataRow.PlanETA;
                        worksheet.Cell(row, 5).Value = dataRow.StatusName;
                        worksheet.Cell(row, 6).Value = dataRow.InvoiceNumber;

                        worksheet.Cell(row, 7).Value = dataRow.InvoiceDate;
                        worksheet.Cell(row, 8).Value = dataRow.Incoterm;
                        worksheet.Cell(row, 9).Value = dataRow.SizeContainer.ToString();
                        worksheet.Cell(row, 10).Value = dataRow.TotalContainer.ToString();
                        worksheet.Cell(row, 11).Value = dataRow.ContainerType;
                        worksheet.Cell(row, 12).Value = dataRow.EBSCIC;

                        worksheet.Cell(row, 13).Value = dataRow.DeliveryTime;
                        worksheet.Cell(row, 14).Value = dataRow.TermOfPayment;
                        worksheet.Cell(row, 15).Value = dataRow.PortOfLoading;
                        worksheet.Cell(row, 16).Value = dataRow.Destination;
                        worksheet.Cell(row, 17).Value = dataRow.ETD.ToString();
                        worksheet.Cell(row, 18).Value = dataRow.ETA.ToString();

                        worksheet.Cell(row, 19).Value = dataRow.DP.ToString();
                        worksheet.Cell(row, 20).Value = dataRow.Payment.ToString();
                        worksheet.Cell(row, 21).Value = dataRow.StartDate.ToString();
                        worksheet.Cell(row, 22).Value = dataRow.LastDate.ToString();
                        worksheet.Cell(row, 23).Value = dataRow.TotalDays.ToString();

                        row++;
                        inttmp++;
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

        public async Task<byte[]> ImportPIExportCost(List<ImportPIExportCostV2> Data)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Import Data");

                    worksheet.Cell(1, 1).Value = "Id Code";
                    worksheet.Cell(1, 2).Value = "Site Name";
                    worksheet.Cell(1, 3).Value = "Vendor Name";
                    worksheet.Cell(1, 4).Value = "Category Name";
                    worksheet.Cell(1, 5).Value = "Master Brand";
                    worksheet.Cell(1, 6).Value = "Category Name Master Brand";
                    worksheet.Cell(1, 7).Value = "Currency";
                    worksheet.Cell(1, 8).Value = "Invoice Number";
                    worksheet.Cell(1, 9).Value = "Invoice Amount";
                    worksheet.Cell(1, 10).Value = "OtherPICost";
                    worksheet.Cell(1, 11).Value = "Incoterm";
                    worksheet.Cell(1, 12).Value = "Size Container";
                    worksheet.Cell(1, 13).Value = "Total Container";
                    worksheet.Cell(1, 14).Value = "Type Container";
                    worksheet.Cell(1, 15).Value = "EBSCIC";
                    worksheet.Cell(1, 16).Value = "Delivery Time";
                    worksheet.Cell(1, 17).Value = "Term Of Payment";
                    worksheet.Cell(1, 18).Value = "Port Of Loading";
                    worksheet.Cell(1, 19).Value = "Destination";



                    foreach (ImportPIExportCostV2 dataRow in Data)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.IdCode;
                        worksheet.Cell(row, 2).Value = dataRow.SiteName;
                        worksheet.Cell(row, 3).Value = dataRow.VendorName;
                        worksheet.Cell(row, 4).Value = dataRow.CategoryName;
                        worksheet.Cell(row, 5).Value = dataRow.MasterBrand;
                        worksheet.Cell(row, 6).Value = dataRow.CategoryNameMasterBrand;

                        worksheet.Cell(row, 7).Value = dataRow.Currency;
                        worksheet.Cell(row, 8).Value = dataRow.InvoiceNumber;
                        worksheet.Cell(row, 9).Value = dataRow.InvoiceAmount;
                        worksheet.Cell(row, 10).Value = dataRow.OtherPICost;
                        worksheet.Cell(row, 11).Value = dataRow.Incoterm;
                        worksheet.Cell(row, 12).Value = dataRow.SizeContainer.ToString();
                        worksheet.Cell(row, 13).Value = dataRow.TotalContainer.ToString();
                        worksheet.Cell(row, 14).Value = dataRow.ContainerType;
                        worksheet.Cell(row, 15).Value = dataRow.EBSCIC;

                        worksheet.Cell(row, 16).Value = dataRow.DeliveryTime;
                        worksheet.Cell(row, 17).Value = dataRow.TermOfPayment;
                        worksheet.Cell(row, 18).Value = dataRow.PortOfLoading;
                        worksheet.Cell(row, 19).Value = dataRow.Destination;

                        row++;
                        inttmp++;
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

        public async Task<byte[]> ImportPIExportOutstanding(List<ImportPIExportOutstandingV2> Data)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Import Outstanding");

                    worksheet.Cell(1, 1).Value = "Id Code";
                    worksheet.Cell(1, 2).Value = "Id Vendor";
                    worksheet.Cell(1, 3).Value = "Vendor Name";
                    worksheet.Cell(1, 4).Value = "Id Site";
                    worksheet.Cell(1, 5).Value = "Site Name";
                    worksheet.Cell(1, 6).Value = "Status Name";
                    worksheet.Cell(1, 7).Value = "Plan ETA";
                    worksheet.Cell(1, 8).Value = "Category Name";
                    worksheet.Cell(1, 9).Value = "Item Master Brand";
                    worksheet.Cell(1, 10).Value = "Id Item";
                    worksheet.Cell(1, 11).Value = "Item Name";
                    worksheet.Cell(1, 12).Value = "UOM";
                    worksheet.Cell(1, 13).Value = "Qty";

                    foreach (ImportPIExportOutstandingV2 dataRow in Data)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.IdCode;
                        worksheet.Cell(row, 2).Value = dataRow.IdVendor;
                        worksheet.Cell(row, 3).Value = dataRow.VendorName;
                        worksheet.Cell(row, 4).Value = dataRow.IdSite;
                        worksheet.Cell(row, 5).Value = dataRow.SiteName;
                        worksheet.Cell(row, 6).Value = dataRow.StatusName;

                        worksheet.Cell(row, 7).Value = dataRow.PlanETA;
                        worksheet.Cell(row, 8).Value = dataRow.CategoryName;
                        worksheet.Cell(row, 9).Value = dataRow.ItemMasterBrand;
                        worksheet.Cell(row, 10).Value = dataRow.IdItem;
                        worksheet.Cell(row, 11).Value = dataRow.ItemName;
                        worksheet.Cell(row, 12).Value = dataRow.UOM;
                        worksheet.Cell(row, 13).Value = dataRow.Qty;

                        row++;
                        inttmp++;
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

        private async Task<IXLRange> SetIncoterm(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterIncoTerm");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterIncoTerm");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetDestination(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterDestination");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterDestination");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetEBSCIC(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterEBSCIC");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterEBSCIC");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetLoading(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterLoading");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterLoading");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetShipment(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterShipment");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterShipment");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetTOP(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterTOP");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterTOP");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        public async Task<byte[]> GetDataImportProgress(DataTable data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Import Progress");




                    worksheet.Cell(row, 1).Value = "Category";
                    worksheet.Cell(row, 2).Value = "Id Code";
                    worksheet.Cell(row, 3).Value = "Site Name";
                    worksheet.Cell(row, 4).Value = "Vendor Name";
                    worksheet.Cell(row, 5).Value = "Plan ETA";
                    worksheet.Cell(row, 6).Value = "Id Status";
                    worksheet.Cell(row, 7).Value = "Status Name";
                    worksheet.Cell(row, 8).Value = "Invoice Number";
                    worksheet.Cell(row, 9).Value = "Invoice Date";
                    worksheet.Cell(row, 10).Value = "Incoterm";
                    worksheet.Cell(row, 11).Value = "Size Container";
                    worksheet.Cell(row, 12).Value = "Total Container";
                    worksheet.Cell(row, 13).Value = "Container Type";
                    worksheet.Cell(row, 14).Value = "EBSCIC";
                    worksheet.Cell(row, 15).Value = "Delivery Time";
                    worksheet.Cell(row, 16).Value = "Term Of Payment";
                    worksheet.Cell(row, 17).Value = "Port Of Loading";
                    worksheet.Cell(row, 18).Value = "Destination";
                    worksheet.Cell(row, 19).Value = "Id Item";
                    worksheet.Cell(row, 20).Value = "Item Name";
                    worksheet.Cell(row, 21).Value = "Qty";
                    worksheet.Cell(row, 22).Value = "Unit Price";
                    worksheet.Cell(row, 23).Value = "ETD";
                    worksheet.Cell(row, 24).Value = "ETA";

                    worksheet.Cell(row, 25).Value = "DP";
                    worksheet.Cell(row, 26).Value = "Payment";
                    worksheet.Cell(row, 27).Value = "StartDate";
                    worksheet.Cell(row, 28).Value = "LastDate";
                    worksheet.Cell(row, 29).Value = "TotalDays";






                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["CategoryName"].ToString();
                        worksheet.Cell(row, 2).Value = item["IdCode"].ToString();
                        worksheet.Cell(row, 3).Value = item["SiteName"].ToString();
                        worksheet.Cell(row, 4).Value = item["VendorName"].ToString();
                        worksheet.Cell(row, 5).Value = item["PlanETA"].ToString();
                        worksheet.Cell(row, 6).Value = item["IdStatus"].ToString();
                        worksheet.Cell(row, 7).Value = item["StatusName"].ToString();
                        worksheet.Cell(row, 8).Value = item["InvoiceNumber"].ToString();
                        worksheet.Cell(row, 9).Value = item["InvoiceDate"].ToString();
                        worksheet.Cell(row, 10).Value = item["Incoterm"].ToString();
                        worksheet.Cell(row, 11).Value = item["SizeContainer"].ToString();
                        worksheet.Cell(row, 12).Value = int.TryParse(item["TotalContainer"]?.ToString(), out int val) ? val : 0;
                        worksheet.Cell(row, 13).Value = item["ContainerType"].ToString();
                        worksheet.Cell(row, 14).Value = item["EBSCIC"].ToString();
                        worksheet.Cell(row, 15).Value = item["DeliveryTime"].ToString();
                        worksheet.Cell(row, 16).Value = item["TermOfPayment"].ToString();
                        worksheet.Cell(row, 17).Value = item["PortOfLoading"].ToString();
                        worksheet.Cell(row, 18).Value = item["Destination"].ToString();
                        worksheet.Cell(row, 19).Value = item["IdItem"].ToString();
                        worksheet.Cell(row, 20).Value = item["ItemName"].ToString();
                        worksheet.Cell(row, 21).Value = decimal.TryParse(item["Qty"]?.ToString(), out decimal val3) ? val3 : 0;
                        worksheet.Cell(row, 22).Value = decimal.TryParse(item["UnitPrice"]?.ToString(), out decimal val4) ? val4 : 0;
                        worksheet.Cell(row, 23).Value = item["ETD"].ToString();
                        worksheet.Cell(row, 24).Value = item["ETA"].ToString();

                        worksheet.Cell(row, 25).Value = item["DP"].ToString();
                        worksheet.Cell(row, 26).Value = item["Payment"].ToString();
                        worksheet.Cell(row, 27).Value = item["StartDate"].ToString();
                        worksheet.Cell(row, 28).Value = item["LastDate"].ToString();
                        worksheet.Cell(row, 29).Value = int.TryParse(item["TotalDays"]?.ToString(), out int val2) ? val2 : 0;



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
