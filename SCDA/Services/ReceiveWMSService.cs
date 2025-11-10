using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.Stream;
using SCDA.Models.ReceiveWMS;
using System.Reflection;

namespace SCDA.Services
{
    public class ReceiveWMSService
    {

        private static object _lockObject = new object();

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


        #region Get

        internal DataTable GetReceiveWMSHeaderStatus(ReceiveWMSHeader ReceiveWMSHeader, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSHeaderStatus]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Status", ReceiveWMSHeader.Status);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSHeaderPage(ReceiveWMSHeader ReceiveWMSHeader, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSHeaderPage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);
                    command.Parameters.AddWithValue("@Status", ReceiveWMSHeader.Status);
                    command.Parameters.AddWithValue("@PageNumber", ReceiveWMSHeader.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSHeader.Condition);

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

        internal DataTable GetReceiveWMSHeaderPageTotal(ReceiveWMSHeader ReceiveWMSHeader, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSHeaderPageTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);
                    command.Parameters.AddWithValue("@Status", ReceiveWMSHeader.Status);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSHeader.Condition);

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

        internal DataTable GetReceiveWMSSCALETrailerIdPage(ReceiveWMSTrailerData ReceiveWMSTrailerData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALETrailerIdPage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSTrailerData.Warehouse);
                    command.Parameters.AddWithValue("@PageNumber", ReceiveWMSTrailerData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSTrailerData.Condition);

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

