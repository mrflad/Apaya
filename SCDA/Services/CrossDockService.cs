using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.CrossDock;
using System.Reflection;

namespace SCDA.Services
{
    public class CrossDockService
    {
        private static object _lockObject = new object();

        #region Utility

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

        #endregion

        #region Insert

        internal bool InsertCrossDockHeader(QueryModel<CrossDockHeaderData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CrossDock].[InsertCrossDockHeader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockHeader.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockHeader.FromSiteName);
                        command.Parameters.AddWithValue("@VendorCode", data.Data.CrossDockHeader.VendorCode);
                        command.Parameters.AddWithValue("@VendorName", data.Data.CrossDockHeader.VendorName);
                        command.Parameters.AddWithValue("@ToSiteId", data.Data.CrossDockHeader.ToSiteId);
                        command.Parameters.AddWithValue("@ToSiteName", data.Data.CrossDockHeader.ToSiteName);
                        command.Parameters.AddWithValue("@NoLMVendor", data.Data.CrossDockHeader.NoLMVendor);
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

        internal bool InsertCrossDockInbondDetail(QueryModel<CrossDockInbondDetailData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CrossDock].[InsertCrossDockInbondDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockInbondDetail.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockInbondDetail.FromSiteName);
                        command.Parameters.AddWithValue("@CrossDockHeaderId", data.Data.CrossDockInbondDetail.CrossDockHeaderId);
                        command.Parameters.AddWithValue("@NoKoli", data.Data.CrossDockInbondDetail.NoKoli);
                        command.Parameters.AddWithValue("@Type", data.Data.CrossDockInbondDetail.Type);
                        command.Parameters.AddWithValue("@Berat", data.Data.CrossDockInbondDetail.Berat);
                        command.Parameters.AddWithValue("@Panjang", data.Data.CrossDockInbondDetail.Panjang);
                        command.Parameters.AddWithValue("@Lebar", data.Data.CrossDockInbondDetail.Lebar);
                        command.Parameters.AddWithValue("@Tinggi", data.Data.CrossDockInbondDetail.Tinggi);
                        command.Parameters.AddWithValue("@Kubikasi", data.Data.CrossDockInbondDetail.Kubikasi);
                        command.Parameters.AddWithValue("@Total", data.Data.CrossDockInbondDetail.Total);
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

        internal bool InsertCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetailData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CrossDock].[InsertCrossDockOutbondDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockOutbondDetail.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockOutbondDetail.FromSiteName);
                        command.Parameters.AddWithValue("@CrossDockInbondDetailId", data.Data.CrossDockOutbondDetail.CrossDockInbondDetailId);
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

        internal bool InsertCrossDockTransitInbondDetail(QueryModel<CrossDockHeaderTransitData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CrossDock].[InsertCrossDockTransitInbondDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockHeaderTransit.FromSiteId);
                        command.Parameters.AddWithValue("@ToSite", data.Data.CrossDockHeaderTransit.ToSiteId);
                        command.Parameters.AddWithValue("@ToSiteName", data.Data.CrossDockHeaderTransit.ToSiteName);
                        command.Parameters.AddWithValue("@CrossDockInbondDetailId", data.Data.CrossDockHeaderTransit.CrossDockInbondDetailId);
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

