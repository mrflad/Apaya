using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.Stream;
using SCDA.Models.ImportTracking;
using System.Reflection;

namespace SCDA.Services
{
    public class ImportTrackingService
    {
        private static object _lockObject = new object();


        #region Insert

        internal bool InsertImportHeader(QueryModel<ImportDataV2> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportHeader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@FileName", data.Data.ImportFile.FileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.ImportFile.FileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.ImportFile.FilePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.ImportFile.Extension);
                        command.Parameters.AddWithValue("@Size", data.Data.ImportFile.Size);
                        command.Parameters.AddWithValue("@IdVendor", data.Data.ImportHeader.IdVendor);
                        command.Parameters.AddWithValue("@VendorName", data.Data.ImportHeader.VendorName);
                        command.Parameters.AddWithValue("@IdSite", data.Data.ImportHeader.IdSite);
                        command.Parameters.AddWithValue("@SiteName", data.Data.ImportHeader.SiteName);
                        command.Parameters.AddWithValue("@PlanETA", data.Data.ImportHeader.PlanETA);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportPIHeader(QueryModel<ImportPIDataV2> data, DataTable ImportPIDetail, DataTable DataContainer, DataTable DataPOHeader, DataTable DataPODetail, DataTable DataPOSourceOtherInformation, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        //command.Connection = con;
                        //command.CommandType = CommandType.StoredProcedure;
                        //command.CommandText = "[ImportTracking].[InsertImportPIHeader]";
                        //command.CommandTimeout = 1000;

                        //command.Parameters.Clear();
                        //command.Parameters.AddWithValue("@Data", ImportPIDetail);
                        //command.Parameters.AddWithValue("@DataContainer", DataContainer);
                        //command.Parameters.AddWithValue("@DataPOHeader", DataPOHeader);
                        //command.Parameters.AddWithValue("@DataPODetail", DataPODetail);
                        //command.Parameters.AddWithValue("@DataPOSourceOtherInformation", DataPOSourceOtherInformation);

                        //command.Parameters.AddWithValue("@FileName", data.Data.ImportPIHeaderFile.FileName);
                        //command.Parameters.AddWithValue("@FileType", data.Data.ImportPIHeaderFile.FileType);
                        //command.Parameters.AddWithValue("@FilePath", data.Data.ImportPIHeaderFile.FilePath);
                        //command.Parameters.AddWithValue("@Extension", data.Data.ImportPIHeaderFile.Extension);
                        //command.Parameters.AddWithValue("@Size", data.Data.ImportPIHeaderFile.Size);


                        //command.Parameters.AddWithValue("@IdImportHeader", data.Data.ImportPIHeader.IdImportHeader);
                        //command.Parameters.AddWithValue("@Type", data.Data.ImportPIHeader.Type);
                        //command.Parameters.AddWithValue("@IdCurrency", data.Data.ImportPIHeader.IdCurrency);
                        //command.Parameters.AddWithValue("@InvoiceNumber", data.Data.ImportPIHeader.InvoiceNumber);
                        //command.Parameters.AddWithValue("@InvoiceDate", data.Data.ImportPIHeader.InvoiceDate);
                        //command.Parameters.AddWithValue("@SellerTelp", data.Data.ImportPIHeader.SellerTelp);
                        //command.Parameters.AddWithValue("@SellerSalesPerson", data.Data.ImportPIHeader.SellerSalesPerson);
                        //command.Parameters.AddWithValue("@FreightCost", data.Data.ImportPIHeader.FreightCost);
                        //command.Parameters.AddWithValue("@ExtraFreightCost", data.Data.ImportPIHeader.ExtraFreightCost);
                        //command.Parameters.AddWithValue("@TotalBoxes", data.Data.ImportPIHeader.TotalBoxes);
                        //command.Parameters.AddWithValue("@TotalNetWeight", data.Data.ImportPIHeader.TotalNetWeight);
                        //command.Parameters.AddWithValue("@TotalGrossWeight", data.Data.ImportPIHeader.TotalGrossWeight);
                        //command.Parameters.AddWithValue("@TotalPcs", data.Data.ImportPIHeader.TotalPcs);
                        //command.Parameters.AddWithValue("@TotalSqm", data.Data.ImportPIHeader.TotalSqm);
                        //command.Parameters.AddWithValue("@TotalAmount", data.Data.ImportPIHeader.TotalAmount);
                        //command.Parameters.AddWithValue("@RowMD1", data.Data.ImportPIHeader.RowMD1);
                        //command.Parameters.AddWithValue("@RowMD1Value", data.Data.ImportPIHeader.RowMD1Value);
                        //command.Parameters.AddWithValue("@RowMD2", data.Data.ImportPIHeader.RowMD2);
                        //command.Parameters.AddWithValue("@RowMD2Value", data.Data.ImportPIHeader.RowMD2Value);
                        //command.Parameters.AddWithValue("@RowMD3", data.Data.ImportPIHeader.RowMD3);
                        //command.Parameters.AddWithValue("@RowMD3Value", data.Data.ImportPIHeader.RowMD3Value);
                        //command.Parameters.AddWithValue("@GrandTotal", data.Data.ImportPIHeader.GrandTotal);

                        //command.Parameters.AddWithValue("@Incoterm", data.Data.ImportPIRemarks.Incoterm);
                        //command.Parameters.AddWithValue("@PortOfLoading", data.Data.ImportPIRemarks.PortOfLoading);
                        //command.Parameters.AddWithValue("@TOP", data.Data.ImportPIRemarks.TermOfPayment);
                        //command.Parameters.AddWithValue("@Destination", data.Data.ImportPIRemarks.Destination);
                        //command.Parameters.AddWithValue("@DeliveryTime", data.Data.ImportPIRemarks.DeliveryTime);
                        //command.Parameters.AddWithValue("@PartialShipment", data.Data.ImportPIRemarks.PartialShipment);
                        //command.Parameters.AddWithValue("@Transhipment", data.Data.ImportPIRemarks.Transhipment);
                        //command.Parameters.AddWithValue("@BrandMarks", data.Data.ImportPIRemarks.BrandMarks);
                        //command.Parameters.AddWithValue("@EBSCIC", data.Data.ImportPIRemarks.EBSCIC);

                        //command.Parameters.AddWithValue("@Beneficiary", data.Data.ImportPISellerBank.Beneficiary);
                        //command.Parameters.AddWithValue("@Address", data.Data.ImportPISellerBank.Address);
                        //command.Parameters.AddWithValue("@Bank", data.Data.ImportPISellerBank.Bank);
                        //command.Parameters.AddWithValue("@BankAddress", data.Data.ImportPISellerBank.BankAddress);
                        //command.Parameters.AddWithValue("@BillTo", data.Data.ImportPISellerBank.BillTo);
                        //command.Parameters.AddWithValue("@AccountNo", data.Data.ImportPISellerBank.AccountNo);
                        //command.Parameters.AddWithValue("@SwiftCode", data.Data.ImportPISellerBank.SwiftCode);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);


                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportPIHeaderNew(QueryModel<ImportPIDataV2> data, DataTable ImportPIDetail, DataTable DataOtherCost, DataTable DataPOHeader, DataTable DataPODetail, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportPIHeaderNew]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ImportPIDetail);
                        //command.Parameters.AddWithValue("@DataOtherCost", DataOtherCost);
                        command.Parameters.AddWithValue("@DataPOHeader", DataPOHeader);
                        command.Parameters.AddWithValue("@DataPODetail", DataPODetail);

                        command.Parameters.AddWithValue("@FileNameSuggest", data.Data.ImportSuggestFile.FileName);
                        command.Parameters.AddWithValue("@FileTypeSuggest", data.Data.ImportSuggestFile.FileType);
                        command.Parameters.AddWithValue("@FilePathSuggest", data.Data.ImportSuggestFile.FilePath);
                        command.Parameters.AddWithValue("@ExtensionSuggest", data.Data.ImportSuggestFile.Extension);
                        command.Parameters.AddWithValue("@SizeSuggest", data.Data.ImportSuggestFile.Size);

                        command.Parameters.AddWithValue("@FileNameAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.FileName);
                        command.Parameters.AddWithValue("@FileTypeAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.FileType);
                        command.Parameters.AddWithValue("@FilePathAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.FilePath);
                        command.Parameters.AddWithValue("@ExtensionAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.Extension);
                        command.Parameters.AddWithValue("@SizeAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.Size);

                        command.Parameters.AddWithValue("@IdVendor", data.Data.ImportPIHeader.IdVendor);
                        command.Parameters.AddWithValue("@VendorName", data.Data.ImportPIHeader.VendorName);
                        command.Parameters.AddWithValue("@IdSite", data.Data.ImportPIHeader.IdSite);
                        command.Parameters.AddWithValue("@SiteName", data.Data.ImportPIHeader.SiteName);
                        command.Parameters.AddWithValue("@PlanETA", data.Data.ImportPIHeader.PlanETA);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);


                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportPODetail(QueryModel<ImportPODataV2> data, DataTable DataPODetail, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportPODetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();

                        command.Parameters.AddWithValue("@DataPODetail", DataPODetail);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);


                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportPIDetail(QueryModel<ImportPIDetailV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportPIDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();

                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@IdItem", data.Data.IdItem);
                        command.Parameters.AddWithValue("@ItemName", data.Data.ItemName);
                        command.Parameters.AddWithValue("@Size", data.Data.Size);
                        command.Parameters.AddWithValue("@UOM", data.Data.UOM);
                        command.Parameters.AddWithValue("@HSCode", data.Data.HSCode);
                        command.Parameters.AddWithValue("@UnitPrice", data.Data.UnitPrice);
                        command.Parameters.AddWithValue("@CartonBox", data.Data.CartonBox);
                        command.Parameters.AddWithValue("@PcsBox", data.Data.PcsBox);
                        command.Parameters.AddWithValue("@SqmBox", data.Data.SqmBox);
                        command.Parameters.AddWithValue("@Qty", data.Data.Qty);
                        command.Parameters.AddWithValue("@NetWeight", data.Data.NetWeight);
                        command.Parameters.AddWithValue("@GrossWeight", data.Data.GrossWeight);
                        command.Parameters.AddWithValue("@TotalNetWeight", data.Data.TotalNetWeight);
                        command.Parameters.AddWithValue("@TotalGrossWeight", data.Data.TotalGrossWeight);
                        command.Parameters.AddWithValue("@TotalPcs", data.Data.TotalPcs);
                        command.Parameters.AddWithValue("@TotalSqm", data.Data.TotalSqm);
                        command.Parameters.AddWithValue("@Amount", data.Data.Amount);
                        command.Parameters.AddWithValue("@IdCategory", data.Data.IdCategory);
                        command.Parameters.AddWithValue("@CategoryName", data.Data.CategoryName);
                        command.Parameters.AddWithValue("@ItemMasterBrand", data.Data.ItemMasterBrand);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportPIHeaderETA(QueryModel<ImportPIHeaderETDV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportPIHeaderETA]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@ValueDate", data.Data.ValueDate);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);


                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportPIHeaderETD(QueryModel<ImportPIHeaderETDV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportPIHeaderETD]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@ValueDate", data.Data.ValueDate);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);


                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool InsertImportAnalisa(QueryModel<ImportPIDataV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[InsertImportAnalisa]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.ImportPIHeader.Id);
                        command.Parameters.AddWithValue("@FileNameAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.FileName);
                        command.Parameters.AddWithValue("@FileTypeAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.FileType);
                        command.Parameters.AddWithValue("@FilePathAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.FilePath);
                        command.Parameters.AddWithValue("@ExtensionAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.Extension);
                        command.Parameters.AddWithValue("@SizeAnalisa", data.Data.ImportAnalisaFile.FirstOrDefault()?.Size);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        #endregion

        #region Get

        internal bool GetImportMasterVendor(string IdVendor, string _conString)
        {
            bool Data = false;
            DataTable result = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[GetImportMasterVendor]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdVendor", IdVendor);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(result);

                    if (result.Rows.Count != 0)
                    {
                        Data = true;
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal bool GetImportMasterSite(string IdSite, string _conString)
        {
            bool Data = false;
            DataTable result = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[GetImportMasterSite]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", IdSite);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(result);

                    if (result.Rows.Count != 0)
                    {
                        Data = true;
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal bool GetImportMasterItem(string IdItem, string _conString)
        {
            bool Data = false;
            DataTable result = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[GetImportMasterItem]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdItem", IdItem);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(result);

                    if (result.Rows.Count != 0)
                    {
                        Data = true;
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal bool GetImportMasterCategory(string IdCategory, string _conString)
        {
            bool Data = false;
            DataTable result = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[GetImportMasterCategory";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdCategory", IdCategory);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(result);

                    if (result.Rows.Count != 0)
                    {
                        Data = true;
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportHeader(string _conString, ImportDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdStatus", data.IdStatusRequest);
                    command.Parameters.AddWithValue("@PageNumber", data.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportHeaderTotalRow(string _conString, ImportDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetCrossDockHeaderTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdStatus", data.ImportHeader.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportHeaderById(string _conString, ImportHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportHeaderById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportHeaderByIdCode(string _conString, ImportHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportHeaderByIdCode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdCode", data.IdCode);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportHeaderTracking(string _conString, ImportDataV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportHeaderTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportHeader", data.ImportHeader.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportDetail(string _conString, ImportDataV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportHeader", data.ImportHeader.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportDetailByIdCode(string _conString, ImportDataV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportDetailByIdCode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdCode", data.ImportHeader.IdCode);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIContainer(string _conString, ImportPIContainerV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIContainer]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIDetail(string _conString, ImportPIDetailV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIOtherCost(string _conString, ImportPIOtherCostV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIOtherCost]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeader(string _conString, ImportPIDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdStatus", data.IdStatusRequest);
                    command.Parameters.AddWithValue("@IdCategory", string.Join(",", data.ImportPIDetail.Select(x => x.IdCategory)));
                    command.Parameters.AddWithValue("@PageNumber", data.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderTotal(string _conString, ImportPIHeaderTotalV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderTotalRow(string _conString, ImportPIDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdStatus", data.IdStatusRequest);
                    command.Parameters.AddWithValue("@IdCategory", string.Join(",", data.ImportPIDetail.Select(x => x.IdCategory)));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderById(string _conString, ImportPIHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderFile(string _conString, ImportPIHeaderFileV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderTracking(string _conString, ImportPIHeaderTrackingV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIRemarks(string _conString, ImportPIRemarksV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIRemarks]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPISellerBank(string _conString, ImportPISellerBankV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPISellerBank]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterCurrency(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterCurrency]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterStatus(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterStatus]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterCost(string _conString, MasterCostV2 Cost)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterCost]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdArea", Cost.IdArea);
                    command.Parameters.AddWithValue("@IdCurrency", Cost.IdCurrency);


                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOHeaderById(string _conString, ImportPOHeaderV2 data)
        {
            DataTable Data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOHeaderById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOHeaderByIdPI(string _conString, ImportPIHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOHeaderByIdPI]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPODetailById(string _conString, ImportPOHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPODetailById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOCostById(string _conString, ImportPOHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOCostById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOCost(string _conString, ImportPOCost_2_V2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOCost]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPI", data.IdImportPI);
                    command.Parameters.AddWithValue("@TotalCost", data.OtherCost);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOSourceOtherInformationById(string _conString, ImportPOHeaderV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOSourceOtherInformationById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderETA(string _conString, ImportPIHeaderETDV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderETA]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIHeaderETD(string _conString, ImportPIHeaderETDV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderETD]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOOutstanding(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOOutstanding]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPOReceiving(string _conString, ImportPOReceivingV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPOReceiving]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@Id", data.Id);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIExport(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIExport]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterDestination(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterDestination]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterIncoTerm(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterIncoTerm]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterLoading(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterLoading]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterTOP(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterTOP]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportMasterEBSCIC(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportMasterEBSCIC]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportAnalisaFile(string _conString, ImportPIHeaderFileV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportAnalisaFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportSuggestFile(string _conString, ImportPIHeaderFileV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportSuggestFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@IdImportPIHeader", data.IdImportPIHeader);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIExportCost(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIExportCost]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportPIExportOutstanding(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIExportOutstanding]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportProgress(string _conString, ImportPIDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportProgress]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", data.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable GetImportProgressTotalRow(string _conString, ImportPIDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportProgressTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        ////////////////////////// NEW ////////////////////////////////////////////////////


        internal DataTable GetImportPIHeaderIdStatusTotalRow(string _conString, ImportPIDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderIdStatusTotalRow]";
                    command.CommandTimeout = 1000;

                  
                    command.Parameters.AddWithValue("@IdCategory", string.Join(",", data.ImportPIDetail.Select(x => x.IdCategory)));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }


        internal DataTable GetImportPIHeaderIdStatus(string _conString, ImportPIDataV2 data, string RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIHeaderIdStatus]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                  
                    command.Parameters.AddWithValue("@IdCategory", string.Join(",", data.ImportPIDetail.Select(x => x.IdCategory)));
                    command.Parameters.AddWithValue("@PageNumber", data.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", data.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }


        internal DataTable GetYear(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetYear]";
                    command.CommandTimeout = 1000;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }



        internal DataTable GetImportPIExportDownload(string _conString, ImportPIDataDownloadV2 data)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ImportTracking].[GetImportPIExportDownload]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@StartYear", data.ImportPIHeaderDownload.StartYear);
                    command.Parameters.AddWithValue("@IdCategory", data.ImportPIHeaderDownload.ItemCategory);
                    
                  

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        #endregion

        #region Update

        internal bool UpdateImportPIHeaderStatus(QueryModel<ImportPIDataV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIHeaderStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.ImportPIHeader.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.ImportPIHeader.IdStatus);
                        command.Parameters.AddWithValue("@Remark", data.Data.Condition);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIHeaderPayment(QueryModel<ImportPIHeaderV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIHeaderPayment]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.Id);
                        command.Parameters.AddWithValue("@Payment", data.Data.Payment);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIHeaderDP(QueryModel<ImportPIHeaderV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIHeaderDP]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.Id);
                        command.Parameters.AddWithValue("@DP", data.Data.DP);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPOStatus(QueryModel<PurchaseHeaderRoot> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPOStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPOReceiving(QueryModel<PurchaseOrderReceivingRoot> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPOReceiving]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIHeaderNew(QueryModel<ImportPIDataV2> data, DataTable ListData, DataTable OtherCost, DataTable Container, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIHeaderNew]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@DataPIOtherCost", OtherCost);
                        command.Parameters.AddWithValue("@DataContainer", Container);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.ImportPIHeader.Id);
                        command.Parameters.AddWithValue("@FileName", data.Data.ImportPIHeaderFile.FileName);
                        command.Parameters.AddWithValue("@FileType", string.Empty);
                        command.Parameters.AddWithValue("@FilePath", data.Data.ImportPIHeaderFile.FilePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.ImportPIHeaderFile.Extension);
                        command.Parameters.AddWithValue("@Size", data.Data.ImportPIHeaderFile.Size);

                        command.Parameters.AddWithValue("@SumUOM", data.Data.ImportPIHeaderTotal.SumUOM);
                        command.Parameters.AddWithValue("@SumQty", data.Data.ImportPIHeaderTotal.SumQty);
                        command.Parameters.AddWithValue("@SumSize", data.Data.ImportPIHeaderTotal.SumSize);
                        command.Parameters.AddWithValue("@SumUnitPrice", data.Data.ImportPIHeaderTotal.SumUnitPrice);
                        command.Parameters.AddWithValue("@SumPcsBox", data.Data.ImportPIHeaderTotal.SumPcsBox);
                        command.Parameters.AddWithValue("@SumSqmBox", data.Data.ImportPIHeaderTotal.SumSqmBox);
                        command.Parameters.AddWithValue("@SumBox", data.Data.ImportPIHeaderTotal.SumBox);
                        command.Parameters.AddWithValue("@SumNetWeight", data.Data.ImportPIHeaderTotal.SumNetWeight);
                        command.Parameters.AddWithValue("@SumGrossWeight", data.Data.ImportPIHeaderTotal.SumGrossWeight);
                        command.Parameters.AddWithValue("@SumTotalPcs", data.Data.ImportPIHeaderTotal.SumTotalPcs);
                        command.Parameters.AddWithValue("@SumTotalSqm", data.Data.ImportPIHeaderTotal.SumTotalSqm);
                        command.Parameters.AddWithValue("@SumTotalNetWeight", data.Data.ImportPIHeaderTotal.SumTotalNetWeight);
                        command.Parameters.AddWithValue("@SumTotalGrossWeight", data.Data.ImportPIHeaderTotal.SumTotalGrossWeight);
                        command.Parameters.AddWithValue("@SumTotalAmount", data.Data.ImportPIHeaderTotal.SumTotalAmount);
                        command.Parameters.AddWithValue("@SumGrandTotal", data.Data.ImportPIHeaderTotal.SumGrandTotal);

                        command.Parameters.AddWithValue("@Incoterm", data.Data.ImportPIRemarks.Incoterm);
                        command.Parameters.AddWithValue("@TermOfPayment", data.Data.ImportPIRemarks.TermOfPayment);
                        command.Parameters.AddWithValue("@PortOfLoading", data.Data.ImportPIRemarks.PortOfLoading);
                        command.Parameters.AddWithValue("@Destination", data.Data.ImportPIRemarks.Destination);
                        command.Parameters.AddWithValue("@DeliveryTime", data.Data.ImportPIRemarks.DeliveryTime);
                        command.Parameters.AddWithValue("@PartialShipment", data.Data.ImportPIRemarks.PartialShipment);
                        command.Parameters.AddWithValue("@Transhipment", data.Data.ImportPIRemarks.Transhipment);
                        command.Parameters.AddWithValue("@BrandMarks", data.Data.ImportPIRemarks.BrandMarks);
                        command.Parameters.AddWithValue("@EBSCIC", data.Data.ImportPIRemarks.EBSCIC);
                        command.Parameters.AddWithValue("@Notes", data.Data.ImportPIRemarks.Notes);

                        command.Parameters.AddWithValue("@Beneficiary", data.Data.ImportPISellerBank.Beneficiary);
                        command.Parameters.AddWithValue("@Address", data.Data.ImportPISellerBank.Address);
                        command.Parameters.AddWithValue("@Bank", data.Data.ImportPISellerBank.Bank);
                        command.Parameters.AddWithValue("@BankAddress", data.Data.ImportPISellerBank.BankAddress);
                        command.Parameters.AddWithValue("@BillTo", data.Data.ImportPISellerBank.BillTo);
                        command.Parameters.AddWithValue("@AccountNo", data.Data.ImportPISellerBank.AccountNo);
                        command.Parameters.AddWithValue("@SwiftCode", data.Data.ImportPISellerBank.SwiftCode);

                        command.Parameters.AddWithValue("@Type", data.Data.ImportPIHeader.Type);
                        command.Parameters.AddWithValue("@IdCurrency", data.Data.ImportPIHeader.IdCurrency);
                        command.Parameters.AddWithValue("@CurencyValue", data.Data.ImportPOSourceOtherInformation.FirstOrDefault()?.CurrencyValue ?? 0);
                        command.Parameters.AddWithValue("@InvoiceNumber", data.Data.ImportPIHeader.InvoiceNumber);
                        command.Parameters.AddWithValue("@InvoiceDate", data.Data.ImportPIHeader.InvoiceDate);
                        command.Parameters.AddWithValue("@SellerTelp", data.Data.ImportPIHeader.SellerTelp);
                        command.Parameters.AddWithValue("@SellerSalesPerson", data.Data.ImportPIHeader.SellerSalesPerson);
                        command.Parameters.AddWithValue("@FreightCost", data.Data.ImportPIHeader.FreightCost);
                        command.Parameters.AddWithValue("@ExtraFreightCost", data.Data.ImportPIHeader.ExtraFreightCost);
                        command.Parameters.AddWithValue("@RowMD1", data.Data.ImportPIHeader.RowMD1);
                        command.Parameters.AddWithValue("@RowMD1Value", data.Data.ImportPIHeader.RowMD1Value);
                        command.Parameters.AddWithValue("@RowMD2", data.Data.ImportPIHeader.RowMD2);
                        command.Parameters.AddWithValue("@RowMD2Value", data.Data.ImportPIHeader.RowMD2Value);
                        command.Parameters.AddWithValue("@RowMD3", data.Data.ImportPIHeader.RowMD3);
                        command.Parameters.AddWithValue("@RowMD3Value", data.Data.ImportPIHeader.RowMD3Value);
                        command.Parameters.AddWithValue("@TotalParty", data.Data.ImportPOSourceOtherInformation.FirstOrDefault()?.TotalParty ?? string.Empty);
                        command.Parameters.AddWithValue("@PortId", data.Data.ImportPOSourceOtherInformation.FirstOrDefault()?.PortId ?? string.Empty);


                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIDetailStatus(QueryModel<ImportPIDetailV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIDetailStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@IdItem", data.Data.IdItem);
                        command.Parameters.AddWithValue("@IdCategory", data.Data.IdCategory);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIDetail(QueryModel<ImportPIDetailV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@IdItem", data.Data.IdItem);
                        command.Parameters.AddWithValue("@ItemName", data.Data.ItemName);
                        command.Parameters.AddWithValue("@IdCategory", data.Data.IdCategory);
                        command.Parameters.AddWithValue("@Size", data.Data.Size);
                        command.Parameters.AddWithValue("@UnitPrice", data.Data.UnitPrice);
                        command.Parameters.AddWithValue("@CartonBox", data.Data.CartonBox);
                        command.Parameters.AddWithValue("@PcsBox", data.Data.PcsBox);
                        command.Parameters.AddWithValue("@SqmBox", data.Data.SqmBox);
                        command.Parameters.AddWithValue("@Qty", data.Data.Qty);
                        command.Parameters.AddWithValue("@NetWeight", data.Data.NetWeight);
                        command.Parameters.AddWithValue("@GrossWeight", data.Data.GrossWeight);
                        command.Parameters.AddWithValue("@TotalNetWeight", data.Data.TotalNetWeight);
                        command.Parameters.AddWithValue("@TotalGrossWeight", data.Data.TotalGrossWeight);
                        command.Parameters.AddWithValue("@TotalPcs", data.Data.TotalPcs);
                        command.Parameters.AddWithValue("@TotalSqm", data.Data.TotalSqm);
                        command.Parameters.AddWithValue("@Amount", data.Data.Amount);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPODetailCost(QueryModel<ImportPODetailV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPODetailCost]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@LineNo", data.Data.LineNo);
                        command.Parameters.AddWithValue("@UnitPrice", data.Data.Price);
                        command.Parameters.AddWithValue("@ExcludePrint", data.Data.ExcludePrint);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPODetailCostStatus(QueryModel<ImportPODetailV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPODetailCostStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@LineNo", data.Data.LineNo);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPISellerBank(QueryModel<ImportPISellerBankV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPISellerBank]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@Beneficiary", data.Data.Beneficiary);
                        command.Parameters.AddWithValue("@Address", data.Data.Address);
                        command.Parameters.AddWithValue("@Bank", data.Data.Bank);
                        command.Parameters.AddWithValue("@BankAddress", data.Data.BankAddress);
                        command.Parameters.AddWithValue("@BillTo", data.Data.BillTo);
                        command.Parameters.AddWithValue("@AccountNo", data.Data.AccountNo);
                        command.Parameters.AddWithValue("@SwiftCode", data.Data.SwiftCode);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIRemarks(QueryModel<ImportPIRemarksV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIRemarks]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@Incoterm", data.Data.Incoterm);
                        command.Parameters.AddWithValue("@TermOfPayment", data.Data.TermOfPayment);
                        command.Parameters.AddWithValue("@PortOfLoading", data.Data.PortOfLoading);
                        command.Parameters.AddWithValue("@Destination", data.Data.Destination);
                        command.Parameters.AddWithValue("@DeliveryTime", data.Data.DeliveryTime);
                        command.Parameters.AddWithValue("@PartialShipment", data.Data.PartialShipment);
                        command.Parameters.AddWithValue("@Transhipment", data.Data.Transhipment);
                        command.Parameters.AddWithValue("@BrandMarks", data.Data.BrandMarks);
                        command.Parameters.AddWithValue("@EBSCIC", data.Data.EBSCIC);
                        command.Parameters.AddWithValue("@Notes", data.Data.Notes);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIContainer(QueryModel<ImportPIContainerV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIContainer]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@Sizes", data.Data.Sizes);
                        command.Parameters.AddWithValue("@Total", data.Data.Total);
                        command.Parameters.AddWithValue("@Type", data.Data.Type);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIHeaderOther(QueryModel<ImportPIHeaderV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIHeaderOther]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdCurrency", data.Data.IdCurrency);
                        command.Parameters.AddWithValue("@Type", data.Data.Type);
                        command.Parameters.AddWithValue("@IdSite", data.Data.IdSite);
                        command.Parameters.AddWithValue("@SiteName", data.Data.SiteName);
                        command.Parameters.AddWithValue("@InvoiceNumber", data.Data.InvoiceNumber);
                        command.Parameters.AddWithValue("@InvoiceDate", data.Data.InvoiceDate);
                        command.Parameters.AddWithValue("@SellerTelp", data.Data.SellerTelp);
                        command.Parameters.AddWithValue("@SellerSalesPerson", data.Data.SellerSalesPerson);

                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIContainerStatus(QueryModel<ImportPIContainerV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIContainerStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIOtherCost(QueryModel<ImportPIOtherCostV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIOtherCost]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@ValueName", data.Data.ValueName);
                        command.Parameters.AddWithValue("@ValueCost", data.Data.ValueCost);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@PrintTotalPIAmount", data.Data.PrintTotalPIAmount);
                        command.Parameters.AddWithValue("@PrintText", data.Data.PrintText);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPIOtherCostStatus(QueryModel<ImportPIOtherCostV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPIOtherCostStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }

        internal bool UpdateImportPONotes(QueryModel<ImportPOHeaderV2> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ImportTracking].[UpdateImportPONotes]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@Notes", data.Data.Notes);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();
                        conBool = true;

                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }

        }


        #endregion

    }
}
