using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.Stream;
using SCDA.Models.PurchaseImport;
using System.Reflection;
using System.Reflection.PortableExecutable;

namespace SCDA.Services
{
    public class DAService
    {
        private static object _lockObject = new object();

        internal string Base64Decode(string base64EncodedData)
        {
            lock (_lockObject)
            {
                var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
        }

        internal bool InsertImport(QueryModel<ImportData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CreateImport]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@IdFile", 0);
                        command.Parameters.AddWithValue("@FileName", data.Data.Stream.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream.fileSize);
                        command.Parameters.AddWithValue("@Id_Header", 0);
                        command.Parameters.AddWithValue("@IdCategory", data.Data.ImportHeaders.IdCategory);
                        command.Parameters.AddWithValue("@CategoryName", data.Data.ImportHeaders.CategoryName);
                        command.Parameters.AddWithValue("@IdVendor", data.Data.ImportHeaders.IdVendor);
                        command.Parameters.AddWithValue("@VendorName", data.Data.ImportHeaders.VendorName);
                        command.Parameters.AddWithValue("@PlanETA", data.Data.ImportHeaders.PlanETA);
                        command.Parameters.AddWithValue("@IdSite", data.Data.ImportHeaders.IdSite);
                        command.Parameters.AddWithValue("@SiteName", data.Data.ImportHeaders.SiteName);
                        command.Parameters.AddWithValue("@IdStatus", 1);
                        //command.Parameters.AddWithValue("@ItemMasterBrand", data.Data.ImportHeaders.ItemMasterBrand);
                        command.Parameters.AddWithValue("@CreateDate", data.Data.ImportHeaders.CreateDate);
                        command.Parameters.AddWithValue("@CreateBy", data.Data.ImportHeaders.CreateBy);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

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

        public static DataTable ListToDataTable<T>(List<T> list, string auditUser, string auditAction, DateTime auditDate, string _tableName)
        {
            DataTable dt = new DataTable(_tableName);

            foreach (PropertyInfo info in typeof(T).GetProperties())
            {
                dt.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
            }

            //dt.Columns.Add(new DataColumn("AuditUsername", Nullable.GetUnderlyingType(auditUser.GetType()) ?? auditUser.GetType()));
            //dt.Columns.Add(new DataColumn("AuditActivity", Nullable.GetUnderlyingType(auditAction.GetType()) ?? auditAction.GetType()));
            //dt.Columns.Add(new DataColumn("AuditDateTime", Nullable.GetUnderlyingType(auditDate.GetType()) ?? auditDate.GetType()));

            foreach (T t in list)
            {
                DataRow row = dt.NewRow();

                foreach (PropertyInfo info in typeof(T).GetProperties())
                {
                    row[info.Name] = info.GetValue(t, null) ?? DBNull.Value;
                }
                //row["AuditUsername"] = auditUser;
                //row["AuditActivity"] = auditAction;
                //row["AuditDateTime"] = auditDate;

                dt.Rows.Add(row);
            }
            return dt;

        }

        internal DataTable GetImportHeader(string status, string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@StatusUpdate", status);
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportTotalRow(string status, string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@StatusUpdate", status);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportPITotalRow(string status, string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportPITotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(status));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportPOTotalRow(string status, string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportPOTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(status));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportDetail(string id, string _conString)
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
                    command.CommandText = "[GetImportDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdImportHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportDetailByIdCode(string id, string _conString)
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
                    command.CommandText = "[GetImportDetailByIdCode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdCode", id);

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

        internal DataTable GetImportDetailPIByIdCode(string id, string idCode, string _conString)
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
                    command.CommandText = "[GetImportDetailPIByIdCode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@InvoiceNumber", id);
                    command.Parameters.AddWithValue("@IdCode", idCode);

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

        internal bool EditImportHeaderStatus(QueryModel<ImportHeader> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.Status);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderStatusPI(QueryModel<ImportHeaderPI> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderStatusPI]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.Status);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderStatusPO(QueryModel<ImportHeaderPO> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderStatusPO]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.Status);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderFinanceDate(QueryModel<ImportHeader> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderDP]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderPayment(QueryModel<ImportHeader> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderPayment]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderETDETA(QueryModel<ImportHeader> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderETDETA]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@ETD", data.Data.ETD);
                        command.Parameters.AddWithValue("@ETA", data.Data.ETA);
                        command.Parameters.AddWithValue("@Note", data.Data.Note);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.Status);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderStatusDP(QueryModel<ImportDownPayment> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderStatusDP]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.IdStatus);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderStatusCustomClearance(QueryModel<ImportCustomClearance> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderStatusCustomClearance]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.IdStatus);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditImportHeaderStatusBalance(QueryModel<ImportBalance> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditImportHeaderStatusBalance]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@StatusUpadate", data.Data.IdStatus);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@AuditDateTime", data.userActionDate);
                        command.Parameters.AddWithValue("@AuditActivity", data.userAction);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal DataTable GetItemCubage(string id, string _conString)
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
                    command.CommandText = "[GetItemCubage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdItem", id);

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

        internal DataTable GetImportTotalDP(string id, string _conString)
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
                    command.CommandText = "[GetImportTotalDP]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdPIHeader", id);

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

        internal DataTable GetImportTracking(string id, string _conString)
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
                    command.CommandText = "[GetImportTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportTrackingClearance(string id, string _conString)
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
                    command.CommandText = "[GetImportTrackingClearance]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdClearance", Convert.ToInt32(id));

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


        internal DataTable GetImportTrackingPI(string id, string _conString)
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
                    command.CommandText = "[GetImportTrackingPI]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdPIHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportTrackingPO(string id, string _conString)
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
                    command.CommandText = "[GetImportTrackingPO]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdPOHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportTrackingDP(string id, string _conString)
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
                    command.CommandText = "[GetImportTrackingDP]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdDP", Convert.ToInt32(id));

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

        internal DataTable GetImportTrackingBalance(string id, string _conString)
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
                    command.CommandText = "[GetImportTrackingBalance]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdBalance", Convert.ToInt32(id));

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

        internal DataTable GetImportDashboard(string _conString)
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
                    command.CommandText = "[GetImportDashboard]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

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

        internal bool InsertImportDP(QueryModel<ImportDownPayment> data, string _conString)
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
                        command.CommandText = "[CreateImportDownPayment]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@IdStatus", "1");
                        command.Parameters.AddWithValue("@NoGL", data.Data.NoGL);
                        command.Parameters.AddWithValue("@GLDate", data.Data.GLDate);
                        command.Parameters.AddWithValue("@PIValue", data.Data.PIValue);
                        command.Parameters.AddWithValue("@FreightCost", data.Data.FreightCost);
                        command.Parameters.AddWithValue("@InsuranceCost", data.Data.InsuranceCost);
                        command.Parameters.AddWithValue("@RowMD1", data.Data.RowMD1);
                        command.Parameters.AddWithValue("@RowMD1Value", data.Data.@RowMD1Value);
                        command.Parameters.AddWithValue("@RowMD2", data.Data.RowMD2);
                        command.Parameters.AddWithValue("@RowMD2Value", data.Data.@RowMD2Value);
                        command.Parameters.AddWithValue("@RowMD3", data.Data.RowMD3);
                        command.Parameters.AddWithValue("@RowMD3Value", data.Data.@RowMD3Value);
                        command.Parameters.AddWithValue("@DPValue", data.Data.DPValue);
                        command.Parameters.AddWithValue("@Kurs", data.Data.Kurs);
                        command.Parameters.AddWithValue("@DPValueIDR", data.Data.DPValueIDR);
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

        internal bool InsertImportBalance(QueryModel<ImportBalance> data, string _conString)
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
                        command.CommandText = "[CreateImportBalance]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.IdImportPIHeader);
                        command.Parameters.AddWithValue("@IdStatus", "1");
                        command.Parameters.AddWithValue("@Type", data.Data.Type);
                        command.Parameters.AddWithValue("@NoGL", data.Data.NoGL);
                        command.Parameters.AddWithValue("@GLDate", data.Data.GLDate);
                        command.Parameters.AddWithValue("@PIValue", data.Data.PIValue);
                        command.Parameters.AddWithValue("@FreightCost", data.Data.FreightCost);
                        command.Parameters.AddWithValue("@InsuranceCost", data.Data.InsuranceCost);
                        command.Parameters.AddWithValue("@RowMD1", data.Data.RowMD1);
                        command.Parameters.AddWithValue("@RowMD1Value", data.Data.RowMD1Value);
                        command.Parameters.AddWithValue("@RowMD2", data.Data.RowMD2);
                        command.Parameters.AddWithValue("@RowMD2Value", data.Data.RowMD2Value);
                        command.Parameters.AddWithValue("@RowMD3", data.Data.RowMD3);
                        command.Parameters.AddWithValue("@RowMD3Value", data.Data.RowMD3Value);
                        command.Parameters.AddWithValue("@DPValue", data.Data.DPValue);
                        command.Parameters.AddWithValue("@BalanceValue", data.Data.BalanceValue);
                        command.Parameters.AddWithValue("@Kurs", data.Data.Kurs);
                        command.Parameters.AddWithValue("@BalanceValueIDR", data.Data.BalanceValueIDR);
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

        internal bool InsertVendorSignature(QueryModel<ImportDataSupplierSignature> data, string _conString)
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
                        command.CommandText = "[CreateVendorSignature]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FileName", data.Data.Stream.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream.fileSize);
                        command.Parameters.AddWithValue("@IdVendor", data.Data.IdVendor);
                        command.Parameters.AddWithValue("@PICName", data.Data.PICName);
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

        internal bool InsertUserSignature(QueryModel<ImportDataUserSignature> data, string _conString)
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
                        command.CommandText = "[CreateUserSignature]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FileName", data.Data.Stream.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream.fileSize);
                        command.Parameters.AddWithValue("@Username", data.Data.Username);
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

        internal bool InsertImportPI(QueryModel<ImportDataPI> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CreatePI]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@IdImportHeader", data.Data.ImportHeadersPI.IdImportHeader);

                        command.Parameters.AddWithValue("@FileName", data.Data.Stream1.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream1.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream1.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream1.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream1.fileSize);

                        //command.Parameters.AddWithValue("@FileNameImage", data.Data.Stream2.fileName);
                        //command.Parameters.AddWithValue("@FileTypeImage", data.Data.Stream2.fileType);
                        //command.Parameters.AddWithValue("@FilePathImage", data.Data.Stream2.filePath);
                        //command.Parameters.AddWithValue("@ExtensionImage", data.Data.Stream2.fileType);
                        //command.Parameters.AddWithValue("@SizeImage", data.Data.Stream2.fileSize);

                        command.Parameters.AddWithValue("@Incoterm", data.Data.ImportPIRemarks.Incoterm);
                        command.Parameters.AddWithValue("@PortOfLoading", data.Data.ImportPIRemarks.PortOfLoading);
                        command.Parameters.AddWithValue("@TOP", data.Data.ImportPIRemarks.TOP);
                        command.Parameters.AddWithValue("@Destination", data.Data.ImportPIRemarks.Destination);
                        command.Parameters.AddWithValue("@TotalParty", data.Data.ImportPIRemarks.TotalParty);
                        command.Parameters.AddWithValue("@DeliveryTime", data.Data.ImportPIRemarks.DeliveryTime);
                        command.Parameters.AddWithValue("@PartialShipment", data.Data.ImportPIRemarks.PartialShipment);
                        command.Parameters.AddWithValue("@Transhipment", data.Data.ImportPIRemarks.Transhipment);
                        command.Parameters.AddWithValue("@BrandMarks", data.Data.ImportPIRemarks.BrandMarks);
                        command.Parameters.AddWithValue("@EBSCIC", data.Data.ImportPIRemarks.EBSCIC);

                        command.Parameters.AddWithValue("@Beneficiary", data.Data.ImportPISellerBank.Beneficiary);
                        command.Parameters.AddWithValue("@Address", data.Data.ImportPISellerBank.Address);
                        command.Parameters.AddWithValue("@Bank", data.Data.ImportPISellerBank.Bank);
                        command.Parameters.AddWithValue("@BankAddress", data.Data.ImportPISellerBank.BankAddress);
                        command.Parameters.AddWithValue("@BillTo", data.Data.ImportPISellerBank.BillTo);
                        command.Parameters.AddWithValue("@AccountNo", data.Data.ImportPISellerBank.AccountNo);
                        command.Parameters.AddWithValue("@SwiftCode", data.Data.ImportPISellerBank.SwiftCode);

                        command.Parameters.AddWithValue("@Type", data.Data.ImportHeadersPI.Type);
                        command.Parameters.AddWithValue("@IdStatus", 1);
                        command.Parameters.AddWithValue("@InvoiceNumber", data.Data.ImportHeadersPI.InvoiceNumber);
                        command.Parameters.AddWithValue("@InvoiceDate", data.Data.ImportHeadersPI.InvoiceDate);
                        command.Parameters.AddWithValue("@SellerTelp", data.Data.ImportHeadersPI.SellerTelp);
                        command.Parameters.AddWithValue("@SellerSalesPerson", data.Data.ImportHeadersPI.SellerSalesPerson);
                        command.Parameters.AddWithValue("@FreightCost", data.Data.ImportHeadersPI.FreightCost);
                        command.Parameters.AddWithValue("@InsuranceCost", data.Data.ImportHeadersPI.InsuranceCost);
                        command.Parameters.AddWithValue("@TotalBoxes", data.Data.ImportHeadersPI.TotalBoxes);
                        command.Parameters.AddWithValue("@TotalNetWeight", data.Data.ImportHeadersPI.TotalNetWeight);
                        command.Parameters.AddWithValue("@TotalGrossWeight", data.Data.ImportHeadersPI.TotalGrossWeight);
                        command.Parameters.AddWithValue("@TotalPcs", data.Data.ImportHeadersPI.TotalPcs);
                        command.Parameters.AddWithValue("@TotalSqm", data.Data.ImportHeadersPI.TotalSqm);
                        command.Parameters.AddWithValue("@TotalAmount", data.Data.ImportHeadersPI.TotalAmount);
                        command.Parameters.AddWithValue("@RowMD1", data.Data.ImportHeadersPI.RowMD1);
                        command.Parameters.AddWithValue("@RowMD1Value", data.Data.ImportHeadersPI.RowMD1Value);
                        command.Parameters.AddWithValue("@RowMD2", data.Data.ImportHeadersPI.RowMD2);
                        command.Parameters.AddWithValue("@RowMD2Value", data.Data.ImportHeadersPI.RowMD2Value);
                        command.Parameters.AddWithValue("@RowMD3", data.Data.ImportHeadersPI.RowMD3);
                        command.Parameters.AddWithValue("@RowMD3Value", data.Data.ImportHeadersPI.RowMD3Value);
                        command.Parameters.AddWithValue("@GrandTotal", data.Data.ImportHeadersPI.GrandTotal);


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

        internal bool InsertImportPO(QueryModel<ImportDataPO> data, DataTable ListData, DataTable ListData2, string _conString)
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
                        command.CommandText = "[CreatePO]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@Data2", ListData2);
                        command.Parameters.AddWithValue("@IdImportHeader", data.Data.ImportHeadersPO.IdImportHeader);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.ImportHeadersPO.IdImportPIHeader);

                        command.Parameters.AddWithValue("@FileName", data.Data.Stream1.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream1.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream1.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream1.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream1.fileSize);

                        command.Parameters.AddWithValue("@FileNameImage1", data.Data.Stream2.fileName);
                        command.Parameters.AddWithValue("@FileTypeImage1", data.Data.Stream2.fileType);
                        command.Parameters.AddWithValue("@FilePathImage1", data.Data.Stream2.filePath);
                        command.Parameters.AddWithValue("@ExtensionImage1", data.Data.Stream2.fileType);
                        command.Parameters.AddWithValue("@SizeImage1", data.Data.Stream2.fileSize);

                        command.Parameters.AddWithValue("@FileNameImage2", data.Data.Stream3.fileName);
                        command.Parameters.AddWithValue("@FileTypeImage2", data.Data.Stream3.fileType);
                        command.Parameters.AddWithValue("@FilePathImage2", data.Data.Stream3.filePath);
                        command.Parameters.AddWithValue("@ExtensionImage2", data.Data.Stream3.fileType);
                        command.Parameters.AddWithValue("@SizeImage2", data.Data.Stream3.fileSize);

                        command.Parameters.AddWithValue("@IdVendor", data.Data.ImportHeadersPO.IdVendor);
                        command.Parameters.AddWithValue("@VendorName", data.Data.ImportHeadersPO.VendorName);
                        command.Parameters.AddWithValue("@IdStatus", 1);
                        command.Parameters.AddWithValue("@IdSite", data.Data.ImportHeadersPO.IdSite);
                        //command.Parameters.AddWithValue("@SiteName", data.Data.ImportHeadersPO.SiteName);
                        //command.Parameters.AddWithValue("@CategoryName", data.Data.ImportHeadersPO.CategoryName);
                        //command.Parameters.AddWithValue("@SubCategoryName", data.Data.ImportHeadersPO.SubCategoryName);
                        //command.Parameters.AddWithValue("@FunctionName", data.Data.ImportHeadersPO.FunctionName);
                        //command.Parameters.AddWithValue("@SubFunctionName", data.Data.ImportHeadersPO.SubFunctionName);
                        //command.Parameters.AddWithValue("@MasterbrandName", data.Data.ImportHeadersPO.MasterbrandName);
                        //command.Parameters.AddWithValue("@BrandName", data.Data.ImportHeadersPO.BrandName);
                        command.Parameters.AddWithValue("@PONumber", data.Data.ImportHeadersPO.PONumber);
                        command.Parameters.AddWithValue("@PODate", data.Data.ImportHeadersPO.PODate);
                        command.Parameters.AddWithValue("@Kurs", data.Data.ImportHeadersPO.Kurs);
                        //command.Parameters.AddWithValue("@LeadTimeSupplier", data.Data.ImportHeadersPO.LeadTimeSupplier);
                        //command.Parameters.AddWithValue("@LeadTimeTolerance", data.Data.ImportHeadersPO.LeadTimeTolerance);
                        //command.Parameters.AddWithValue("@AgedPO", data.Data.ImportHeadersPO.AgedPO);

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

        internal bool InsertImportCustomClearance(QueryModel<ImportDataCustomClearance> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CreateImportCustomClearance]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@IdImportPIHeader", data.Data.ImportHeaders.IdImportPIHeader);
                        command.Parameters.AddWithValue("@Type", data.Data.ImportHeaders.Type);
                        command.Parameters.AddWithValue("@IdStatus", 1);
                        command.Parameters.AddWithValue("@Kurs", data.Data.ImportHeaders.Kurs);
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

        internal bool CheckVendor(string id, string _conString)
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
                    command.CommandText = "[GetVendor]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdVendor", id);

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

        internal bool CheckSite(string id, string _conString)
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
                    command.CommandText = "[GetSite]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", Convert.ToInt32(id));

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

        internal bool CheckCategory(string id, string _conString)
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
                    command.CommandText = "[GetCategory]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdCategory", Convert.ToInt32(id));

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

        internal bool CheckItem(string id, string _conString)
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
                    command.CommandText = "[GetItem]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdItem", id);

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

        internal bool EditQtyRevise(QueryModel<ImportData> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    try
                    {
                        con.Open();
                        using (SqlTransaction transaction = con.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand command = con.CreateCommand())
                                {
                                    command.Transaction = transaction;

                                    foreach (ImportDetail item in data.Data.ImportDetail)
                                    {
                                        command.Connection = con;
                                        command.CommandType = CommandType.StoredProcedure;
                                        command.CommandText = "[EditQtyRevise]";
                                        command.CommandTimeout = 1000;

                                        command.Parameters.Clear();
                                        command.Parameters.AddWithValue("@Id", item.Id);
                                        command.Parameters.AddWithValue("@EditQty", item.QtyRevise);
                                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                                        command.ExecuteNonQuery();
                                    }
                                }

                                using (SqlCommand command2 = con.CreateCommand())
                                {
                                    command2.Transaction = transaction;

                                    command2.Connection = con;
                                    command2.CommandType = CommandType.StoredProcedure;
                                    command2.CommandText = "[EditImportHeaderStatus]";
                                    command2.CommandTimeout = 1000;

                                    command2.Parameters.Clear();
                                    command2.Parameters.AddWithValue("@Id", data.Data.ImportHeaders.Id);
                                    command2.Parameters.AddWithValue("@StatusUpadate", 6);
                                    command2.Parameters.AddWithValue("@Remark", data.Data.ImportHeaders.Remark);
                                    command2.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                                    command2.Parameters.AddWithValue("@AuditDateTime", DateTime.Now);
                                    command2.Parameters.AddWithValue("@AuditActivity", "U");
                                    command2.ExecuteNonQuery();
                                }

                                transaction.Commit();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal DataTable GetImportUploadPO(string id, string _conString)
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
                    command.CommandText = "[GetImportUploadPO]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(id));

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

        internal DataTable GetImportQuotation(string id, string _conString)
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
                    command.CommandText = "[GetImportQuotation]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdImportHeader", Convert.ToInt32(id));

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
                    command.CommandText = "[GetImportMasterIncoTerm]";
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
                    command.CommandText = "[GetImportMasterDestination]";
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
                    command.CommandText = "[GetImportMasterEBSCIC]";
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
                    command.CommandText = "[GetImportMasterLoading]";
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

        internal DataTable GetImportMasterShipment(string _conString)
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
                    command.CommandText = "[GetImportMasterShipment]";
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
                    command.CommandText = "[GetImportMasterTOP]";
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

        internal DataTable GetImportMasterCustomClearance(string _conString)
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
                    command.CommandText = "[GetImportMasterCustomClearance]";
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

        internal DataTable GetImportDP(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportDP]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportDPTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportDPTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportClearanceHeader(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportClearanceHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportClearanceHeaderTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportClearanceHeaderTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportClearanceDetail(string Id, string _conString)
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
                    command.CommandText = "[GetImportClearanceDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(Id));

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

        internal DataTable GetImportBalance(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportBalance]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportBalanceTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportBalanceTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportPIHeader(string id, string _conString, string PageNumber,string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportPIHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(id));
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportOutstandingBalance(string Type, string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportOutstandingBalance]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Type", Convert.ToInt32(Type));
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportOutstandingBalanceTotalRow(string Type, string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportOutstandingBalanceTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Type", Convert.ToInt32(Type));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportOutstandingClearance(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportOutstandingClearance]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportOutstandingClearanceTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportOutstandingClearanceTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportOutstandingDownPayment(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportOutstandingDownPayment]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportOutstandingDownPaymentTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportOutstandingDownPaymentTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportPOHeader(string id, string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportPOHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(id));
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportPIDetail(string id, string _conString)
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
                    command.CommandText = "[GetImportDetailPI]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdImportPIHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportPODetail(string id, string _conString)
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
                    command.CommandText = "[GetImportDetailPO]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdImportPOHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportPODetailGL(string id, string _conString)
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
                    command.CommandText = "[GetImportDetailPOGL]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdImportPOHeader", Convert.ToInt32(id));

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

        internal DataTable GetImportPIHeaderStatus(string id, string _conString)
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
                    command.CommandText = "[GetImportPIHeaderStatus]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(id));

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

        internal DataTable GetImportPOHeaderStatus(string id, string _conString)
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
                    command.CommandText = "[GetImportPOHeaderStatus]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(id));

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

        internal DataTable GetImportFile(string Filename, string _conString)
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
                    command.CommandText = "[GetImportFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Filename", Filename);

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

        internal DataTable GetImportFileById(string IdFile, string _conString)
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
                    command.CommandText = "[GetImportFileById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdFile", Convert.ToInt32(IdFile));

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

        internal DataTable GetImportPIFile(string Filename, string _conString)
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
                    command.CommandText = "[GetImportPIFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Filename", Filename);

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

        internal DataTable GetImportFilePIById(string IdFile, string _conString)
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
                    command.CommandText = "[GetImportFilePIById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdFile", Convert.ToInt32(IdFile));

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

        internal DataTable GetImportPOFile(string Filename, string _conString)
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
                    command.CommandText = "[GetImportPOFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Filename", Filename);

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

        internal DataTable GetImportFilePOById(string IdFile, string _conString)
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
                    command.CommandText = "[GetImportFilePOById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdFile", Convert.ToInt32(IdFile));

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

        internal DataTable GetVendorSignature(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetVendorSignature]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetVendorSignatureTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetVendorSignatureTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetUserSignature(string _conString, string PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetUserSignature]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetUserSignatureTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetUserSignatureTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetVendorSignatureById(string Idvendor, string _conString)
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
                    command.CommandText = "[GetVendorSignatureById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdVendor", Idvendor);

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

        internal DataTable GetUserSignatureById(string Username, string _conString)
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
                    command.CommandText = "[GetUserSignatureById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Username", Username);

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

        internal bool EditMasterVendorSignature(QueryModel<ImportDataSupplierSignature> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditMasterVendorSignature]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@FileName", data.Data.Stream.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream.fileSize);
                        command.Parameters.AddWithValue("@PICName", data.Data.PICName);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal bool EditMasterUserSignature(QueryModel<ImportDataUserSignature> data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = true;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[EditMasterUserSignature]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@FileName", data.Data.Stream.fileName);
                        command.Parameters.AddWithValue("@FileType", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@FilePath", data.Data.Stream.filePath);
                        command.Parameters.AddWithValue("@Extension", data.Data.Stream.fileType);
                        command.Parameters.AddWithValue("@Size", data.Data.Stream.fileSize);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.ExecuteNonQuery();

                    }
                    catch (SqlException ex)
                    {
                        conBool = false;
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

        internal DataTable GetImportProgress(string _conString, string PageNumber, string RowsOfPage, string Filter)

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
                    command.CommandText = "[GetImportProgress]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", Convert.ToInt32(PageNumber));
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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

        internal DataTable GetImportProgressExport(string _conString, string idCategory)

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
                    command.CommandText = "[GetImportProgressExport]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@idCategory", idCategory);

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

        internal DataTable GetImportProgressTotalRow(string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[GetImportProgressTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);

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
    }
}