        internal bool InsertCrossDockTransitOutbondDetail(QueryModel<CrossDockHeaderTransitData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CrossDock].[InsertCrossDockTransitOutbondDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", ListData);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockHeaderTransit.FromSiteId);
                        command.Parameters.AddWithValue("@ToSite", data.Data.CrossDockHeaderTransit.ToSiteId);
                        command.Parameters.AddWithValue("@ToSiteName", data.Data.CrossDockHeaderTransit.ToSiteName);
                        command.Parameters.AddWithValue("@CrossDockInbondDetailId", data.Data.CrossDockHeaderTransit.CrossDockInbondDetailId);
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

        #region Update

        internal bool UpdateCrossDockHeader(QueryModel<CrossDockHeaderData> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockHeader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockHeader.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockHeader.FromSiteName);
                        command.Parameters.AddWithValue("@CrossDockHeaderId", data.Data.CrossDockHeader.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.CrossDockHeader.IdStatus);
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

        internal bool UpdateCrossDockInbondDetail(QueryModel<CrossDockInbondDetailData> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockInbondDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockInbondDetail.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockInbondDetail.FromSiteName);
                        command.Parameters.AddWithValue("@CrossDockInbondDetailId", data.Data.CrossDockInbondDetail.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.CrossDockInbondDetail.IdStatus);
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

        internal bool UpdateCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetailData> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockOutbondDetail]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockOutbondDetail.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockOutbondDetail.FromSiteName);
                        command.Parameters.AddWithValue("@CrossDockOutbondDetailId", data.Data.CrossDockOutbondDetail.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.CrossDockOutbondDetail.IdStatus);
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

        internal bool UpdateCrossDockHeaderDelivery(QueryModel<CrossDockHeaderDelivery> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockHeaderDelivery]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.FromSiteName);
                        command.Parameters.AddWithValue("@ToTransitId", data.Data.ToTransitId);
                        command.Parameters.AddWithValue("@ToTransiteName", data.Data.ToTransiteName);
                        command.Parameters.AddWithValue("@NoLM", data.Data.NoLM);
                        command.Parameters.AddWithValue("@CrossDockHeaderId", data.Data.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.IdStatus);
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

        internal bool UpdateCrossDockHeaderTransit(QueryModel<CrossDockHeaderData> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockHeaderTransit]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockHeader.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockHeader.FromSiteName);
                        command.Parameters.AddWithValue("@ToTransitId", data.Data.CrossDockHeader.ToSiteId);
                        command.Parameters.AddWithValue("@ToTransiteName", data.Data.CrossDockHeader.ToSiteName);
                        command.Parameters.AddWithValue("@CrossDockHeaderId", data.Data.CrossDockHeader.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.CrossDockHeader.IdStatus);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@ToSiteId", data.Data.CrossDockHeader.ToSiteId);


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

        internal bool UpdateCrossDockHeaderDeliveryTransit(QueryModel<CrossDockHeaderDeliveryTransit> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockHeaderDeliveryTransit]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@OriginalFromSiteId", data.Data.OriginalFromSiteId);
                        command.Parameters.AddWithValue("@OriginalFromSiteName", data.Data.OriginalFromSiteName);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.FromSiteName);
                        command.Parameters.AddWithValue("@ToTransitId", data.Data.ToTransitId);
                        command.Parameters.AddWithValue("@ToTransiteName", data.Data.ToTransiteName);
                        command.Parameters.AddWithValue("@NoLM", data.Data.NoLM);
                        command.Parameters.AddWithValue("@CrossDockHeaderId", data.Data.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.IdStatus);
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

        internal bool UpdateCrossDockInbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockInbondDetailTransit]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.FromSiteName);
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.IdStatus);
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

        internal bool UpdateCrossDockOutbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockOutbondDetailTransit]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.FromSiteName);
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@IdStatus", data.Data.IdStatus);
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

        internal bool UpdateCrossDockKoliInbond(QueryModel<CrossDockInbondDetailData> data, DataTable ListData, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockKoliInbond]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockInbondDetail.FromSiteId); 
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.CrossDockInbondDetail.FromSiteName); 
                        command.Parameters.AddWithValue("@CrossDockInbondDetailId", data.Data.CrossDockInbondDetail.Id); 
                        command.Parameters.AddWithValue("@Berat", data.Data.CrossDockInbondDetail.Berat);
                        command.Parameters.AddWithValue("@Panjang", data.Data.CrossDockInbondDetail.Panjang);
                        command.Parameters.AddWithValue("@Lebar", data.Data.CrossDockInbondDetail.Lebar);
                        command.Parameters.AddWithValue("@Tinggi", data.Data.CrossDockInbondDetail.Tinggi);
                        command.Parameters.AddWithValue("@Kubikasi", data.Data.CrossDockInbondDetail.Kubikasi);
                        command.Parameters.AddWithValue("@Total", data.Data.CrossDockInbondDetail.Total);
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
        
        internal bool UpdateCrossDockVendor(QueryModel<CrossDockVendor> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockVendor]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();

                        command.Parameters.AddWithValue("@IdVendor", data.Data.IdVendor);
                        command.Parameters.AddWithValue("@VendorName", data.Data.VendorName);
                        command.Parameters.AddWithValue("@Type", data.Data.Type);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@Discount", data.Data.Discount);
                        command.Parameters.AddWithValue("@Action", data.Data.OriginalIdVendor);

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

        internal bool UpdateVendorCrossDockHeader(QueryModel<CrossDockHeaderData> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateVendorCrossDockHeader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdCode", data.Data.CrossDockHeader.IdCode);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.CrossDockHeader.FromSiteId);
                        command.Parameters.AddWithValue("@VendorCode", data.Data.CrossDockHeader.VendorCode);
                        command.Parameters.AddWithValue("@VendorName", data.Data.CrossDockHeader.VendorName);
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
        internal bool UpdateCrossDockPrice(QueryModel<CrossDockPrice> data, string _conString)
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
                        command.CommandText = "[CrossDock].[UpdateCrossDockPrice]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Id", data.Data.Id);
                        command.Parameters.AddWithValue("@FromSiteId", data.Data.FromSiteId);
                        command.Parameters.AddWithValue("@FromSiteName", data.Data.FromSiteName);
                        command.Parameters.AddWithValue("@ToSiteId", data.Data.ToSiteId);
                        command.Parameters.AddWithValue("@ToSiteName", data.Data.ToSiteName);
                        command.Parameters.AddWithValue("@PriceKg", data.Data.PriceKg);
                        command.Parameters.AddWithValue("@PriceM3", data.Data.PriceM3);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@Action", data.Data.Action);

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

        internal DataTable GetCrossDockHeader(string _conString, CrossDockHeaderData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@IdStatus", CrossDockHeaderData.CrossDockHeader.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", CrossDockHeaderData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);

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

        internal DataTable GetCrossDockHeaderTotalRow(string _conString, CrossDockHeaderData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@IdStatus", CrossDockHeaderData.CrossDockHeader.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);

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

        internal DataTable GetCrossDockHeaderId(string _conString, CrossDockHeaderData CrossDockHeaderData)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", CrossDockHeaderData.CrossDockHeader.Id);
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);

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

        internal DataTable GetCrossDockHeaderTransit(string _conString, CrossDockHeaderData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderTransit]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@IdStatus", CrossDockHeaderData.CrossDockHeader.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", CrossDockHeaderData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);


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

        internal DataTable GetCrossDockHeaderTransitTotalRow(string _conString, CrossDockHeaderData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderTransitTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@IdStatus", CrossDockHeaderData.CrossDockHeader.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);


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

        internal DataTable GetCrossDockHeaderIdCode(string _conString, CrossDockHeaderData CrossDockHeaderData)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderIdCode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdCode", CrossDockHeaderData.CrossDockHeader.IdCode);
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);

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

        internal DataTable GetCrossDockHeaderTR(string _conString, CrossDockHeaderData CrossDockHeaderData)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderTR]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", CrossDockHeaderData.CrossDockHeader.Id);
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);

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

        internal DataTable GetCrossDockHeaderTracking(string _conString, CrossDockHeaderData CrossDockHeaderData)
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
                    command.CommandText = "[CrossDock].[GetCrossDockHeaderTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", CrossDockHeaderData.CrossDockHeader.Id);
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);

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

        internal DataTable GetCrossDockInbondDetail(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockInbondDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Id", CrossDockInbondDetail.CrossDockHeaderId);
                    command.Parameters.AddWithValue("@IdSite", CrossDockInbondDetail.FromSiteId);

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

        internal DataTable GetCrossDockInbondDetailNoKoli(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockInbondDetailNoKoli]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@NoKoli", CrossDockInbondDetail.NoKoli); //KL1006220251111110249
                    command.Parameters.AddWithValue("@IdSite", CrossDockInbondDetail.FromSiteId); //10062
                    command.Parameters.AddWithValue("@IdStatus", CrossDockInbondDetail.IdStatus); //5
                    command.Parameters.AddWithValue("@Lokasi", CrossDockInbondDetail.SourceSiteId); //10062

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

        internal DataTable GetCrossDockInbondDetailFile(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockInbondDetailFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockInbondDetailId", CrossDockInbondDetail.Id);
                    command.Parameters.AddWithValue("@IdSite", CrossDockInbondDetail.FromSiteId);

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

        internal DataTable GetCrossDockOutbondDetailFile(string _conString, CrossDockOutbondDetail CrossDockOutbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockOutbondDetailFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockOutbondDetailId", CrossDockOutbondDetail.Id);
                    command.Parameters.AddWithValue("@IdSite", CrossDockOutbondDetail.FromSiteId);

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

        internal DataTable GetCrossDockAllFiles(string _conString, CrossDockHeader CrossDockHeader)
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
                    command.CommandText = "[CrossDock].[GetCrossDockAllFiles]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockHeaderId", CrossDockHeader.Id);
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeader.FromSiteId);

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

        internal DataTable GetCrossDockOutbondDetail(string _conString, CrossDockOutbondDetail CrossDockOutbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockOutbondDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockInbondDetailId", CrossDockOutbondDetail.CrossDockInbondDetailId);
                    command.Parameters.AddWithValue("@IdSite", CrossDockOutbondDetail.FromSiteId);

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

        internal DataTable GetCrossDockOutbondDetailByCrossDockID(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockOutbondDetailByCrossDockID]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockHeaderId", CrossDockInbondDetail.CrossDockHeaderId);
                    command.Parameters.AddWithValue("@IdSite", CrossDockInbondDetail.FromSiteId);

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

        internal DataTable GetCrossDockTransitInbondDetailByCrossDockID(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockTransitInbondDetailByCrossDockID]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockHeaderId", CrossDockInbondDetail.CrossDockHeaderId);
                    command.Parameters.AddWithValue("@FromSiteId", CrossDockInbondDetail.FromSiteId);
                    command.Parameters.AddWithValue("@SourceSiteId", CrossDockInbondDetail.SourceSiteId);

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

        internal DataTable GetCrossDockTransitInboundDetail(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockTransitInboundDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockInbondDetailId", CrossDockInbondDetail.Id);
                    command.Parameters.AddWithValue("@FromSite", CrossDockInbondDetail.FromSiteId);
                    command.Parameters.AddWithValue("@IdSite", CrossDockInbondDetail.SourceSiteId);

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

        internal DataTable GetCrossDockTransitOutbondDetail(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockTransitOutbondDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockInbondDetailId", CrossDockInbondDetail.Id);
                    command.Parameters.AddWithValue("@FromSite", CrossDockInbondDetail.FromSiteId);
                    command.Parameters.AddWithValue("@IdSite", CrossDockInbondDetail.SourceSiteId);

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

        internal DataTable GetCrossDockTransitOutbondDetailByCrossDockID(string _conString, CrossDockInbondDetail CrossDockInbondDetail)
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
                    command.CommandText = "[CrossDock].[GetCrossDockTransitOutbondDetailByCrossDockID]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@CrossDockHeaderId", CrossDockInbondDetail.CrossDockHeaderId);
                    command.Parameters.AddWithValue("@FromSiteId", CrossDockInbondDetail.FromSiteId);
                    command.Parameters.AddWithValue("@SourceSiteId", CrossDockInbondDetail.SourceSiteId);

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

        internal DataTable GetCrossDockVendor(string _conString)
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
                    command.CommandText = "[CrossDock].[GetCrossDockVendor]";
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

        internal DataTable GetCrossDockPrice(string _conString, CrossDockHeaderData CrossDockHeaderData)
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
                    command.CommandText = "[CrossDock].[GetCrossDockPrice]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSiteId", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@ToSiteId", CrossDockHeaderData.CrossDockHeader.ToSiteId);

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

        internal DataTable GetCrossDockSummary(string _conString, CrossDockHeaderData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockSummary]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@PageNumber", CrossDockHeaderData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);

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

        internal DataTable GetCrossDockSummaryTotalRow(string _conString, CrossDockHeaderData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockSummaryTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeaderData.CrossDockHeader.FromSiteId);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);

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

        internal DataTable GetCrossDockData(string _conString, CrossDockHeaderData CrossDockHeader)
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
                    command.CommandText = "[CrossDock].[GetCrossDockData]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", CrossDockHeader.CrossDockHeader.FromSiteId);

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

        internal DataTable GetCrossDockVendorData(string _conString, CrossDockVendorData CrossDockVendorData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockVendorDetail]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                   
                    command.Parameters.AddWithValue("@PageNumber", CrossDockVendorData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockVendorData.Condition);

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

        internal DataTable GetCrossDockVendorTotalRow(string _conString, CrossDockVendorData CrossDockHeaderData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockVendorDetailTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                  
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockHeaderData.Condition);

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
        internal DataTable GetCrossDockPriceData(string _conString, CrossDockPriceData CrossDockPriceData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockPriceData]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@PageNumber", CrossDockPriceData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockPriceData.Condition);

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

        internal DataTable GetCrossDockPriceTotalRow(string _conString, CrossDockPriceData CrossDockPriceData, int RowsOfPage)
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
                    command.CommandText = "[CrossDock].[GetCrossDockPriceTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", CrossDockPriceData.Condition);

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

        #region Download
        internal DataTable CrossDockDownloadReportYear(string _conString, reqCrossDockDownloadReportYear data)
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
                    command.CommandText = "[CrossDock].[CrossDockDownloadReportYear]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdCode", data.IdCode);
                    command.Parameters.AddWithValue("@year", data.Year);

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
        internal DataTable CrossDockDownloadOTSReportYear(string _conString, reqCrossDockDownloadReportYear data)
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
                    command.CommandText = "[CrossDock].[CrossDockDownloadOTSReportYear]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdSite", data.IdCode);
                    command.Parameters.AddWithValue("@year", data.Year);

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

    }

}
