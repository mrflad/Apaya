using Irony.Parsing;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Net.Http.Json;

namespace SupplyChainApplication.Client.Services.PiditiServices
{

    public class PiditiService : IPiditiService

    {
        private readonly HttpClient _http;
        public PiditiService(HttpClient http)
        {
            _http = http;
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<ResultModel<List<GetDetailDataDC>>> GetDetailPicklist(int idHeaderPicklist)
        {
            ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiToFacade/GetDetailPicklist/{idHeaderPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<GetHeaderPicklist>>> GetHeaderPicklist(string token, Int32 departureSite)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>($"api/PiditiToFacade/GetHeaderPicklist/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(string idstatus, string toSiteId, string token)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");


                idstatus = string.Concat("Rahasia" + idstatus);


                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>($"api/PiditiToFacade/GetHeaderPicklistToko/{idstatus}/{toSiteId}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<GetHeaderDataDC>>> GetHeaderDataDC(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiToFacade/GetHeaderDataDC/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<GetDetailDataDC>>> GetDetailDataDC(int idHeaderDataDc)
        {
            ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiToFacade/GetDetailDataDC/{idHeaderDataDc}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<GetHeaderDataToko>>> GetHeaderDataToko(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiToFacade/GetDetailPicklist/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<GetDetailDataToko>>> GetDetailDataToko(int idHeaderDataToko)
        {
            ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiToFacade/GetDetailDataToko/{idHeaderDataToko}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        //s

        public async Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumber(string token, decimal itemNo, string initials, Int32 IdSite, string lotts)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

				lotts = string.Concat("lottsnya" + lotts);
				var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiToFacade/GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<ItemDetailsToko>>> GetItemDetailsToko(string token, Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsToko>>>($"api/PiditiToFacade/GetItemDetailsToko/{barcode}/{noKoli}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ItemDetailsTokoLott>>> GetItemDetailsTokoLott(string token, Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiToFacade/GetItemDetailsTokoLott/{barcode}/{noKoli}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcode(string token, Int64 barcode, string initials, int DepartureSite)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiToFacade/GetItemDetailsByBarcode/{barcode}/{initials}/{DepartureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ItemDetailsLott>>> GetItemLottable2ByBarcode(string token, Int64 barcode, string initials, int DepartureSite)
        {
            ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiToFacade/GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcodess(string token, Int32 IdSite)
		{
			ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();

			try
			{
				_http.DefaultRequestHeaders.Clear();
				_http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

				var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiToFacade/GetItemDetailsByBarcodess/{IdSite}");

				if (result.isSuccess)
				{
					res.Data = result.Data;

					res.isSuccess = result.isSuccess;
					res.ErrorCode = result.ErrorCode;
					res.ErrorMessage = result.ErrorMessage;

				}
				else
				{
					res.Data = null;
					res.isSuccess = result.isSuccess;
					res.ErrorCode = result.ErrorCode;
					res.ErrorMessage = result.ErrorMessage;
				}

			}
			catch (Exception ex)
			{
				res.Data = null;
				res.isSuccess = false;
				res.ErrorCode = "99";
				res.ErrorMessage = ex.Message;

			}
			return res;
		}

		public async Task<ResultModel<byte[]>> GetReconciledDC(string token, string departureSite, String initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetReconciledDC/{departureSite}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<byte[]>> GetDataByWaveNumber(string token, int toSideId, string initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetDataByWaveNumber/{toSideId}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(string token, string initials, int toSideId, string noKolis)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<byte[]>> CreateQRCode(decimal departureSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/CreateQRCode/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<ReturnMessagePicklist>> InsertHeaderAndDetailPicklist(string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiToFacade/InsertHeaderAndDetailPicklist", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }



        public async Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataDC(string token, QueryModel<HeaderDetailDataDCModel> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataDCModel>>("api/PiditiToFacade/InsertHeaderAndDetailDataDC", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<ReconciledDC>>> GetReconciledDCHeader(string token, string departureSite, String initials)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiToFacade/GetReconciledDCHeader/{departureSite}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ReconciledTokoHeader>>> GetReconciledTokoHeader(string token, string toSiteId, String initials)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>($"api/PiditiToFacade/GetReconciledTokoHeader/{toSiteId}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task <List<LoadData>> LoadData(string token, string waveNumber, int toSideId)
        {
            List<LoadData> res = new List<LoadData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<List<LoadData>>($"api/PiditiToFacade/LoadData/{waveNumber}/{toSideId}");

                //if (result.isSuccess)
                //{
                //    res.Data = result.Data;

                //    res.isSuccess = result.isSuccess;
                //    res.ErrorCode = result.ErrorCode;
                //    res.ErrorMessage = result.ErrorMessage;

                //}
                //else
                //{
                //    res.Data = null;
                //    res.isSuccess = result.isSuccess;
                //    res.ErrorCode = result.ErrorCode;
                //    res.ErrorMessage = result.ErrorMessage;
                //}

                return result;
            }
            catch (Exception ex)
            {
                //res.Data = null;
                //res.isSuccess = false;
                //res.ErrorCode = "99";
                //res.ErrorMessage = ex.Message;
                return null;
            }
            //return result;
        }

        public async Task<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>> UpdateDetailDataDCStatus(string token, QueryModel<DetailDataDCStatusUpdateModel> data)
        {
            ResultModel<QueryModel<DetailDataDCStatusUpdateModel>> res = new ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDCStatusUpdateModel>>("api/PiditiToFacade/UpdateDetailDataDCStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>> UpdateRejectDetailDataTokoStatus(string token, QueryModel<UpdateRejectDetailDataTokoStatus> data)
        {
            ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateRejectDetailDataTokoStatus>>("api/PiditiToFacade/UpdateRejectDetailDataTokoStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }


        public async Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatus(string token, QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiToFacade/UpdateDetailDataPicklistStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatusToko(string token, QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiToFacade/UpdateDetailDataPicklistStatusToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<InitialModel>> GenerateInitial()
        {
            ResultModel<InitialModel> res = new ResultModel<InitialModel>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<InitialModel>>($"api/PiditiToFacade/GenerateInitial/");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<byte[]>> GetInitialByIdHeaderPicklist(string token, string initial, int toSideId)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetInitialByIdHeaderPicklist/{initial}/{toSideId}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<QueryModel<PicklistDetailUpdateModel>>> UpdateAndLogDetailPicklistTotalQty(string token, QueryModel<PicklistDetailUpdateModel> File)
        {
            ResultModel<QueryModel<PicklistDetailUpdateModel>> res = new ResultModel<QueryModel<PicklistDetailUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistDetailUpdateModel>>("api/PiditiToFacade/UpdateAndLogDetailPicklistTotalQty", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistDetailUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<List<HistoryEditPicklistModel>>> GetHistoryEditPicklistByDetailId(string token, int idDetailPicklist)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>($"api/PiditiToFacade/GetHistoryEditPicklistByDetailId/{idDetailPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<List<HistoryRejectPicklistModel>>> GetHistoryRejectPicklistByDetailId(string token, int idDetailPicklist)
        {
            ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>($"api/PiditiToFacade/GetHistoryRejectPicklistByDetailId/{idDetailPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<QueryModel<AllUpdateModelcs>>> UpdatePicklistStatus(string token, QueryModel<AllUpdateModelcs> File)
        {
            ResultModel<QueryModel<AllUpdateModelcs>> res = new ResultModel<QueryModel<AllUpdateModelcs>>();

            try
            {

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllUpdateModelcs>>("api/PiditiToFacade/UpdatePicklistStatus", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllUpdateModelcs>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatus(string token, QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiToFacade/UpdateApprovedStatus", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatusToko(string token, QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiToFacade/UpdateApprovedStatusToko", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<List<DataNoKoli>>> GetDataNoKoli(string initials, Int32 toSideId)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();


            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataNoKoli>>>($"api/PiditiToFacade/GetDataNoKoli/{initials}/{toSideId}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataToko(string token, QueryModel<HeaderDetailDataTokoModelInsert> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataTokoModelInsert>>("api/PiditiToFacade/InsertHeaderAndDetailDataToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }
        public async Task<ResultModel<List<DataByInitialAndItemNo>>> GetDataByInitialAndItemNo(string token, string initials, string itemNo, string tosideid, string lottaw)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();


            try
            {
                tosideid = string.Concat("Token" + tosideid);
                itemNo = string.Concat("Rahasia" + itemNo);
                lottaw = string.Concat("kepo" + lottaw);

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>($"api/PiditiToFacade/GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<ReturnMessagePicklist>> InsertHeaderAndDetailPicklistTambahan(string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiToFacade/InsertHeaderAndDetailPicklistTambahan", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<byte[]>> GetDataSJKoli(string token, string initials, int departurSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetDataSJKoli/{initials}/{departurSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<HistoryInitialWithStatus>>> GetHistoryInitialWithStatus(string token, string initial)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>($"api/PiditiToFacade/GetHistoryInitialWithStatus/{initial}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<ReturnMessagePicklist>> InsertMasterItem(string token, QueryModel<MasterItemModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<MasterItemModel>>("api/PiditiToFacade/InsertMasterItem", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<Item>>> GetItemByItemNoMasterItem(string token, string itemNo)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<Item>>>($"api/PiditiToFacade/GetItemByItemNoMasterItem/{itemNo}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<DataScale>>> GetDetailDataDCScale(QueryModel<DataScale> Data, string token)
        {
            ResultModel<List<DataScale>> res = new ResultModel<List<DataScale>>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>("api/PiditiToFacade/GetDetailDataDCScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataScale>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<bool>> InsertDataRekonsileDCScale(QueryModel<DataScale> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>("api/PiditiToFacade/InsertDataRekonsileDCScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<bool>> SentDataScale(QueryModel<List<DataScale>> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>("api/PiditiToFacade/SentDataScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<bool>> UpdateDetailDataDCScale(QueryModel<List<DataScale>> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>("api/PiditiToFacade/UpdateDetailDataDCScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<QueryModel<EditItemName>>> UpdateItemName(string token, QueryModel<EditItemName> data)
        {
            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiToFacade/UpdateItemName", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<EditItemName>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<List<NoKoliData>>> GetDataByNoKoli(string token, string noKoli)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<NoKoliData>>>($"api/PiditiToFacade/GetDataByNoKoli/{noKoli}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<byte[]>> GetHistoryInitialWithStatusDownload(string token, String initial)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetHistoryInitialWithStatusDownload/{initial}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumberDC(string token, decimal itemNo, string initials, Int32 IdSite, string lottabel2)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

				lottabel2 = string.Concat("Rahasia" + lottabel2);
               
				var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiToFacade/GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottabel2}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
    }
}
