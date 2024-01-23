using System;
using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using SCDA.Models.Piditi;

namespace SCDA.Services
{

    public class PiditiDAService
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

        internal DataTable GetReconciledDC(string _conString, string departureSite, string WaveNumbers)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetReconciledDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@DepartureSite", departureSite);
                command.Parameters.AddWithValue("@WaveNumbers", WaveNumbers);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetReconciledDCHeader(string _conString, string departureSite, string initials)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetReconciledDCHeader]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@DepartureSite", departureSite);
                command.Parameters.AddWithValue("@Initials", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetItemDetailsByBarcode(string _conString, Int64 barcode, string initials)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetItemDetailsByBarcode]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@Barcode", barcode);
                command.Parameters.AddWithValue("@Initial", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetItemDetailsToko(string _conString, Int64 barcode, string noKoli)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetItemDetailsToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@Barcode", barcode);
                command.Parameters.AddWithValue("@NoKoli", noKoli);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal void InsertHeaderAndDetailPicklist(string _conString, List<DetailPicklist> details)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertHeaderAndDetailPicklist]", con);
                command.CommandType = CommandType.StoredProcedure;
                //command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                DataTable dtDetails = new DataTable();

                dtDetails.Columns.Add("InternalShipmentLineNumber", typeof(int));
                dtDetails.Columns.Add("InternalShipmentNumber", typeof(int));
                dtDetails.Columns.Add("ShipmentId", typeof(string));
                dtDetails.Columns.Add("TypeTr", typeof(string));
                dtDetails.Columns.Add("WaveNumber", typeof(int));
                dtDetails.Columns.Add("ToSiteId", typeof(int));
                dtDetails.Columns.Add("ToSiteName", typeof(string));

                dtDetails.Columns.Add("ItemNo", typeof(string));
                dtDetails.Columns.Add("Description", typeof(string));
                dtDetails.Columns.Add("Lottable2", typeof(string));
                dtDetails.Columns.Add("TotalQty", typeof(decimal));
                dtDetails.Columns.Add("UOM", typeof(string));
                dtDetails.Columns.Add("Weight", typeof(decimal));
                dtDetails.Columns.Add("Comment", typeof(string));

                foreach (var detail in details)
                {
                    dtDetails.Rows.Add(

                        detail.InternalShipmentLineNumber,
                        detail.InternalShipmentNumber,
                        detail.ShipmentId,
                        detail.TypeTr,
                        detail.WaveNumber,
                        detail.ToSiteId,
                        detail.ToSiteName,

                        detail.ItemNo,
                        detail.Description,
                        detail.Lottable2,
                        detail.TotalQty,
                        detail.UOM,
                        detail.Weight,
                        detail.Comment);
                }

                SqlParameter paramDetails = new SqlParameter("@DataDetailPicklist", SqlDbType.Structured)
                {
                    TypeName = "Piditi.DetailPicklist",
                    Value = dtDetails
                };
                command.Parameters.Add(paramDetails);


                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }
        }

        public static DataTable ListToDataTable<T>(List<T> list, string _tableName)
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

        internal void InsertHeaderAndDetailDataDC(string _conString, HeaderDataDC header, List<DetailDataDC> details)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertHeaderAndDetailDataDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });

                DataTable dtDetails = new DataTable();
                dtDetails.Columns.Add("ItemNo", typeof(string));
                dtDetails.Columns.Add("Description", typeof(string));
                dtDetails.Columns.Add("Lottable2", typeof(string));
                dtDetails.Columns.Add("TotalQty", typeof(decimal));

                foreach (var detail in details)
                {
                    dtDetails.Rows.Add(
                        detail.ItemNo,
                        detail.Description,
                        detail.Lottable2,
                        detail.TotalQty);
                }

                SqlParameter paramDetails = new SqlParameter("@DataDetailDataDC", SqlDbType.Structured)
                {
                    TypeName = "[Piditi].DetailDataDC",
                    Value = dtDetails
                };
                command.Parameters.Add(paramDetails);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("QTY Tidak boleh lebih besar dari yang ada di DetailPicklist"))
                    {
                        throw new InvalidOperationException("Error validasi TotalQty: " + ex.Message, ex);
                    }
                    else
                    {
                        // Untuk memberikan informasi lebih rinci tentang error yang terjadi
                        string additionalInfo = $"Error occurred in stored procedure [Piditi].[InsertHeaderAndDetailDataDC]: {ex.Message}";
                        throw new InvalidOperationException(additionalInfo, ex);
                    }
                }
                finally
                {
                    con.Close();
                }
            }
        }


        public bool InsertHeaderAndDetailDataToko(string _conString, HeaderDataToko header, List<DetailToko> details)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertHeaderAndDetailDataToko]", con);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@NoKoli", header.NoKoli);
                command.Parameters.AddWithValue("@DepartureSite", header.DepartureSite);
                command.Parameters.AddWithValue("@DepartureSiteName", header.DepartureSiteName);
                command.Parameters.AddWithValue("@WaveNumber", header.WaveNumber);
                command.Parameters.AddWithValue("@AuditUsername", header.AuditUsername);
                command.Parameters.AddWithValue("@AuditDateTime", header.AuditDateTime);
                command.Parameters.AddWithValue("@AuditActivity", header.AuditActivity);

                // Membuat DataTable untuk detail
                DataTable dtDetail = new DataTable();
                dtDetail.Columns.Add("ItemNo", typeof(decimal));
                dtDetail.Columns.Add("Description", typeof(string));
                dtDetail.Columns.Add("TotalQty", typeof(decimal));

                foreach (var detail in details)
                {
                    dtDetail.Rows.Add(detail.ItemNo, detail.Description, detail.TotalQty);
                }

                command.Parameters.AddWithValue("@DetailDataToko", dtDetail);

                try
                {
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Handle exception
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal DataTable GetHeaderPicklistToko(string _conString, decimal toSiteId)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHeaderPicklistToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@ToSiteId", toSiteId);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        public DataTable GetHeaderPicklist(string _conString, Int16 departureSite)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHeaderPicklist]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@DepartureSite", departureSite);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        public DataTable GetDetailPicklist(string _conString, int idHeaderPicklist)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailPicklist]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@IdHeaderPicklist", idHeaderPicklist);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetHeaderDataDC(string _conString, decimal departureSite)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHeaderDataDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@DepartureSite", departureSite);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetDetailDataDC(string _conString, int idHeaderDataDc)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailDataDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@IdHeaderDataDc", idHeaderDataDc);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetHeaderDataToko(string _conString, decimal departureSite)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHeaderDataToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@DepartureSite", departureSite);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetDetailDataToko(string _conString, int idHeaderDataToko)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailDataToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@IdHeaderDataToko", idHeaderDataToko);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetDetailDataByItemNoAndWaveNumber(string _conString, decimal itemNo, string initials)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailDataByItemNoAndWaveNumber]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@ItemNo", itemNo);
                command.Parameters.AddWithValue("@Initials", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetDataByWaveNumber(string _conString, string initials)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDataByWaveNumber]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000; // Atur sesuai kebutuhan
                command.Parameters.AddWithValue("@Initials", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetDataByWaveNumbertoko(string _conString, string initials, string noKolis)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDataByWaveNumbertoko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Atur timeout sesuai kebutuhan
                command.Parameters.AddWithValue("@Initials", initials);
                command.Parameters.AddWithValue("@NoKolis", noKolis);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }



        internal void UpdateDetailDataDCStatus(string _conString, string itemNo, string initials, int idDetailDataDC)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateDetailDataDCStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ItemNo", itemNo);
                command.Parameters.AddWithValue("@Initials", initials);
                command.Parameters.AddWithValue("@IdDetailDataDCs", idDetailDataDC);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }
        }


        internal void UpdateRejectDetailDataTokoStatus(string _conString, string itemNo, string initials, int idDetailDataToko)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateRejectDetailDataTokoStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ItemNo", itemNo);
                command.Parameters.AddWithValue("@Initials", initials);
                command.Parameters.AddWithValue("@IdDetailDataToko", idDetailDataToko);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }
        }


        internal DataTable GetReconciledTokoHeader(string _conString, string toSiteId, string initials)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetReconciledTokoHeader]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                command.Parameters.AddWithValue("@Initials", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }


        internal void UpdateDetailDataPicklistStatus(string _conString, string itemNo, string initials, int idDetailPicklists, string reasonnya, string auditUsername, char auditActivity)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateDetailDataPicklistStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ItemNo", itemNo);
                command.Parameters.AddWithValue("@Initials", initials);
                command.Parameters.AddWithValue("@IdDetailPicklists", idDetailPicklists);

                command.Parameters.AddWithValue("@Reasonnya", reasonnya);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@AuditActivity", auditActivity);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal string GenerateInitial(string _conString)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GenerateInitial]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                try
                {

                    var result = command.ExecuteScalar();
                    return result.ToString();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal DataTable GetInitialByIdHeaderPicklist(string _conString, int idHeaderPicklist)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetInitialByIdHeaderPicklist]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@IdHeaderPicklist", idHeaderPicklist);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal void UpdateAndLogDetailPicklistTotalQty(string _conString, int IdDetailPicklist, decimal newTotalQty, string reasonnya, string auditUsername, char auditActivity)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateAndLogDetailPicklistTotalQty]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@IdDetailPicklist", IdDetailPicklist);
                command.Parameters.AddWithValue("@NewTotalQty", newTotalQty);
                command.Parameters.AddWithValue("@Reasonnya", reasonnya);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@AuditActivity", auditActivity);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal DataTable GetHistoryEditPicklistByDetailId(string _conString, int idDetailPicklist)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHistoryEditPicklistByDetailId]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Atur timeout sesuai kebutuhan
                command.Parameters.AddWithValue("@IdDetailPicklist", idDetailPicklist);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetHistoryRejectPicklistByDetailId(string _conString, int idDetailPicklist)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHistoryRejectPicklistByDetailId]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Atur timeout sesuai kebutuhan
                command.Parameters.AddWithValue("@IdDetailPicklist", idDetailPicklist);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal void UpdatePicklistStatus(string _conString, int idHeaderPicklist, string auditUsername, string reasonnya)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdatePicklistStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure
                command.Parameters.AddWithValue("@IdHeaderPicklist", idHeaderPicklist);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@Reasonnya", reasonnya);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Or more specific exception handling
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal void UpdateApprovedStatus(string _conString, int idHeaderPicklist, string auditUsername, string reasonnya)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateApprovedStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure
                command.Parameters.AddWithValue("@IdHeaderPicklist", idHeaderPicklist);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@Reasonnya", reasonnya);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Or more specific exception handling
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal DataTable GetDataNoKoli(string _conString, string initials)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDataNoKoli]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@Initials", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal void InsertHeaderAndDetailDataToko(string _conString, InsertHeaderDataToko header, List<InsertDetailDataTokoItem> details)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertHeaderAndDetailDataToko]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding parameters for Header
                command.Parameters.AddWithValue("@NoKoli", header.NoKoli);
                command.Parameters.AddWithValue("@ToSiteId", header.ToSiteId);
                command.Parameters.AddWithValue("@Initial", header.Initial);

                // Creating DataTable for Detail
                DataTable dtDetails = new DataTable();
                dtDetails.Columns.Add("ItemNo", typeof(int));
                dtDetails.Columns.Add("Description", typeof(string));
                dtDetails.Columns.Add("Lottable2", typeof(string));
                dtDetails.Columns.Add("TotalQty", typeof(int));

                foreach (var detail in details)
                {
                    dtDetails.Rows.Add(
                        detail.ItemNo,
                        detail.Description,
                        detail.Lottable2,
                        detail.TotalQty);
                }

                // Adding table-valued parameter for Detail
                SqlParameter tvpDetail = new SqlParameter("@DetailDataToko", dtDetails)
                {
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "[Piditi].DetailDataToko" // Adjust this to your actual table type name
                };
                command.Parameters.Add(tvpDetail);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // Handle the SQL exception as required
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        internal DataTable GetDataByInitialAndItemNo(string _conString, string initial, string itemNo)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDataByInitialAndItemNo]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@Initial", itemNo);
                command.Parameters.AddWithValue("@ItemNo", initial);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal void InsertHeaderAndDetailPicklistTambahan(string _conString, GetNewHeaderPicklist header, List<DetailPicklist> details)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertHeaderAndDetailPicklistTambahan]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                DataTable dtDetails = new DataTable();

                dtDetails.Columns.Add("InternalShipmentLineNumber", typeof(int));
                dtDetails.Columns.Add("InternalShipmentNumber", typeof(int));
                dtDetails.Columns.Add("ShipmentId", typeof(string));
                dtDetails.Columns.Add("TypeTr", typeof(string));
                dtDetails.Columns.Add("WaveNumber", typeof(int));
                dtDetails.Columns.Add("ToSiteId", typeof(int));
                dtDetails.Columns.Add("ToSiteName", typeof(string));

                dtDetails.Columns.Add("ItemNo", typeof(string));
                dtDetails.Columns.Add("Description", typeof(string));
                dtDetails.Columns.Add("Lottable2", typeof(string));
                dtDetails.Columns.Add("TotalQty", typeof(decimal));
                dtDetails.Columns.Add("UOM", typeof(string));
                dtDetails.Columns.Add("Weight", typeof(decimal));
                dtDetails.Columns.Add("Comment", typeof(string));

                foreach (var detail in details)
                {
                    dtDetails.Rows.Add(

                       detail.InternalShipmentLineNumber,
                        detail.InternalShipmentNumber,
                        detail.ShipmentId,
                        detail.TypeTr,
                        detail.WaveNumber,
                        detail.ToSiteId,
                        detail.ToSiteName,

                        detail.ItemNo,
                        detail.Description,
                        detail.Lottable2,
                        detail.TotalQty,
                        detail.UOM,
                         detail.Weight,
                          detail.Comment);
                }

                SqlParameter paramDetails = new SqlParameter("@DataDetailPicklist", SqlDbType.Structured)
                {
                    TypeName = "[Piditi].DetailPicklist",
                    Value = dtDetails
                };
                command.Parameters.Add(paramDetails);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }
        }

    }

}