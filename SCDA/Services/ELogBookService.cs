using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.Stream;
using SCDA.Models.ELogBook;
using System.Reflection;
using System.Reflection.PortableExecutable;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net.NetworkInformation;

namespace SCDA.Services
{
    public class ELogBookService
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

        public DataTable ListToDataTable<T>(List<T> list, string auditUser, string auditAction, DateTime auditDate, string _tableName)
        {
            DataTable dt = new DataTable(_tableName);

            foreach (PropertyInfo info in typeof(T).GetProperties())
            {
                dt.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
            }

            foreach (T t in list)
            {
                DataRow row = dt.NewRow();

                foreach (PropertyInfo info in typeof(T).GetProperties())
                {
                    row[info.Name] = info.GetValue(t, null) ?? DBNull.Value;
                }

                dt.Rows.Add(row);
            }
            return dt;

        }

        internal DataTable GetCategoryDetail(string _conString, string IdIdCategoryHeader, string Area)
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
                    command.CommandText = "[ELogBook].[GetLogBookCategoryDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdCategoryHeader", Convert.ToInt32(IdIdCategoryHeader));
                    command.Parameters.AddWithValue("@Area", Convert.ToInt32(Area));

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

        internal DataTable GetCategoryHeader(string _conString, string IdType, string Area)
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
                    command.CommandText = "[ELogBook].[GetLogBookCategoryHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdType", Convert.ToInt32(IdType));
                    command.Parameters.AddWithValue("@Area", Convert.ToInt32(Area));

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

        internal DataTable GetLogBookSiteArea(string _conString, string IdSite)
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
                    command.CommandText = "[ELogBook].[GetLogBookSiteArea]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", Convert.ToInt32(IdSite));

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

        internal DataTable GetLogBookSite(string _conString)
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
                    command.CommandText = "[ELogBook].[GetLogBookSite]";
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

        internal DataTable GetDivision(string _conString, string IdEventOption)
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
                    command.CommandText = "[ELogBook].[GetLogBookDivision]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdEventOption", Convert.ToInt32(IdEventOption));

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

        internal DataTable GetInformationSource(string _conString)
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
                    command.CommandText = "[ELogBook].[GetLogBookInformationSource]";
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

        internal DataTable GetLocation(string _conString, string Area)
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
                    command.CommandText = "[ELogBook].[GetLogBookLocation]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Area", Convert.ToInt32(Area));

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

        internal DataTable GetPosition(string _conString, string IdEventOption)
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
                    command.CommandText = "[ELogBook].[GetLogBookPosition]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdEventOption", Convert.ToInt32(IdEventOption));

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

        internal DataTable GetType(string _conString)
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
                    command.CommandText = "[ELogBook].[GetLogBookType]";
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

        internal DataTable GetLogBookStatus(string _conString)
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
                    command.CommandText = "[ELogBook].[GetLogBookStatus]";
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

        internal DataTable GetEventOption(string _conString)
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
                    command.CommandText = "[ELogBook].[GetLogBookEventOption]";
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

        internal DataTable GetLogBook(string _conString, int idSite, int idStatus, int PageNumber, string RowsOfPage, string Filter)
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
                    command.CommandText = "[ELogBook].[GetLogBook]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", idSite);
                    command.Parameters.AddWithValue("@IdStatus", idStatus);
                    command.Parameters.AddWithValue("@PageNumber", PageNumber);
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

        internal DataTable GetLogBookDashboard(string _conString, int idSite, int Year)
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
                    command.CommandText = "[ELogBook].[GetLogBookDashboard]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", idSite);
                    command.Parameters.AddWithValue("@Year", Year);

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

        internal DataTable GetLogBookYear(string _conString, string idSite)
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
                    command.CommandText = "[ELogBook].[GetLogBookYear]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", Convert.ToInt32(idSite));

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

        internal DataTable GetLogBookTotalRow(int idSite, int idStatus, string _conString, string RowsOfPage, string Filter)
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
                    command.CommandText = "[ELogBook].[GetLogBookTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", idSite);
                    command.Parameters.AddWithValue("@IdStatus", idStatus);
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

        internal DataTable GetLogBookALL(string _conString, int PageNumber, string RowsOfPage, string Filter, int IdStatus)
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
                    command.CommandText = "[ELogBook].[GetLogBookALL]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);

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

        internal DataTable GetLogBookALLTotalRow(string _conString, string RowsOfPage, string Filter, int IdStatus)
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
                    command.CommandText = "[ELogBook].[GetLogBookALLTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", Convert.ToInt32(RowsOfPage));
                    command.Parameters.AddWithValue("@Condition", Filter);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);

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

        internal DataTable GetLogBookDetail(string _conString, string idSite, string Id)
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
                    command.CommandText = "[ELogBook].[GetLogBookDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", Convert.ToInt32(idSite));
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(Id));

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

        internal DataTable GetLogBookTracking(string _conString, string idSite, string Id)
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
                    command.CommandText = "[ELogBook].[GetLogBookTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(Id));
                    command.Parameters.AddWithValue("@IdSite", Convert.ToInt32(idSite));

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

        internal DataTable GetLogBookFile(string _conString, string idSite, string Id)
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
                    command.CommandText = "[ELogBook].[GetLogBookFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", Convert.ToInt32(Id));
                    command.Parameters.AddWithValue("@IdSite", Convert.ToInt32(idSite));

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

        internal bool InsertLogBook(QueryModel<LogBookData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[ELogBook].[InsertLogBook]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@idSite", data.Data.LogBook.IdSite);
                        command.Parameters.AddWithValue("@SiteName", data.Data.LogBook.SiteName);
                        command.Parameters.AddWithValue("@EventDetail", data.Data.LogBook.EventDetail);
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

        internal bool UpdateLogBookClosed(QueryModel<LogBook> data, string _conString)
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
                        command.CommandText = "[ELogBook].[UpdateLogBookClosed]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdSite", data.Data.IdSite);
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@EventDate", data.Data.EventDate);
                        command.Parameters.AddWithValue("@EventTime", data.Data.EventTime);
                        command.Parameters.AddWithValue("@IdLocation", data.Data.IdLocation);
                        command.Parameters.AddWithValue("@IdType", data.Data.IdType);
                        command.Parameters.AddWithValue("@IdCategoryHeader", data.Data.IdCategoryHeader);
                        command.Parameters.AddWithValue("@IdCategoryDetail", data.Data.IdCategoryDetail);
                        command.Parameters.AddWithValue("@IdPosition", data.Data.IdPosition);
                        command.Parameters.AddWithValue("@IdDivision", data.Data.IdDivision);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
                        command.Parameters.AddWithValue("@IdInformationSource", data.Data.IdInformationSource);
                        command.Parameters.AddWithValue("@IdEventOption", data.Data.IdEventOption);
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

        internal bool UpdateLogBookRejected(QueryModel<LogBook> data, string _conString)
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
                        command.CommandText = "[ELogBook].[UpdateLogBookRejected]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdSite", data.Data.IdSite);
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@Remark", data.Data.Remark);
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

        internal DataTable GetLogBookExport(string _conString, QueryModel<LogBook> LogBook)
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
                    command.CommandText = "[ELogBook].[GetLogBookExport]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", LogBook.Data.IdSite);
                    command.Parameters.AddWithValue("@DateFrom", LogBook.Data.EventDate);
                    command.Parameters.AddWithValue("@DateTo", LogBook.Data.EventTime);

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

        internal DataTable GetLogBookExportALL(string _conString, QueryModel<LogBook> LogBook)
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
                    command.CommandText = "[ELogBook].[GetLogBookExportALL]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DateFrom", LogBook.Data.EventDate);
                    command.Parameters.AddWithValue("@DateTo", LogBook.Data.EventTime);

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