        internal DataTable GetReceiveWMSSCALETrailerIdPageTotal(ReceiveWMSTrailerData ReceiveWMSTrailerData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALETrailerIdPageTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSTrailerData.Warehouse);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSTrailerData.Condition);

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

        internal DataTable GetReceiveWMSCheckerByUserPage(ReceiveWMSTrailerData ReceiveWMSTrailerData, string _conString, int RowsOfPage, string Username)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSCheckerByUserPage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSTrailerData.Warehouse);
                    command.Parameters.AddWithValue("@PageNumber", ReceiveWMSTrailerData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSTrailerData.Condition);
                    command.Parameters.AddWithValue("@AuditUserName", Username);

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

        internal DataTable GetReceiveWMSCheckerByUserPageTotal(ReceiveWMSTrailerData ReceiveWMSTrailerData, string _conString, int RowsOfPage, string Username)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSCheckerByUserPageTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSTrailerData.Warehouse);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSTrailerData.Condition);
                    command.Parameters.AddWithValue("@AuditUserName", Username);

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


        internal DataTable GetReceiveWMSHeader(ReceiveWMSHeader ReceiveWMSHeader, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ReceiveHeaderId", ReceiveWMSHeader.ReceiveHeaderId);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSChecker(ReceiveWMSHeader ReceiveWMSHeader, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSChecker]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ReceiveHeaderId", ReceiveWMSHeader.ReceiveHeaderId);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSCheckerByUser(ReceiveWMSHeaderDetail ReceiveWMSHeaderDetail, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSCheckerByUser]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@AuditUserName", ReceiveWMSHeaderDetail.ReceiveWMSHeader.AuditUserName);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeaderDetail.ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSDetail(ReceiveWMSHeader ReceiveWMSHeader, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ReceiveHeaderId", ReceiveWMSHeader.ReceiveHeaderId);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSStatus(string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSStatus]";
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

        internal DataTable GetReceiveWMSBarcode(ReceiveWMSMasterItem Item, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSBarcode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Barcode", Item.Barcode);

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

        internal DataTable GetReceiveWMSHeaderByTrailerId(ReceiveWMSHeader ReceiveWMSHeader, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSHeaderByTrailerId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@TrailerId", ReceiveWMSHeader.TrailerId);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSCheckLicencePlate(ReceiveWMSHeaderDetail ReceiveWMSHeaderDetail, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSCheckLicencePlate]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LicencePlate", ReceiveWMSHeaderDetail.ReceiveWMSChecker.FirstOrDefault().LicencePlate);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeaderDetail.ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSSCALE(ReceiveWMSScaleData ReceiveWMSScale, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALE]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ReceiveHeaderId", ReceiveWMSScale.ReceiveHeaderId);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSScale.LicencePlate);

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

        internal DataTable GetReceiveWMSCheckTrailerId(ReceiveWMSHeader ReceiveWMSHeader, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSCheckTrailerId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@TrailerId", ReceiveWMSHeader.TrailerId);
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);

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

        internal DataTable GetReceiveWMSDetailDownload(ReceiveWMSDetailDownload ReceiveWMSDetailDownload, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSDetailDownload]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSDetailDownload.Warehouse);
                    command.Parameters.AddWithValue("@DateFrom", ReceiveWMSDetailDownload.DateFrom);
                    command.Parameters.AddWithValue("@DateTo", ReceiveWMSDetailDownload.DateTo);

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

        internal DataTable GetReceiveWMSCheckerDownload(ReceiveWMSCheckerDownload ReceiveWMSCheckerDownload, string _conString)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSCheckerDownload]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSCheckerDownload.Warehouse);
                    command.Parameters.AddWithValue("@DateFrom", ReceiveWMSCheckerDownload.DateFrom);
                    command.Parameters.AddWithValue("@DateTo", ReceiveWMSCheckerDownload.DateTo);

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

        internal DataTable GetReceiveWMSSCALEItemUOMNewPage(ReceiveWMSItemUOMData ReceiveWMSItemUOMData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALEItemUOMNewPage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSItemUOMData.ReceiveWMSItemUOM.FirstOrDefault().SiteId);
                    command.Parameters.AddWithValue("@PageNumber", ReceiveWMSItemUOMData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSItemUOMData.Condition);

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

        internal DataTable GetReceiveWMSSCALEItemUOMNewPageTotal(ReceiveWMSItemUOMData ReceiveWMSItemUOMData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALEItemUOMNewPageTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSItemUOMData.ReceiveWMSItemUOM.FirstOrDefault().SiteId);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSItemUOMData.Condition);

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

        internal DataTable ReceiveWMSSCALEItemUOMUpdatePage(ReceiveWMSItemUOMData ReceiveWMSItemUOMData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALEItemUOMUpdatePage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSItemUOMData.ReceiveWMSItemUOM.FirstOrDefault().SiteId);
                    command.Parameters.AddWithValue("@PageNumber", ReceiveWMSItemUOMData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSItemUOMData.Condition);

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

        internal DataTable ReceiveWMSSCALEItemUOMUpdatePageTotal(ReceiveWMSItemUOMData ReceiveWMSItemUOMData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[ReceiveWMS].[GetReceiveWMSSCALEItemUOMUpdatePageTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Warehouse", ReceiveWMSItemUOMData.ReceiveWMSItemUOM.FirstOrDefault().SiteId);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ReceiveWMSItemUOMData.Condition);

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

        #region Insert

        internal DataTable InsertReceiveWMSChecker(ReceiveWMSHeader ReceiveWMSHeader, DataTable ListData, string _conString, string Username)
        {
            lock (_lockObject)
            {
                //bool conBool = false;
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[ReceiveWMS].[InsertReceiveWMSChecker]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DetailData", ListData);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);
                        command.Parameters.AddWithValue("@AuditUserName", Username);

                        //int ret = command.ExecuteNonQuery();

                        //if (ret >= 0)
                        //    conBool = true;

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(data);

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
                return data;
            }
        }

        internal bool InsertReceiveWMSHeaderAndDetail(ReceiveWMSHeader ReceiveWMSHeader, DataTable ListData, string _conString, string Username)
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
                        command.CommandText = "[ReceiveWMS].[InsertReceiveWMSHeaderAndDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DetailData", ListData);
                        command.Parameters.AddWithValue("@ReceiveHeaderId", ReceiveWMSHeader.ReceiveHeaderId);
                        command.Parameters.AddWithValue("@TrailerId", ReceiveWMSHeader.TrailerId);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);
                        command.Parameters.AddWithValue("@WarehouseName", ReceiveWMSHeader.WarehouseName);
                        command.Parameters.AddWithValue("@SourceId", ReceiveWMSHeader.SourceId);
                        command.Parameters.AddWithValue("@SourceName", ReceiveWMSHeader.SourceName);
                        command.Parameters.AddWithValue("@AuditUserName", Username);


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

        internal bool InsertReceiveWMSDetail(ReceiveWMSHeader ReceiveWMSHeader, int InternalReceiptNumber, DataTable ListData, string _conString, string Username)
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
                        command.CommandText = "[ReceiveWMS].[InsertReceiveWMSDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DetailData", ListData);
                        command.Parameters.AddWithValue("@InternalReceiptNumber", InternalReceiptNumber);                  
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);                    
                        command.Parameters.AddWithValue("@AuditUserName", Username);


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

        internal bool InsertReceiveWMSSCALETracking(ReceiveWMSGeneralModel ReceiveWMSGeneralModel, DataTable ListDataTracking, DataTable ListDataTrackingLocate, DataTable ListDataScaleData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand command = new SqlCommand("[ReceiveWMS].[InsertReceiveWMSSCALETracking]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@TrackingData", ListDataTracking);
                            command.Parameters.AddWithValue("@Warehouse", ReceiveWMSGeneralModel.Warehouse);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }

                        using (SqlCommand command = new SqlCommand("[ReceiveWMS].[InsertReceiveWMSSCALETrackingLocate]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@TrackingData", ListDataTrackingLocate);
                            command.Parameters.AddWithValue("@Warehouse", ReceiveWMSGeneralModel.Warehouse);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }

                        using (SqlCommand command = new SqlCommand("[ReceiveWMS].[UpdateReceiveWMSSCALE]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();
                            command.Parameters.AddWithValue("@Warehouse", ReceiveWMSGeneralModel.Warehouse);
                            command.Parameters.AddWithValue("@ReceiveScaleData", ListDataScaleData);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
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

        internal bool InsertReceiveWMSSCALETrailerId(ReceiveWMSTrailer ReceiveWMSTrailer, DataTable ListData, DataTable ListDataTracking, string _conString)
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
                        command.CommandText = "[ReceiveWMS].[InsertReceiveWMSSCALETrailerId]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@TrailerIdData", ListData);
                        command.Parameters.AddWithValue("@TrackingData", ListDataTracking);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSTrailer.Warehouse);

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

        internal bool InsertReceiveWMSSCALEItemUOMNew(ReceiveWMSItemUOMData ReceiveWMSItemUOMData, DataTable ListData, DataTable ListDataTracking, string _conString)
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
                        command.CommandText = "[ReceiveWMS].[InsertReceiveWMSSCALEItemUOMNew]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@UOMNewData", ListData);
                        command.Parameters.AddWithValue("@TrackingData", ListDataTracking);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSItemUOMData.ReceiveWMSItemUOM.FirstOrDefault()?.SiteId ?? string.Empty);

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

        internal bool InsertReceiveWMSSCALEItemUOMUpdate(ReceiveWMSItemUOMData ReceiveWMSItemUOMData, DataTable ListData, DataTable ListDataTracking, string _conString)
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
                        command.CommandText = "[ReceiveWMS].[InsertReceiveWMSSCALEItemUOMUpdate]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@UOMNewData", ListData);
                        command.Parameters.AddWithValue("@TrackingData", ListDataTracking);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSItemUOMData.ReceiveWMSItemUOM.FirstOrDefault()?.SiteId ?? string.Empty);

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

        #region Update

        internal bool UpdateReceiveWMSCheckerStatus(ReceiveWMSHeader ReceiveWMSHeader, ReceiveWMSChecker ReceiveWMSChecker, string _conString, string Username)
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
                        command.CommandText = "[ReceiveWMS].[UpdateReceiveWMSCheckerStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@ReceiveCheckerHeaderId", ReceiveWMSChecker.ReceiveCheckerHeaderId);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);
                        command.Parameters.AddWithValue("@Status", ReceiveWMSChecker.Status);
                        command.Parameters.AddWithValue("@AuditUserName", Username);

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

        internal bool UpdateReceiveWMSHeaderStatus(ReceiveWMSHeader ReceiveWMSHeader, string _conString, string Username)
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
                        command.CommandText = "[ReceiveWMS].[UpdateReceiveWMSHeaderStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@ReceiveHeaderId", ReceiveWMSHeader.ReceiveHeaderId);
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeader.Warehouse);
                        command.Parameters.AddWithValue("@Status", ReceiveWMSHeader.Status);
                        command.Parameters.AddWithValue("@AuditUserName", Username);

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

        internal bool UpdateReceiveWMSDetail(ReceiveWMSHeaderDetail ReceiveWMSHeaderDetail,  DataTable ListData, string _conString, string Username)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand command = new SqlCommand("[ReceiveWMS].[UpdateReceiveWMSDetail]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.Clear();
                            command.Parameters.AddWithValue("@ReceiveDetailId", ReceiveWMSHeaderDetail.ReceiveWMSDetail.FirstOrDefault().ReceiveDetailId);
                            command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeaderDetail.ReceiveWMSHeader.Warehouse);
                            command.Parameters.AddWithValue("@TotalQty", ReceiveWMSHeaderDetail.ReceiveWMSDetail.FirstOrDefault().TotalQty);
                            command.Parameters.AddWithValue("@OpenQty", ReceiveWMSHeaderDetail.ReceiveWMSDetail.FirstOrDefault().OpenQty);
                            command.Parameters.AddWithValue("@ReceivedQty", ReceiveWMSHeaderDetail.ReceiveWMSDetail.FirstOrDefault().ReceivedQty);
                            command.Parameters.AddWithValue("@Status", ReceiveWMSHeaderDetail.ReceiveWMSDetail.FirstOrDefault().Status);
                            command.Parameters.AddWithValue("@Remarks", ReceiveWMSHeaderDetail.ReceiveWMSDetail.FirstOrDefault().Remarks);
                            command.Parameters.AddWithValue("@AuditUserName", Username);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }

                        using (SqlCommand command = new SqlCommand("[ReceiveWMS].[InsertReceiveWMSDetailTracking]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@TrackingData", ListData);
                            command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeaderDetail.ReceiveWMSHeader.Warehouse);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }


                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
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

        internal bool UpdateReceiveWMSDetailStatus(ReceiveWMSHeaderDetail ReceiveWMSHeaderDetail, DataTable ListData, string _conString, string Username)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        foreach (var valData in ReceiveWMSHeaderDetail.ReceiveWMSDetail)
                        {
                            using (SqlCommand command = new SqlCommand("[ReceiveWMS].[UpdateReceiveWMSDetailStatus]", con, transaction))
                            {
                                command.CommandType = CommandType.StoredProcedure;
                                command.CommandTimeout = 1000;
                                command.Parameters.Clear();

                                command.Parameters.Clear();
                                command.Parameters.AddWithValue("@ReceiveDetailId", valData.ReceiveDetailId);
                                command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeaderDetail.ReceiveWMSHeader.Warehouse);
                                command.Parameters.AddWithValue("@Status", valData.Status);
                                command.Parameters.AddWithValue("@Remarks", valData.Remarks);
                                command.Parameters.AddWithValue("@AuditUserName", Username);

                                int ret = command.ExecuteNonQuery();

                                if (ret >= 0)
                                    conBool = true;
                            }
                        }

                        using (SqlCommand command = new SqlCommand("[ReceiveWMS].[InsertReceiveWMSDetailTracking]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@TrackingData", ListData);
                            command.Parameters.AddWithValue("@Warehouse", ReceiveWMSHeaderDetail.ReceiveWMSHeader.Warehouse);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }


                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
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

        internal bool UpdateReceiveWMSSCALEStatus(ReceiveWMSGeneralModel ReceiveWMSGeneralModel, string _conString, string Username)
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
                        command.CommandText = "[ReceiveWMS].[UpdateReceiveWMSSCALEStatus]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSGeneralModel.Warehouse);
                        command.Parameters.AddWithValue("@ReceiveScaleId", ReceiveWMSGeneralModel.ReceiveWMSScaleData.FirstOrDefault().ReceiveScaleId);
                        command.Parameters.AddWithValue("@Status", ReceiveWMSGeneralModel.ReceiveWMSScaleData.FirstOrDefault().Status);
                        command.Parameters.AddWithValue("@AuditUserName", Username);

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

        internal bool UpdateReceiveWMSSCALE(ReceiveWMSGeneralModel ReceiveWMSGeneralModel, DataTable ListDataScaleData, string _conString, string Username)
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
                        command.CommandText = "[ReceiveWMS].[UpdateReceiveWMSSCALE]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Warehouse", ReceiveWMSGeneralModel.Warehouse);
                        command.Parameters.AddWithValue("@ReceiveScaleData", ListDataScaleData);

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

    }
}
