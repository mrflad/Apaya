using System;
using System.Data;
using System.Reflection;
using System.Reflection.PortableExecutable;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using SCDA.Models.DbModel;
using SCDA.Models.Piditi;

namespace SCDA.Services
{

    public class PiditiDAService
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

        internal string Base64Decode(string base64EncodedData)
        {
            lock (_lockObject)
            {
                var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
        }

        internal DataTable GetReconciledDC(string _conString, string initials, int departurSite)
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
                    command.CommandText = "[Piditi].[GetReconciledDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initials", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(departurSite));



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

        internal DataTable GetReconciledDCHeader(string _conString, Int32 departureSite, string initials)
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
                    command.CommandText = "[Piditi].[GetReconciledDCHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", departureSite);
                    command.Parameters.AddWithValue("@Initials", initials);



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

        internal DataTable GetItemDetailsByBarcode(string _conString, string barcode, string initials, Int32 DepartureSite)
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
                    command.CommandText = "[Piditi].[GetItemDetailsByBarcode]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Barcode", barcode);
                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(DepartureSite));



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

        internal DataTable GetItemLottable2ByBarcode(string _conString, Int64 barcode, string initials, int DepartureSite)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetItemLottable2ByBarcode]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@Barcode", barcode);
                command.Parameters.AddWithValue("@Initial", initials);
                command.Parameters.AddWithValue("@DepartureSite", DepartureSite);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetItemDetailsToko(string _conString, string barcode, string noKoli)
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
                    command.CommandText = "[Piditi].[GetItemDetailsToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@Barcode", barcode);
                    command.Parameters.AddWithValue("@NoKoli", noKoli);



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


        //internal DataTable GetItemDetailsTokoLott(string _conString, Int64 barcode, string noKoli)
        //{
        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetItemDetailsTokoLott]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;
        //        command.Parameters.AddWithValue("@Barcode", barcode);
        //        command.Parameters.AddWithValue("@NoKoli", noKoli);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}

        internal DataTable InsertHeaderAndDetailPicklist(string _conString, GetNewHeaderPicklist header, List<DetailPicklist> details, string UserEmail, int locationid)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertHeaderAndDetailPicklist]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.Int) { Value = locationid });
                        command.Parameters.Add(new SqlParameter("@ToSiteID", SqlDbType.Int) { Value = header.ToSiteId });


                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("InternalShipmentLineNumber", typeof(int));
                        dtDetails.Columns.Add("InternalShipmentNumber", typeof(int));
                        dtDetails.Columns.Add("ShipmentId", typeof(string));
                        dtDetails.Columns.Add("TypeTr", typeof(string));
                        dtDetails.Columns.Add("WaveNumber", typeof(int));

                        dtDetails.Columns.Add("ToSiteName", typeof(string));
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(decimal));
                        dtDetails.Columns.Add("UOM", typeof(string));
                        dtDetails.Columns.Add("Weight", typeof(decimal));
                        dtDetails.Columns.Add("Comment", typeof(string));
                        dtDetails.Columns.Add("LineNumber", typeof(string));





                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(
                                detail.InternalShipmentLineNumber,
                                detail.InternalShipmentNumber,
                                detail.ShipmentId,
                                detail.TypeTr,
                                detail.WaveNumber,

                                detail.ToSiteName,
                                detail.ItemNo,
                                detail.Description.Replace("/", "-"),
                                detail.Lottable2,
                                detail.TotalQty,
                                detail.UOM,
                                detail.Weight,
                                detail.Comment.Replace("/", "-"),
                                detail.LineNumber);



                        }

                        SqlParameter paramDetails = new SqlParameter("@DataDetailPicklist", SqlDbType.Structured)


                        {
                            TypeName = "[Piditi].DetailPicklist",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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

        internal DataTable InsertHeaderAndDetailDataDC(HeaderDataDC header, List<DetailDataDC> details, string _conString, string UserEmail, int Locationid)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertHeaderAndDetailDataDC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.Int) { Value = Locationid });
                        command.Parameters.Add(new SqlParameter("@NoKoli", SqlDbType.NVarChar) { Value = header.NoKoli });

                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(decimal));

                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(detail.ItemNo, detail.Description, detail.Lottable2, detail.TotalQty);
                        }

                        SqlParameter paramDetails = new SqlParameter("@DataDetailDataDC", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailDataDC",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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





        internal DataTable GetHeaderPicklistToko(string _conString, AGetHeaderPicklistTokoModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderPicklistToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", AGetHeaderPicklistTokoModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);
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

        internal DataTable GetHeaderPicklist(string _conString, Int32 departureSite, int IdStatus, int PageNumber, int RowsOfPage, string Condition)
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
                    command.CommandText = "[Piditi].[GetHeaderPicklist]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", departureSite);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", Condition);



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

        internal DataTable GetHeaderPicklistALL(string _conString, Int32 departureSite, int IdStatus, int RowsOfPage, string Condition)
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
                    command.CommandText = "[Piditi].[GetHeaderPicklistALL]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", departureSite);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", Condition);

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

        //internal DataTable GetHeaderDataDC(string _conString, decimal departureSite)
        //{
        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetHeaderDataDC]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;
        //        command.Parameters.AddWithValue("@DepartureSite", departureSite);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}
        //internal DataTable GetDetailDataDC(string _conString, int idHeaderDataDc)
        //{
        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetDetailDataDC]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;
        //        command.Parameters.AddWithValue("@IdHeaderDataDc", idHeaderDataDc);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}
        //internal DataTable GetHeaderDataToko(string _conString, decimal departureSite)
        //{
        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetHeaderDataToko]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;
        //        command.Parameters.AddWithValue("@DepartureSite", departureSite);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}
        //internal DataTable GetDetailDataToko(string _conString, int idHeaderDataToko)
        //{
        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetDetailDataToko]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;
        //        command.Parameters.AddWithValue("@IdHeaderDataToko", idHeaderDataToko);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}
        internal DataTable GetDetailDataByItemNoAndWaveNumber(string _conString, string itemNo, string initials, Int32 IdSite, string lotts)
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
                    command.CommandText = "[Piditi].[GetDetailDataByItemNoAndWaveNumber]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ItemNo", itemNo);
                    command.Parameters.AddWithValue("@Initials", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(IdSite));
                    command.Parameters.AddWithValue("@lottable2", lotts);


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
        internal DataTable GetDataByWaveNumber(string _conString, string initials, int toSideId)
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
                    command.CommandText = "[Piditi].[GetDataByWaveNumber]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initials", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(toSideId));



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

        internal DataTable GetDataByWaveNumbertoko(string _conString, string initials, int toSideId, string noKolisnya)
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
                    command.CommandText = "[Piditi].[GetDataByWaveNumbertoko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initials", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(toSideId));
                    command.Parameters.AddWithValue("@NoKolis", noKolisnya);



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



        internal void UpdateDetailDataDCStatus(string _conString, string itemNo, string initials, int idDetailDataDC, string username, int departuresite)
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
                command.Parameters.AddWithValue("@DepartureSite", departuresite);
                command.Parameters.AddWithValue("@AuditUsername", username);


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


        internal void UpdateRejectDetailDataTokoStatus(string _conString, string itemNo, string initials, int idDetailDataToko, string email, int tosideid)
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
                command.Parameters.AddWithValue("@AuditUsername", email);
                command.Parameters.AddWithValue("@ToSiteId", tosideid);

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


        internal DataTable GetReconciledTokoHeader(string _conString, Int32 toSiteId, string initials)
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
                    command.CommandText = "[Piditi].[GetReconciledTokoHeader]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                    command.Parameters.AddWithValue("@Initials", initials);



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


        internal void UpdateDetailDataPicklistStatus(string _conString, string itemNo, string initials, int idDetailPicklists, string reasonnya, string auditUsername, char auditActivity, int DepartureSite)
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
                command.Parameters.AddWithValue("@DepartureSite", DepartureSite);
                //command.Parameters.AddWithValue("@AuditActivity", auditActivity);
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


        internal void UpdateDetailDataPicklistStatusToko(string _conString, string itemNo, string initials, int idDetailPicklists, string reasonnya, string auditUsername, char auditActivity, int toSideId)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateDetailDataPicklistStatusToko]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ItemNo", itemNo);
                command.Parameters.AddWithValue("@Initials", initials);
                command.Parameters.AddWithValue("@IdDetailPicklists", idDetailPicklists);

                command.Parameters.AddWithValue("@Reasonnya", reasonnya);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@ToSiteId", toSideId);
                //command.Parameters.AddWithValue("@AuditActivity", auditActivity);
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

        internal DataTable GetInitialByIdHeaderPicklist(string _conString, string initial, int toSideId)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetInitialByIdHeaderPicklist]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@Initial", initial);
                command.Parameters.AddWithValue("@DepartureSite", toSideId);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal void UpdateAndLogDetailPicklistTotalQty(string _conString, int IdDetailPicklist, decimal newTotalQty, string reasonnya, string UserEmail, int toSideId)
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
                command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });

                command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = toSideId });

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
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[Piditi].[GetHistoryEditPicklistByDetailId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdDetailPicklist", idDetailPicklist);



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

        internal void UpdatePicklistStatus(string _conString, string auditUsername, string reasonnya, string initial, int locationid)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdatePicklistStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure

                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@Reasonnya", reasonnya);
                command.Parameters.AddWithValue("@InitialValue", initial);
                command.Parameters.AddWithValue("@DepartureSite", locationid);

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

        internal void UpdateApprovedStatus(string _conString, string initial, string UserEmail, int locationid)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateApprovedStatus]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                 command.CommandTimeout = 2000;



                command.Parameters.AddWithValue("@AuditUsername", UserEmail);
                command.Parameters.AddWithValue("@InitialValue", initial);
                command.Parameters.AddWithValue("@DepartureSite", locationid);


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

        internal void UpdateApprovedStatusToko(string _conString, string initial, string UserEmail, int toSideId)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateApprovedStatusToko]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure



                command.Parameters.AddWithValue("@InitialValue", initial);
                command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.Int) { Value = toSideId });
                command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });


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


       

        internal DataTable InsertHeaderAndDetailDataToko(InsertHeaderDataToko header, List<InsertDetailDataTokoItem> details, string _conString, string UserEmail, int toSideId)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertHeaderAndDetailDataToko]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@NoKoli", SqlDbType.NVarChar) { Value = header.NoKoli });
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = toSideId });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });

                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(int));
                        dtDetails.Columns.Add("UOM", typeof(string));
                        dtDetails.Columns.Add("tanggalkadaluarsa", typeof(DateTime));
                        dtDetails.Columns.Add("KeteranganBarang", typeof(string));
                        dtDetails.Columns.Add("Remark", typeof(string));
                        dtDetails.Columns.Add("Comment", typeof(string));
                        dtDetails.Columns.Add("cek", typeof(string));

                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(
                               detail.ItemNo,
                               detail.Description,
                               detail.Lottable2,
                               detail.TotalQty,
                               detail.UOM,
                               detail.TanggalKadaluarsa,
                               ReplaceKeterangan(detail.Keterangan), // Panggil fungsi pengganti keterangan di sini

                               ReplaceRemark(detail.Remark),
                               detail.Comment,
                               detail.cek);
                        }

                        SqlParameter paramDetails = new SqlParameter("@DetailDataToko", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailDataToko",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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

        private string ReplaceKeterangan(string keterangan)
        {
            switch (keterangan.ToLower())
            {
                case "barangnormal":
                    return "BARANG NORMAL";
                case "barangcacat":
                    return "BARANG CACAT";
                case "barangkurang":
                    return "BARANG RUSAK";
                default:
                    return keterangan; // Kembali seperti semula jika tidak cocok
            }
        }

        private string ReplaceRemark(string remark)
        {
            switch (remark.ToLower())
            {
                case "bedalot":
                    return "BEDA SERI";

                default:
                    return remark; // Kembali seperti semula jika tidak cocok
            }
        }

        internal DataTable GetDataByInitialAndItemNo(string _conString, string initials, string itemNo, Int32 IdSite, string lotts)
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
                    command.CommandText = "[Piditi].[GetDataByInitialAndItemNo]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@ItemNo", itemNo);

                    command.Parameters.AddWithValue("@ToSideId", Convert.ToInt32(IdSite));
                    command.Parameters.AddWithValue("@lottable2", lotts);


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
        internal DataTable InsertHeaderAndDetailPicklistTambahan(string _conString, GetNewHeaderPicklist header, List<DetailPicklist> details, string UserEmail, int locationid)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertHeaderAndDetailPicklistTambahan]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@ToSiteID", SqlDbType.Int) { Value = header.ToSiteId });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.Int) { Value = locationid });


                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("InternalShipmentLineNumber", typeof(int));
                        dtDetails.Columns.Add("InternalShipmentNumber", typeof(int));
                        dtDetails.Columns.Add("ShipmentId", typeof(string));
                        dtDetails.Columns.Add("TypeTr", typeof(string));
                        dtDetails.Columns.Add("WaveNumber", typeof(int));
                        dtDetails.Columns.Add("ToSiteName", typeof(string));
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(decimal));
                        dtDetails.Columns.Add("UOM", typeof(string));
                        dtDetails.Columns.Add("Weight", typeof(decimal));
                        dtDetails.Columns.Add("Comment", typeof(string));
                        dtDetails.Columns.Add("LineNumber", typeof(string));





                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(
                               detail.InternalShipmentLineNumber,
                               detail.InternalShipmentNumber,
                               detail.ShipmentId,
                               detail.TypeTr,
                               detail.WaveNumber,
                               detail.ToSiteName,
                               detail.ItemNo,
                               detail.Description.Replace("/", "-"),
                               detail.Lottable2,
                               detail.TotalQty,
                               detail.UOM,
                               detail.Weight,
                               detail.Comment.Replace("/", "-"),
                               detail.LineNumber);



                        }

                        SqlParameter paramDetails = new SqlParameter("@DataDetailPicklist", SqlDbType.Structured)


                        {
                            TypeName = "[Piditi].DetailPicklist",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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


        internal DataTable GetDataSJKoli(string _conString, string initials, int departurSite)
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
                    command.CommandText = "[Piditi].[GetDataSJKoli]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initials", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(departurSite));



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
        internal DataTable GetHistoryInitialWithStatus(string _conString, string initial)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHistoryInitialWithStatus]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@Initial", initial);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable InsertMasterItem(string _conString, List<MasterItem> items, string auditUsername)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertMasterItem]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();

                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = auditUsername });


                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("ItemName", typeof(string));
                        dtDetails.Columns.Add("Barcode", typeof(string));

                        foreach (var detail in items)
                        {
                            dtDetails.Rows.Add(
                            detail.ItemNo,
                            detail.ItemName,
                            detail.Barcode);
                        }

                        SqlParameter paramDetails = new SqlParameter("@DataMasterItem", SqlDbType.Structured)


                        {
                            TypeName = "[Piditi].MasterItem",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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
        internal DataTable GetItemByItemNoMasterItem(string _conString, string itemNo)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetItemByItemNoMasterItem]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ItemNo", itemNo);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetDetailDataDCScale(string _conString, QueryModel<DataScale> Data)
        {
            DataTable data = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand("[Piditi].[GetDetailDataDCScale]", con);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 1000;
                    command.Parameters.AddWithValue("@IdHeaderPicklist", Data.Data.IdHeaderPiclist);
                    command.Parameters.AddWithValue("@DepartureSite", Data.Data.DepartureSite);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(data);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
            return data;
        }

        internal bool InsertDataRekonsileDCScale(QueryModel<DataScale> data, string _conString)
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
                        command.CommandText = "[Piditi].[InsertDataRekonsileDCScale]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Initial", data.Data.Initial);
                        command.Parameters.AddWithValue("@DepartureSite", data.Data.DepartureSite);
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

        internal bool UpdateDetailDataDCScale(int DepartureSite, string UserEmail, DataTable Data, string _conString)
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
                        command.CommandText = "[Piditi].[UpdateDetailDataDCScale]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Data", Data);
                        command.Parameters.AddWithValue("@DepartureSite", DepartureSite);
                        command.Parameters.AddWithValue("@AuditUsername", "randy.kautsar");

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

        internal bool UpdateInternalShimpentScale(QueryModel<DataScale> data, string _conString)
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
                        command.CommandText = "[Piditi].[UpdateInternalShimpentScale]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdDetailPicklist", data.Data.IdDetailPicklist);
                        command.Parameters.AddWithValue("@InternalShipmentLineNumber", data.Data.InternalShipmentLineNumber);
                        command.Parameters.AddWithValue("@InternalShipmentNumber", data.Data.InternalShipmentNumber);
                        command.Parameters.AddWithValue("@DepartureSite", data.locationid);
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

        internal bool UpdateItemName(string _conString, int idItem, string newItemName, string auditUsername)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateItemName]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure
                command.Parameters.AddWithValue("@IdItem", idItem);
                command.Parameters.AddWithValue("@NewItemName", newItemName);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);

                try
                {
                    command.ExecuteNonQuery();
                    return true; // Operation was successful
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                    return false;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        internal DataTable GetDataByNoKoli(string _conString, string noKoli)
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
                    command.CommandText = "[Piditi].[GetDataByNoKoli]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@NoKoli", noKoli);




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
        internal DataTable GetHistoryInitialWithStatusDownload(string _conString, string initial)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetHistoryInitialWithStatusDownload]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@Initial", initial);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetDetailDataByItemNoAndWaveNumberDC(string _conString, string initials, string itemNo, Int32 IdSite, string lotts)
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
                    command.CommandText = "[Piditi].[GetDetailDataByItemNoAndWaveNumberDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initials", initials);
                    command.Parameters.AddWithValue("@ItemNo", itemNo);

                    command.Parameters.AddWithValue("@ToSiteId", Convert.ToInt32(IdSite));
                    command.Parameters.AddWithValue("@lottable2", lotts);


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
        internal DataTable GetWavenumberDC(string _conString, Int32 departureSite, string initials)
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
                    command.CommandText = "[Piditi].[GetWavenumberDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@DepartureSite", departureSite);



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

        internal void RejectWaveNumberDCALL(string _conString, string WaveNumber, string ReasonReject, string Initial, string auditUsername, int DepartureSite)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[RejectWaveNumberDCALL]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@InitialValue", Initial);
                command.Parameters.AddWithValue("@WaveNumbers", WaveNumber);
                command.Parameters.AddWithValue("@Reasonnya", ReasonReject);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@DepartureSite", DepartureSite);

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
        //Baru Di tambahkan

        internal DataTable GetDataSugestBarangRusakToko(string _conString, Int32 tosideid, string initials)
        {
            
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[SugestBarangRusakToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 10000;
                command.Parameters.AddWithValue("@ToSiteId", Convert.ToInt32(tosideid));
                command.Parameters.AddWithValue("@Initial", initials);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable InsertSugestBarangRusakToko(
           InsertHeaderSuggestBarangRusak header,
           List<InsertDetailSuggestBarangRusak> details,
           string _conString,
           string UserEmail,
           int Locationid)
        {
            lock (_lockObject)
            {
                using (var con = new SqlConnection(_conString))
                {
                    con.Open();
                    using (var command = new SqlCommand("[Piditi].[InsertSuggestBarangRusak]", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 1000;

                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.Int) { Value = Locationid });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });

                        var dtDetails = CreateDetailsDataTable(details);
                        var paramDetails = new SqlParameter("@DetailSuggestBarangRusak", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailSuggestBarangRusak",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

                        var data = new DataTable();
                        using (var da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }

                        return data;
                    }
                }
            }
        }

        private DataTable CreateDetailsDataTable(List<InsertDetailSuggestBarangRusak> details)
        {
            var dtDetails = new DataTable();
            dtDetails.Columns.Add("WaveNumber", typeof(int));
            dtDetails.Columns.Add("ShipmentId", typeof(string));
            dtDetails.Columns.Add("ItemNo", typeof(string));
            dtDetails.Columns.Add("Description", typeof(string));
            dtDetails.Columns.Add("Lottable2", typeof(string));
            dtDetails.Columns.Add("TotalQty", typeof(decimal));
            dtDetails.Columns.Add("UOM", typeof(string));
            dtDetails.Columns.Add("KeteranganBarang", typeof(string));
            dtDetails.Columns.Add("StatusBarang", typeof(string));

            foreach (var detail in details)
            {
                dtDetails.Rows.Add(detail.WaveNumber, detail.ShipmentId, detail.ItemNo, detail.Description, detail.Lottable2, detail.TotalQty, detail.UOM, detail.KeteranganBarang, detail.Decision);
            }

            return dtDetails;
        }
        internal DataTable GetHeaderBarangBermasalahDC(string _conString, SummaryHeaderBarangBermasalahData SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@DepartureSite", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", SummaryHeaderBarangBermasalahData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);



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

        internal DataTable GetDetailSuggestBarangRusak(string _conString, Int32 departureSite, string nomorBa)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailSuggestBarangRusak]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@NomorBA", nomorBa);
                command.Parameters.AddWithValue("@ToSideId", departureSite);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetDetailSuggestBarangRusakDC(string _conString, Int32 departureSite, string nomorBa)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailSuggestBarangRusakDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@DepartureSite", departureSite);
                command.Parameters.AddWithValue("@NomorBA", nomorBa);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable GetDetailSuggestBarangRusakDownload(string _conString, string nomorBa, Int32 departureSite)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailSuggestBarangRusakDownload]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@NomorBA", nomorBa);
                command.Parameters.AddWithValue("@ToSideId", departureSite);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable InsertBarangRusakToko(InsertHeaderSuggestBarangRusak header, List<InsertDetailBarangRusakToko> details, string _conString, string UserEmail, int Locationid)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertBarangRusakToko]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.Int) { Value = Locationid });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });



                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("WaveNumber", typeof(string));
                        dtDetails.Columns.Add("ShipmentId", typeof(string));
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(decimal));



                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(detail.WaveNumber, detail.ShipmentId, detail.ItemNo, detail.Description, detail.Lottable2, detail.TotalQty);
                        }

                        SqlParameter paramDetails = new SqlParameter("@DetailBarangRusakToko", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailBarangRusakToko",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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
        internal DataTable SugestBarangRusakTokoPerItem(string _conString, Int32 IdSite, string initials, string itemNo, string lottable2)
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
                    command.CommandText = "[Piditi].[SugestBarangRusakTokoPerItem]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", Convert.ToInt32(IdSite));
                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@ItemNo", itemNo);
                    command.Parameters.AddWithValue("@Lottable2", lottable2);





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
        internal void UpdateReadBarangRusakDC(string _conString, string initial, int locationid)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateReadBarangRusakDC]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure
                command.Parameters.AddWithValue("@InitialValue", initial);
                command.Parameters.AddWithValue("@DepartureSite", locationid);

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
        internal DataTable GetDataByBarcode(string _conString, string barcode)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetItemByBarcodeMasterItemNoKoli]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure
                command.Parameters.AddWithValue("@Barcode", barcode);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable InsertHeaderAndDetailDataTokoPicklistTampungan(AInsertHeaderPicklistTokoTampungan HeaderTokoPicklistTampungan, List<AInsertDetailPicklistTokoTampungan> DetailDataTokoPicklistTampungan, string _conString, string UserEmail, int toSideId)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertHeaderAndDetailDataPicklistTokoTampungan]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();

                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = toSideId });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = HeaderTokoPicklistTampungan.Initial });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });

                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(int));
                        dtDetails.Columns.Add("UOM", typeof(string));


                        foreach (var detail in DetailDataTokoPicklistTampungan)
                        {
                            dtDetails.Rows.Add(
                            detail.ItemNo,
                            detail.Description,
                            detail.Lottable2,
                            detail.TotalQty,
                            detail.UOM);

                        }

                        SqlParameter paramDetails = new SqlParameter("@DetailPicklistTokoTampungan", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailPicklistTokoTampungan",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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
        internal bool UpdateShipmentIDToko(string _conString, int idItem, string newItemName, string auditUsername, Int32 side)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateShipmentIDToko]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure
                command.Parameters.AddWithValue("@IdDetailPicklist", idItem);
                command.Parameters.AddWithValue("@ShipmentIDAdd", newItemName);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@ToSiteId", side);


                try
                {
                    command.ExecuteNonQuery();
                    return true; // Operation was successful
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                    return false;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        internal DataTable SendDataTR(
        AHeaderTrackingSendTRStatusTypeModel header,
        List<ADetailTrackingSendTRStatusTypeModelInsert> details,
        List<AInsertDetailTrackingUser> detailsSentDetailTrackingUser,
        string _conString,
        string userEmail)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("[Piditi].[InsertTrackingSend]", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 1000;

                        // Tambahkan parameter header
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = header.ToSiteId });
                        command.Parameters.Add(new SqlParameter("@NoBA", SqlDbType.NVarChar) { Value = header.NomorBA });
                        command.Parameters.Add(new SqlParameter("@Comment", SqlDbType.NVarChar) { Value = header.Comment });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = header.DepartureSite });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = header.uName });

                        // Tambahkan parameter details
                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("JsonIsiData", typeof(string));
                        dtDetails.Columns.Add("StatusSend", typeof(string));
                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(detail.JsonIsiData, detail.StatusSend);
                        }

                        command.Parameters.Add(new SqlParameter("@TrackingSendTRStatusData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingSendTRStatusType",
                            Value = dtDetails
                        });

                        // Tambahkan parameter detail tracking user
                        DataTable dtDetailsTrackingUser = new DataTable();
                        dtDetailsTrackingUser.Columns.Add("itemNo", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("quantity", typeof(decimal));
                        dtDetailsTrackingUser.Columns.Add("lotNo", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("sourceofSupplied", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("store", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("uom", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("NoBA", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("StatusSend", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("ShipmentId", typeof(string));
                        foreach (var detail in detailsSentDetailTrackingUser)
                        {
                            dtDetailsTrackingUser.Rows.Add(
                                detail.ItemNo,
                                detail.TotalQty,
                                detail.Lottable2,
                                detail.sourceofSupplied,
                                detail.store,
                                detail.uom,
                                detail.NoBA,
                                detail.StatusSend,
                                detail.ShipmentId
                            );
                        }

                        command.Parameters.Add(new SqlParameter("@TrackingUserTypeData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingUserType",
                            Value = dtDetailsTrackingUser
                        });

                        // Eksekusi perintah SQL dan isi DataTable
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }
                    }
                }

                return data;
            }
        }



        internal DataTable InsertTrackingUser(AInsertHeaderTrackingUser header, List<AInsertDetailTrackingUser> details, string _conString, string UserEmail)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[InsertTrackingUser]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = header.ToSiteId });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });
                        command.Parameters.Add(new SqlParameter("@externalDocumentNo", SqlDbType.NVarChar) { Value = header.externalDocumentNo });
                        command.Parameters.Add(new SqlParameter("@store", SqlDbType.NVarChar) { Value = header.store });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = header.DepartureSite });

                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });

                        DataTable dtDetails = new DataTable();

                        dtDetails.Columns.Add("itemNo", typeof(string));
                        dtDetails.Columns.Add("quantity", typeof(string));
                        dtDetails.Columns.Add("lotNo", typeof(string));
                        dtDetails.Columns.Add("sourceofSupplied", typeof(string));
                        dtDetails.Columns.Add("store", typeof(string));
                        dtDetails.Columns.Add("Uom", typeof(string));
                        dtDetails.Columns.Add("NoBA", typeof(string));
                        dtDetails.Columns.Add("StatusSend", typeof(string));

                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(detail.ItemNo, detail.TotalQty, detail.Lottable2, detail.sourceofSupplied, detail.store, detail.uom, detail.NoBA, detail.StatusSend);
                        }

                        SqlParameter paramDetails = new SqlParameter("@TrackingUserTypeData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingUserType",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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
        internal DataTable TrackingUser(string _conString, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetHeaderTrackingUser]";
                    command.CommandTimeout = 10000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                 
                    command.Parameters.AddWithValue("@PageNumber", currentPage);
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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
        internal DataTable GetDetailTrackingUser(string _conString, Int32 locationid, string noBA)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailTrackingUser]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement

                command.Parameters.AddWithValue("@ToSiteId", locationid);
                command.Parameters.AddWithValue("@NoBA", noBA);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        //internal DataTable GetDetailDataBarsakToko(string _conString, Int32 tosideid, string initials, string itemNo)
        //{


        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetDataBarangRusakToko]", con)
        //        {
        //            CommandType = CommandType.StoredProcedure
        //        };

        //        // Menambahkan parameter yang diperlukan untuk stored procedure
        //        command.Parameters.AddWithValue("@ToSideId", Convert.ToInt32(tosideid));
        //        command.Parameters.AddWithValue("@Initial", initials);
        //        command.Parameters.AddWithValue("@ItemNo", itemNo);



        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}
        internal void UpdateApprovedBarangRusakDC(string _conString, string itemNo, string ShipmentId, string WaveNumber, string Lottable, string nomorBA, string UserEmail, int toSideId)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateApprovedBarangRusakDC]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure


                command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });
                command.Parameters.AddWithValue("@itemNo", itemNo);
                command.Parameters.AddWithValue("@ShipmentId", ShipmentId);
                command.Parameters.AddWithValue("@Initial", WaveNumber);
                command.Parameters.AddWithValue("@Lottable", Lottable);
                command.Parameters.AddWithValue("@NomorBA", nomorBA);
                command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.Int) { Value = toSideId });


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

        internal DataTable GetTotalPagesForPicklistToko(string _conString, string idstatus, Int32 toSiteId, string pageSize)
        {

            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetTotalPagesForPicklistToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;
                command.Parameters.AddWithValue("@IdStatus", idstatus);
                command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                command.Parameters.AddWithValue("@RowsPerPage", pageSize);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetTotalPagesForPicklistTokoSearch(string _conString, string idstatus, string initial, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetTotalPagesForPicklistTokoSearch]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdStatus", idstatus);
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                    command.Parameters.AddWithValue("@Initial", initial); ;
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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

        internal DataTable GetHeaderPicklistTokoSearch(string _conString, string idstatus, string initial, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetHeaderPicklistTokoSearch]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                    command.Parameters.AddWithValue("@IdStatus", idstatus);
                    command.Parameters.AddWithValue("@Initial", initial);
                    command.Parameters.AddWithValue("@PageNumber", currentPage);
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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


        internal DataTable GetTotalPagesForSuggestBarangRusakDC(string _conString, SummaryHeaderBarangBermasalahData SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakDCTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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

        internal DataTable GetHeaderSuggestBarangRusakDCSearch(string _conString, string idstatus, string initial, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarangRusakDCSearch]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", toSiteId);
                    command.Parameters.AddWithValue("@IdStatus", idstatus);
                    command.Parameters.AddWithValue("@Initial", initial);
                    command.Parameters.AddWithValue("@PageNumber", currentPage);
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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

        internal DataTable GetHeaderTrackingUserDC(string _conString, string idstatus, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetHeaderTrackingUserDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", toSiteId);
                    command.Parameters.AddWithValue("@IdStatus", idstatus);
                    command.Parameters.AddWithValue("@PageNumber", currentPage);
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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

        internal DataTable GetHeaderTrackingUserDCSearch(string _conString, string idstatus, string initial, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetHeaderTrackingUserDCSearch]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", toSiteId);
                    command.Parameters.AddWithValue("@IdStatus", idstatus);
                    command.Parameters.AddWithValue("@Initial", initial);
                    command.Parameters.AddWithValue("@PageNumber", currentPage);
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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

        //internal DataTable GetTotalPagesForPicklistDC(string toSiteId, Int32 pageSize, string _conString)
        //{

        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetTotalPagesForPicklistDC]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;

        //        command.Parameters.AddWithValue("@DepartureSite", toSiteId);
        //        command.Parameters.AddWithValue("@RowsPerPage", pageSize);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}

        internal DataTable GetTotalPagesForPicklistDCSearch(string toSiteId, Int32 pageSize, string initial, string _conString)
        {

            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetTotalPagesForPicklistDCSearch]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                command.Parameters.AddWithValue("@DepartureSite", toSiteId);
                command.Parameters.AddWithValue("@Initial", initial); ;
                command.Parameters.AddWithValue("@RowsPerPage", pageSize);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetDetailTrackingUserDC(string _conString, Int32 locationid, string noBA, string IdDetailTrackingUser)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailTrackingUserDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement

                command.Parameters.AddWithValue("@DepartureSite", locationid);
                command.Parameters.AddWithValue("@NoBA", noBA);
                command.Parameters.AddWithValue("@IdDetailTrackingUser", IdDetailTrackingUser);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        //internal DataTable GetTotalPagesForTrackingUserTokoNoSearch(string toSiteId, Int32 pageSize, string _conString)
        //{

        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetTotalPagesForTrackingUserToko]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;

        //        command.Parameters.AddWithValue("@ToSiteId", toSiteId);
        //        command.Parameters.AddWithValue("@RowsPerPage", pageSize);

        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}
        //internal DataTable GetTotalPagesForTrackingUserTokoSearch(string toSiteId, Int32 pageSize, string initial, string _conString)
        //{

        //    DataTable data = new DataTable();
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[Piditi].[GetTotalPagesForTrackingUserTokoSearch]", con);
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.CommandTimeout = 1000;

        //        command.Parameters.AddWithValue("@ToSiteId", toSiteId);
        //        command.Parameters.AddWithValue("@Initial", initial); ;
        //        command.Parameters.AddWithValue("@RowsPerPage", pageSize);


        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = command;
        //        da.Fill(data);
        //        con.Close();
        //    }
        //    return data;
        //}

        internal DataTable GetHeaderTrackingUserSearch(string _conString, string idstatus, string initial, string currentPage, string pageSize, Int32 toSiteId)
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
                    command.CommandText = "[Piditi].[GetHeaderTrackingUserSearch]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                    command.Parameters.AddWithValue("@Initial", initial);
                    command.Parameters.AddWithValue("@PageNumber", currentPage);
                    command.Parameters.AddWithValue("@RowsPerPage", pageSize);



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
        internal DataTable GetHeaderSuggestBarsakTokoReport(string _conString, string ToSiteId, string IdStatus, string initials, string StartDate, string EndDate)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakTokoReport]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@ToSiteId", ToSiteId);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);
                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);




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
        internal DataTable GetItemDetailsByNoBANya(string _conString, string toSiteId, string initial)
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
                    command.CommandText = "[Piditi].[GenerateNoBA]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                    command.Parameters.AddWithValue("@Initial", initial);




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
        internal void UpdateTRStatus(string _conString, string auditUsername, string sitenya, string StatusSent, string IdDetailTrackingUser)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateStatusSentTR]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure

                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@DepartureSite", sitenya);
                command.Parameters.AddWithValue("@StatusSent", StatusSent);
                command.Parameters.AddWithValue("@IdDetailTrackingUser", IdDetailTrackingUser);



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

        internal void UpdateRejectItemBarangRusak(string _conString, string IdDetailSuggestBarangRusak, string Initial, string auditUsername, int DepartureSite)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateRejectBarangRusakDC]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@InitialValue", Initial);
                command.Parameters.AddWithValue("@IdDetailSuggestBarangRusak", IdDetailSuggestBarangRusak);
                command.Parameters.AddWithValue("@DepartureSite", DepartureSite);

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

        internal DataTable GetHeaderBarangBermasalah(string _conString, SummaryHeaderBarangBermasalahData SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", SummaryHeaderBarangBermasalahData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);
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

        internal void UpdateCancelAllBA(string _conString, string Initial, string tosite, string noBa, string comment, string auditUsername, int DepartureSite)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateRejectBarangRusakDCALLItem]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@InitialValue", Initial);
                command.Parameters.AddWithValue("@DepartureSite", DepartureSite);
                command.Parameters.AddWithValue("@ToSite", tosite);
                command.Parameters.AddWithValue("@reason", comment);
                command.Parameters.AddWithValue("@externalDocumentNo", noBa);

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
        internal DataTable InsertHeaderDetailEditBarangRusak(string _conString, Int32 ToSiteId, string departureSite,  string Initial, string externalDocumentNo, string IdDetailSuggestBarangRusak, string itemNo, int Quantity, int QuantityLama,  string lottable, string reason, string desicion, string desicionlama, string auditUsername)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertEditBarangBermasalah]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ToSiteId", ToSiteId);
                command.Parameters.AddWithValue("@DepartureSite", departureSite);
                command.Parameters.AddWithValue("@Initial", Initial);
                command.Parameters.AddWithValue("@itemNo", itemNo);
                command.Parameters.AddWithValue("@Quantity", Quantity);
                command.Parameters.AddWithValue("@QuantityLama", QuantityLama);
                command.Parameters.AddWithValue("@lottable", lottable);
                command.Parameters.AddWithValue("@reason", reason);
                command.Parameters.AddWithValue("@desicion", desicion);
                command.Parameters.AddWithValue("@desicionlama", desicionlama);
                command.Parameters.AddWithValue("@externalDocumentNo", externalDocumentNo);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@IdDetailSuggestBarangRusak", IdDetailSuggestBarangRusak);

                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(dataTable); // Mengisi dataTable dengan hasil eksekusi stored procedure
            }

            return dataTable;
        }


        internal DataTable GetDetailHistoryEditBarangRusak(string _conString, string NoBA, string Initial, Int32 tosideid)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetEditBarangRusakToko]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Atur timeout sesuai kebutuhan
                command.Parameters.AddWithValue("@ToSiteId", tosideid);
                command.Parameters.AddWithValue("@NomorBA", NoBA);
                command.Parameters.AddWithValue("@Initial", Initial);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal void SentDataRevisiBarangRusak(string _conString, string Initial, string NoBA, string auditUsername, int DepartureSite)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[UpdateBarangRusakSuggest]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ToSiteId", DepartureSite);
                command.Parameters.AddWithValue("@Initial", Initial);
                command.Parameters.AddWithValue("@externalDocumentNo", NoBA);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                

               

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

        internal DataTable GetHeaderBarangBermasalahDCSummary(string _conString, SummaryHeaderBarangBermasalahData SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakDCSummary]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", SummaryHeaderBarangBermasalahData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);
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
        internal DataTable CancelBarangRusakGetData(string _conString, Int32 departureSite, string nomorBa, string idDetailBarangRusak)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailSuggestBarangRusakPerItem]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@NomorBA", nomorBa);
                command.Parameters.AddWithValue("@ToSideId", departureSite);
                command.Parameters.AddWithValue("@IdDetailSuggestBarangRusak", idDetailBarangRusak);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable InsertEditBarangBermasalahReject(string _conString, Int32 ToSiteId, string departureSite, string Initial, string externalDocumentNo, string IdDetailSuggestBarangRusak, string itemNo, int Quantity, int QuantityLama, string lottable, string reason, string desicion, string desicionlama, string auditUsername)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertEditBarangBermasalahReject]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@ToSiteId", ToSiteId);
                command.Parameters.AddWithValue("@DepartureSite", departureSite);
                command.Parameters.AddWithValue("@Initial", Initial);
                command.Parameters.AddWithValue("@itemNo", itemNo);
                command.Parameters.AddWithValue("@Quantity", Quantity);
                command.Parameters.AddWithValue("@QuantityLama", QuantityLama);
                command.Parameters.AddWithValue("@lottable", lottable);
                command.Parameters.AddWithValue("@reason", reason);
                command.Parameters.AddWithValue("@desicion", desicion);
                command.Parameters.AddWithValue("@desicionlama", desicionlama);
                command.Parameters.AddWithValue("@externalDocumentNo", externalDocumentNo);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
                command.Parameters.AddWithValue("@IdDetailSuggestBarangRusak", IdDetailSuggestBarangRusak);

                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(dataTable); // Mengisi dataTable dengan hasil eksekusi stored procedure
            }

            return dataTable;
        }

        internal DataTable GetDetailHistoryEditBarangRusakDC(string _conString, string NoBA, string Initial, Int32 tosideid)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailEditBarangRusakDC]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Atur timeout sesuai kebutuhan
                command.Parameters.AddWithValue("@DepartureSite", tosideid);
                command.Parameters.AddWithValue("@NomorBA", NoBA);
                command.Parameters.AddWithValue("@Initial", Initial);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }
        internal DataTable InsertTransferRequestStatusDetail(
     string _conString,
  
     Int32 FromSiteId,
     string useremail,
    
     List<FixKirimTransferRequestStatusDetailModel> fixKirimItems)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();

                foreach (var item in fixKirimItems)
                {
                    SqlCommand command = new SqlCommand("[Piditi].[InsertTransferRequestStatusDetail]", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    // Menambahkan parameter yang diperlukan untuk stored procedure dari fixKirimItems
                    command.Parameters.AddWithValue("@ToSiteId", FromSiteId);
                 
                    command.Parameters.AddWithValue("@OriginalTRNo", item.OriginalTRNo);
                    command.Parameters.AddWithValue("@TransferFromCode", item.TransferFromCode);
                    command.Parameters.AddWithValue("@TransferFromName", item.TransferFromName);
                    command.Parameters.AddWithValue("@TransferToCode", item.TransferToCode);
                    command.Parameters.AddWithValue("@TransferToName", item.TransferToName);
                    command.Parameters.AddWithValue("@TransferToAddress", item.TransferToAddress);
                    command.Parameters.AddWithValue("@TransferToAddress2", item.TransferToAddress2);
                    command.Parameters.AddWithValue("@TransferToContact", item.TransferToContact);
                    command.Parameters.AddWithValue("@Createdby", item.Createdby);
                    command.Parameters.AddWithValue("@MasterBrandName", item.MasterBrandName);
                    command.Parameters.AddWithValue("@BrandName", item.BrandName);
                    command.Parameters.AddWithValue("@ItemCategory", item.ItemCategory);
                    command.Parameters.AddWithValue("@Expired", item.Expired);
                    command.Parameters.AddWithValue("@Status", item.Status);
                    command.Parameters.AddWithValue("@ItemCode", item.ItemCode);
                    command.Parameters.AddWithValue("@ItemName", item.ItemName);
                    command.Parameters.AddWithValue("@TransferToNPNo", item.TransferToNPNo);
                    command.Parameters.AddWithValue("@TransferToReceiptNo", item.TransferToReceiptNo);
                    command.Parameters.AddWithValue("@SentRequestDate", item.SentRequestDate);
                    command.Parameters.AddWithValue("@SentRequestTime", item.SentRequestTime);
                    command.Parameters.AddWithValue("@RequestDeliveryDate", item.RequestDeliveryDate);
                    command.Parameters.AddWithValue("@TRQuantity", item.TRQuantity);
                    command.Parameters.AddWithValue("@TONo", item.TONo);
                    command.Parameters.AddWithValue("@TOPostingDate", item.TOPostingDate);
                    command.Parameters.AddWithValue("@ShippingTime", item.ShippingTime);
                    command.Parameters.AddWithValue("@TOQuantity", item.TOQuantity);
                    command.Parameters.AddWithValue("@TINo", item.TINo);
                    command.Parameters.AddWithValue("@TIPostingDate", item.TIPostingDate);
                    command.Parameters.AddWithValue("@ReceivingTime", item.ReceivingTime);
                    command.Parameters.AddWithValue("@TIQuantity", item.TIQuantity);
                    command.Parameters.AddWithValue("@OutstandingTOQty", item.OutstandingTOQty);
                    command.Parameters.AddWithValue("@TRComment", item.TRComment);
                    command.Parameters.AddWithValue("@GenerateBy", item.GenerateBy);
                    command.Parameters.AddWithValue("@CustStore", item.CustStore);
                    command.Parameters.AddWithValue("@LocalImport", item.LocalImport);
                    command.Parameters.AddWithValue("@DepartureDate", item.DepartureDate);
                    command.Parameters.AddWithValue("@RFQNo", item.RFQNo);
                    command.Parameters.AddWithValue("@ConfirmedICBy", item.ConfirmedICBy);
                    command.Parameters.AddWithValue("@ItemABCDClass", item.ItemABCDClass);
                    command.Parameters.AddWithValue("@Assortment", item.Assortment);
                    command.Parameters.AddWithValue("@UMURTR", item.UMURTR);
                    command.Parameters.AddWithValue("@TOSTOREDAY", item.TOSTOREDAY);
                    command.Parameters.AddWithValue("@ServiceDAY", item.ServiceDAY);
                    command.Parameters.AddWithValue("@REGION", item.REGION);
                    command.Parameters.AddWithValue("@ExternalDocumentNo", item.ExternalDocumentNo);
                    command.Parameters.AddWithValue("@AuditUsername", useremail); // Sesuaikan jika ada data audit

                    // Eksekusi per item dari fixKirimItems
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dataTable);
                    con.Close();
                }
            }

            return dataTable;
        }

        internal DataTable GetTotalPagesForHeaderSuggestBarsakToko(string _conString, SummaryHeaderBarangBermasalahData SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakTokoTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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
        internal DataTable GetDetailHistoryRejectBarangRusak(string _conString, Int32 departureSite, string nomorBa)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailRejectBarangRusak]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@ToSiteId", departureSite);
                command.Parameters.AddWithValue("@NomorBA", nomorBa);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }


        internal DataTable GetTotalPagesForHeaderPicklistToko(string _conString, AGetHeaderPicklistTokoModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderPicklistTokoTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);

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
        internal DataTable GetHeaderPicklistTokoSummary(string _conString, AGetHeaderPicklistTokoModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[SummaryGetHeaderPicklistToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@PageNumber", AGetHeaderPicklistTokoModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);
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
        internal DataTable GetTotalPagesForHeaderPicklistTokoSummary(string _conString, AGetHeaderPicklistTokoModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[SummaryGetHeaderPicklistTokoTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", AGetHeaderPicklistTokoModel.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);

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
        internal DataTable GetHeaderSuggestBarsakDCSummaryTotalRow(string _conString, SummaryHeaderBarangBermasalahData SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakDCSummaryTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DepartureSite", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.DepartureSite);
                    command.Parameters.AddWithValue("@IdStatus", SummaryHeaderBarangBermasalahData.GetHeaderBarangBermasalahDC.IdStatus);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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



        internal DataTable GetDataIdApproved(string _conString, Int32 toSiteId, string initials)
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
                    command.CommandText = "[Piditi].[GetIdApprovedStatus]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", toSiteId);
                    command.Parameters.AddWithValue("@Initial", initials);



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


        internal DataTable GetDataTambahItemToko(string _conString, Int32 fromSite, string Initial, string noba)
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
                    command.CommandText = "[Piditi].[GetInitialEditToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSiteId", fromSite);

                    command.Parameters.AddWithValue("@Initial", Initial);

                    command.Parameters.AddWithValue("@NoBA", noba);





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

        internal DataTable InsertAddItemBarangRusak(string _conString,
            Int32 ToSiteId,
            string Initial,
            string itemNo,
            string Description,
            string Quantity,
            string lottable,
            string UOM,
            string WaveNumber,
            string IdHeaderSuggestBarangRusak,
            string ShipmentID,
            string desicion,
            string KeteranganBarang,
            string auditUsername)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[InsertAddItemBarangBermasalah]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@FromSideId", ToSiteId);
                command.Parameters.AddWithValue("@Initial", Initial);
                command.Parameters.AddWithValue("@itemNo", itemNo);
                command.Parameters.AddWithValue("@Description", Description);
                command.Parameters.AddWithValue("@Quantity", Quantity);
                command.Parameters.AddWithValue("@lottable", lottable);
                command.Parameters.AddWithValue("@UOM", UOM);
                command.Parameters.AddWithValue("@WaveNumber", WaveNumber);
                command.Parameters.AddWithValue("@IdHeaderSuggestBarangRusak", IdHeaderSuggestBarangRusak);
                command.Parameters.AddWithValue("@ShipmentID", ShipmentID);
                command.Parameters.AddWithValue("@desicion", desicion);
                command.Parameters.AddWithValue("@KeteranganBarang", ReplaceKeteranganTambahItem(KeteranganBarang));
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);

                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(dataTable); // Mengisi dataTable dengan hasil eksekusi stored procedure
            }

            return dataTable;
        }

        private string ReplaceKeteranganTambahItem(string KeteranganBarang)
        {
            switch (KeteranganBarang.ToLower())
            {
                case "barangnormal":
                    return "BARANG NORMAL";
                case "barangcacat":
                    return "BARANG CACAT";
                case "barangkurang":
                    return "BARANG RUSAK";
                default:
                    return KeteranganBarang; // Kembali seperti semula jika tidak cocok
            }
        }



        internal DataTable GetDatCheckerDC(string _conString, string tanggalAwal, string tanggalAkhir, Int32 toSideId)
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
                    command.CommandText = "[Piditi].[GetReportCheckerDCData]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                  
                    command.Parameters.AddWithValue("@DepartureSite", toSideId);

                    command.Parameters.AddWithValue("@TanggalAwal", tanggalAwal);
                    command.Parameters.AddWithValue("@TanggalAkhir", tanggalAkhir);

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



        internal DataTable CheckItemPicklist(CekDataDCChecker HeaderCheck, List<DetailDataDC> DetailsCheck, string _conString, int Locationid)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[CekDataClop]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.Int) { Value = Locationid });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = HeaderCheck.Initial });
                       
                     
                       

                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("ItemNo", typeof(string));
                        dtDetails.Columns.Add("Description", typeof(string));
                        dtDetails.Columns.Add("Lottable2", typeof(string));
                        dtDetails.Columns.Add("TotalQty", typeof(decimal));

                        foreach (var detail in DetailsCheck)
                        {
                            dtDetails.Rows.Add(detail.ItemNo, detail.Description, detail.Lottable2, detail.TotalQty);
                        }

                        SqlParameter paramDetails = new SqlParameter("@DataDetailDataDC", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailDataDC",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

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
        internal DataTable GetBarangRusakReportDC(string _conString, string FromSide, string initials, string StartDate, string EndDate)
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
                    command.CommandText = "[Piditi].[GetHeaderSuggestBarsakTokoReportDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@FromSide", FromSide);
                 
                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);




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


        internal DataTable AGetNoBAExisting(AGetNoBAExisting HeaderCheck, string _conString)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Piditi].[CheckNoBAHeader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                     
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = HeaderCheck.ToSiteId });
                        command.Parameters.Add(new SqlParameter("@ExternalDocumentNo", SqlDbType.NVarChar) { Value = HeaderCheck.NomorBA });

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




        internal void CancelAllBA(string _conString, string Initial, string tosite, string noBa, string comment, string auditUsername, int DepartureSite)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[SP_UpdateBarangRusak]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@DepartureSite", DepartureSite);
                command.Parameters.AddWithValue("@Initial", Initial);
                command.Parameters.AddWithValue("@NomorBA", noBa);
                command.Parameters.AddWithValue("@AuditUsername", auditUsername);
               
                
               
               
               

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

        /////////////////////////// NEW /////////////////////////////////////////  

        internal DataTable GetItemDetailsByInitialAddItem(string _conString, string initials, Int32 DepartureSite)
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
                    command.CommandText = "[Piditi].[GetItemDetailsByInitial]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@DepartureSite", Convert.ToInt32(DepartureSite));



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


        internal DataTable GetDataScaleDC(string _conString, string tanggalAwal, string tanggalAkhir, Int32 toSideId)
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
                    command.CommandText = "[Piditi].[GetReportScaleDCData]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@DepartureSite", toSideId);

                    command.Parameters.AddWithValue("@TanggalAwal", tanggalAwal);
                    command.Parameters.AddWithValue("@TanggalAkhir", tanggalAkhir);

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

        internal DataTable InsertValueAutoTR(
 AParameterAutoTR header,
 List<ATrackingSendTRSelisihType> details,
 List<ADetailInsertAutoTRType> detailsSentDetailTrackingUser,
 string _conString,
 string userEmail)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("[Piditi].[InsertTrackingSendTRAuto]", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 1000;

                        // Tambahkan parameter header
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = header.ToSiteId });
                        command.Parameters.Add(new SqlParameter("@NoBA", SqlDbType.NVarChar) { Value = header.NomorBA });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = header.uName });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = header.DepartureSite });

                        // Tambahkan parameter details
                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("JsonIsiData", typeof(string));
                        dtDetails.Columns.Add("StatusSend", typeof(string));
                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(detail.JsonIsiData, detail.StatusSend);
                        }

                        command.Parameters.Add(new SqlParameter("@TrackingSendTRStatusData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingSendTRStatusType",
                            Value = dtDetails
                        });

                        // Tambahkan parameter detail tracking user
                        DataTable dtDetailsTrackingUser = new DataTable();
                        dtDetailsTrackingUser.Columns.Add("itemNo", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("quantity", typeof(decimal));
                        dtDetailsTrackingUser.Columns.Add("lotNo", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("sourceofSupplied", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("store", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("uom", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("NoBA", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("StatusSend", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("ShipmentId", typeof(string));
                        foreach (var detail in detailsSentDetailTrackingUser)
                        {
                            dtDetailsTrackingUser.Rows.Add(
                                detail.ItemNo,
                                detail.TotalQty,
                                detail.Lottable,
                                detail.sourceofSupplied,
                                detail.store,
                                detail.UOM,
                                detail.NoBASistem,
                                detail.StatusSend,
                                detail.ShipmentId

                            );
                        }

                        command.Parameters.Add(new SqlParameter("@TrackingUserTypeData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingUserType",
                            Value = dtDetailsTrackingUser
                        });

                        // Eksekusi perintah SQL dan isi DataTable
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }
                    }
                }

                return data;
            }
        }

        internal DataTable GetNoBA(string _conString, string toSide)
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
                    command.CommandText = "[Piditi].[GetNomorBAAutoTR]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@ToSideId", toSide);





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

        internal DataTable GetDataDetailNoBA(string _conString, string NoBA, Int32 DepartureSite)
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
                    command.CommandText = "[Piditi].[GetDetailAutoTR]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@ToSideId", Convert.ToInt32(DepartureSite));
                    command.Parameters.AddWithValue("@NomorBA", NoBA);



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

        internal DataTable GetDetailAutoTRItem(string _conString, Int32 departureSite, string nomorBa)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailItemAutoTR]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@NomorBA", nomorBa);
                command.Parameters.AddWithValue("@ToSideId", departureSite);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        //  internal DataTable UpdatetValueAutoTR(
        //AParameterAutoTR ParameterAutoTR,
        //List<ATrackingSendTRSelisihType> TrackingSendTRSelisihType,
        //List<ADetailInsertAutoTRType> DetailInsertAutoTRType,

        //string _conString,
        //string userEmail)
        //  {
        //      lock (_lockObject)
        //      {
        //          DataTable data = new DataTable();

        //          using (SqlConnection con = new SqlConnection(_conString))
        //          {
        //              con.Open();
        //              using (SqlCommand command = new SqlCommand("[Piditi].[UpdatetValueAutoTR]", con))
        //              {
        //                  command.CommandType = CommandType.StoredProcedure;
        //                  command.CommandTimeout = 1000;

        //                  // Tambahkan parameter header
        //                  command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = ParameterAutoTR.ToSiteId });
        //                  command.Parameters.Add(new SqlParameter("@NoBA", SqlDbType.NVarChar) { Value = ParameterAutoTR.NomorBA });
        //                  command.Parameters.Add(new SqlParameter("@NoLM", SqlDbType.NVarChar) { Value = ParameterAutoTR.NoLM });
        //                  command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = ParameterAutoTR.Initial });
        //                  command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = ParameterAutoTR.DepartureSite });
        //                  command.Parameters.Add(new SqlParameter("@IdStatus", SqlDbType.Int) { Value = ParameterAutoTR.IdStatus });
        //                  command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = ParameterAutoTR.uName });

        //                  // Tambahkan parameter details
        //                  DataTable dtDetails = new DataTable();
        //                  dtDetails.Columns.Add("JsonIsiData", typeof(string));
        //                  dtDetails.Columns.Add("StatusSend", typeof(string));
        //                  dtDetails.Columns.Add("NoBA", typeof(string));
        //                  dtDetails.Columns.Add("HasilKirimPOTR", typeof(string));


        //                  foreach (var detail in TrackingSendTRSelisihType)
        //                  {
        //                      dtDetails.Rows.Add(detail.JsonIsiData, detail.StatusSend, detail.NoBA, detail.HasilKirimPOTR);
        //                  }

        //                  command.Parameters.Add(new SqlParameter("@ParameterAutoTR", SqlDbType.Structured)
        //                  {
        //                      TypeName = "[Piditi].ParameterAutoTR",
        //                      Value = dtDetails
        //                  });



        //                  DataTable dtDetailBarangBermasalah = new DataTable();
        //                  dtDetailBarangBermasalah.Columns.Add("ShipmentId", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("ItemNo", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("ItemName", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("Lottable", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("UOM", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("TotalQty", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("OriginalTRNo", typeof(string));
        //                  dtDetailBarangBermasalah.Columns.Add("NoBASistem", typeof(string));

        //                  foreach (var detailbarang in DetailInsertAutoTRType)
        //                  {
        //                      dtDetailBarangBermasalah.Rows.Add(detailbarang.ShipmentId, detailbarang.ItemNo, detailbarang.ItemName, detailbarang.Lottable, detailbarang.UOM, detailbarang.TotalQty, detailbarang.OriginalTRNo, detailbarang.NoBASistem);
        //                  }

        //                  command.Parameters.Add(new SqlParameter("@DetailInsertAutoTR", SqlDbType.Structured)
        //                  {
        //                      TypeName = "[Piditi].DetailInsertAutoTR",
        //                      Value = dtDetailBarangBermasalah
        //                  });

        //                  // Eksekusi perintah SQL dan isi DataTable
        //                  using (SqlDataAdapter da = new SqlDataAdapter(command))
        //                  {
        //                      da.Fill(data);
        //                  }
        //              }
        //          }

        //          return data;
        //      }
        //  }



        internal DataTable InsertSugestBarangRusakTokoAutoTR(
           InsertHeaderSuggestBarangRusakAutoTR header,
           List<InsertDetailSuggestBarangRusak> details,
           string _conString,
           string UserEmail,
           int Locationid)
        {
            lock (_lockObject)
            {
                using (var con = new SqlConnection(_conString))
                {
                    con.Open();
                    using (var command = new SqlCommand("[Piditi].[InsertSuggestBarangRusakAutoTR]", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 1000;

                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.Int) { Value = Locationid });
                        command.Parameters.Add(new SqlParameter("@Initial", SqlDbType.NVarChar) { Value = header.Initial });

                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });
                        command.Parameters.Add(new SqlParameter("@NoBALama", SqlDbType.NVarChar) { Value = header.NoBALama });
                        var dtDetails = CreateDetailsDataTable(details);
                        var paramDetails = new SqlParameter("@DetailSuggestBarangRusak", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].DetailSuggestBarangRusak",
                            Value = dtDetails
                        };
                        command.Parameters.Add(paramDetails);

                        var data = new DataTable();
                        using (var da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }

                        return data;
                    }
                }
            }
        }


        //       internal DataTable UpdateTrackingSendTRAuto(
        //AParameterAutoTR header,

        //List<ADetailInsertAutoTRType> detailsSentDetailTrackingUser,
        //string _conString,
        //string userEmail)
        //       {
        //           lock (_lockObject)
        //           {
        //               DataTable data = new DataTable();

        //               using (SqlConnection con = new SqlConnection(_conString))
        //               {
        //                   con.Open();
        //                   using (SqlCommand command = new SqlCommand("[Piditi].[UpdateTrackingSendTRAuto]", con))
        //                   {
        //                       command.CommandType = CommandType.StoredProcedure;
        //                       command.CommandTimeout = 1000;

        //                       // Tambahkan parameter header
        //                       command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = header.ToSiteId });
        //                       command.Parameters.Add(new SqlParameter("@NoBA", SqlDbType.NVarChar) { Value = header.NomorBA });
        //                       command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = header.uName });
        //                       command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = header.DepartureSite });
        //                       command.Parameters.Add(new SqlParameter("@IdStatus", SqlDbType.NVarChar) { Value = header.IdStatus });


        //                       // Tambahkan parameter detail tracking user
        //                       DataTable dtDetailsTrackingUser = new DataTable();
        //                       dtDetailsTrackingUser.Columns.Add("itemNo", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("quantity", typeof(decimal));
        //                       dtDetailsTrackingUser.Columns.Add("lotNo", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("sourceofSupplied", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("store", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("uom", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("NoBA", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("StatusSend", typeof(string));
        //                       dtDetailsTrackingUser.Columns.Add("ShipmentId", typeof(string));
        //                       foreach (var detail in detailsSentDetailTrackingUser)
        //                       {
        //                           dtDetailsTrackingUser.Rows.Add(
        //                               detail.ItemNo,
        //                               detail.TotalQty,
        //                               detail.Lottable,
        //                               detail.sourceofSupplied,
        //                               detail.store,
        //                               detail.UOM,
        //                               detail.NoBASistem,
        //                               detail.StatusSend,
        //                               detail.ShipmentId

        //                           );
        //                       }

        //                       command.Parameters.Add(new SqlParameter("@TrackingUserTypeData", SqlDbType.Structured)
        //                       {
        //                           TypeName = "[Piditi].TrackingUserType",
        //                           Value = dtDetailsTrackingUser
        //                       });

        //                       // Eksekusi perintah SQL dan isi DataTable
        //                       using (SqlDataAdapter da = new SqlDataAdapter(command))
        //                       {
        //                           da.Fill(data);
        //                       }
        //                   }
        //               }

        //               return data;
        //           }
        //       }



        internal DataTable UpdateTrackingSendTRAuto(
AParameterAutoTR header,
List<ATrackingSendTRSelisihType> details,
List<ADetailInsertAutoTRType> detailsSentDetailTrackingUser,
string _conString,
string userEmail)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("[Piditi].[UpdateTrackingSendTRAuto]", con))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 1000;

                        // Tambahkan parameter header
                        command.Parameters.Add(new SqlParameter("@ToSiteId", SqlDbType.NVarChar) { Value = header.ToSiteId });
                        command.Parameters.Add(new SqlParameter("@NoBA", SqlDbType.NVarChar) { Value = header.NomorBA });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = header.uName });
                        command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar) { Value = header.DepartureSite });
                        command.Parameters.Add(new SqlParameter("@IdStatus", SqlDbType.NVarChar) { Value = header.IdStatus });

                        // Tambahkan parameter details
                        DataTable dtDetails = new DataTable();
                        dtDetails.Columns.Add("JsonIsiData", typeof(string));
                        dtDetails.Columns.Add("StatusSend", typeof(string));
                        foreach (var detail in details)
                        {
                            dtDetails.Rows.Add(detail.JsonIsiData, detail.StatusSend);
                        }

                        command.Parameters.Add(new SqlParameter("@TrackingSendTRStatusData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingSendTRStatusType",
                            Value = dtDetails
                        });

                        // Tambahkan parameter detail tracking user
                        DataTable dtDetailsTrackingUser = new DataTable();
                        dtDetailsTrackingUser.Columns.Add("itemNo", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("quantity", typeof(decimal));
                        dtDetailsTrackingUser.Columns.Add("lotNo", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("sourceofSupplied", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("store", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("uom", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("NoBA", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("StatusSend", typeof(string));
                        dtDetailsTrackingUser.Columns.Add("ShipmentId", typeof(string));
                        foreach (var detail in detailsSentDetailTrackingUser)
                        {
                            dtDetailsTrackingUser.Rows.Add(
                                detail.ItemNo,
                                detail.TotalQty,
                                detail.Lottable,
                                detail.sourceofSupplied,
                                detail.store,
                                detail.UOM,
                                detail.NoBASistem,
                                detail.StatusSend,
                                detail.ShipmentId

                            );
                        }

                        command.Parameters.Add(new SqlParameter("@TrackingUserTypeData", SqlDbType.Structured)
                        {
                            TypeName = "[Piditi].TrackingUserType",
                            Value = dtDetailsTrackingUser
                        });

                        // Eksekusi perintah SQL dan isi DataTable
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }
                    }
                }

                return data;
            }
        }
        internal DataTable GetReportSentTR(string _conString, Int32 departureSite, string nomorBa)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetReportSentTR]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@NomorBA", nomorBa);
                command.Parameters.AddWithValue("@ToSideId", departureSite);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

        internal DataTable GetDetailSuggestBarangRusakAutoTR(string _conString, Int32 departureSite, string nomorBa)
        {
            DataTable data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[Piditi].[GetDetailSuggestBarangRusakSelisihReceiving]", con);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;  // Adjust timeout as per your requirement
                command.Parameters.AddWithValue("@NomorBA", nomorBa);
                command.Parameters.AddWithValue("@ToSideId", departureSite);


                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = command;
                da.Fill(data);
                con.Close();
            }
            return data;
        }

    }




}