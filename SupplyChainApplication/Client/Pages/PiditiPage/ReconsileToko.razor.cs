using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using System.Linq;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.IdentityModel.Tokens;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ReconsileToko : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string ToSiteId { get; set; }

        [Parameter]
        public string WaveNumbers { get; set; }

        [Parameter]
        public string Initial { get; set; }

        [Parameter]
        public string NoKoli { get; set; }

        private string reason; // Untuk menyimpan edited QTY

        private bool isLoading = true;
        private bool isEditStatusPopupVisible = false;
        private List<HistoryRejectPicklistModel> historyReject;
        public List<ReconciledTokoHeader> ReconciledTokoHeaders { get; set; }
        private string SearchTerms { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        public bool IsDetailPopupVisible { get; set; } = false;
        private int selectedIdDetailPicklist;
        private List<DataByInitialAndItemNo> DetailData { get; set; } = new List<DataByInitialAndItemNo>();

        public List<DetailData> DetailDataDC { get; set; } = new List<DetailData>();
        private List<ReconciledTokoHeader> selectedItems = new List<ReconciledTokoHeader>();
        private ReconciledTokoHeader currentItemForEdit;
        private bool showMessageModal = false;
        private bool isHistoryRejectPopupVisible = false;

        private string message = "";
        private bool isDataNotFoundVisible = false;

        private bool IsDetailPopupVisibleDC = false;
        private string SelectedNoKoli { get; set; }
        public List<DataNoKoli> DataNoKoliItems { get; set; } = new List<DataNoKoli>();

        public string token;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;

            GetDataDO(Base64Decode(ToSiteId));
           
            var result = await PiditiService.GetReconciledTokoHeader(token,ToSiteId, Initial);
            if (result.isSuccess)
            {
                ReconciledTokoHeaders = result.Data;
            }
            var noKoliResult = await PiditiService.GetDataNoKoli(Initial, Convert.ToInt16(loginService.activeUser.location));
            if (noKoliResult.isSuccess)
            {
                DataNoKoliItems = noKoliResult.Data;
            }
            isLoading = false;
        }

        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private string GetRowStyle(ReconciledTokoHeader item)
        {
            if (item.Diferent < 0) return "background-color: #ffeb3b;";
            if (item.StatusName == "Cancel Toko" || item.StatusName == "Cancel DC")
            {
                return "background-color: #964B00; color: white;";
            }
            else if (item.AdjustedQtyPicklist == 0 || item.Diferent < 0)
            {
                return "background-color: #ff0000; color: white;";
            }

            if (item.Diferent == 0) return "background-color: transparent; color: black;";
            return "background-color: transparent;";
        }

       private void HandleCheckboxChange(ReconciledTokoHeader item)
        {
            selectedItems.Clear(); // Kosongkan list
            selectedItems.Add(item); // Tambahkan item baru ke list
        }




        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData))
            {
                Console.WriteLine("Base64 string is null or empty.");
                return string.Empty; // atau handle sesuai kebutuhan
            }

            // Bersihkan string dari karakter yang mungkin menyebabkan masalah saat dekode
            string cleanBase64String = base64EncodedData.Trim() // Menghapus spasi di awal dan akhir
                                             .Replace(" ", "+"); // Ganti spasi dengan +, karena spasi bisa jadi hasil dari encoding URL

            // Coba dekode, dan tangani kesalahan yang mungkin terjadi
            try
            {
                var base64EncodedBytes = Convert.FromBase64String(cleanBase64String);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error decoding Base64 string: {ex.Message}");
                return null; // Atau kembalikan nilai default yang sesuai
            }
        }
        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                ToSiteId = tmpVal[0].ToString();
                Initial = tmpVal[1].ToString();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }


        private IEnumerable<ReconciledTokoHeader> FilteredData => ReconciledTokoHeaders?
   .Where(item =>
       item.WaveNumber?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.ItemNo?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.Description?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.InternalShipmentNumber?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.Lottable2?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.UOM?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ReconciledTokoHeader> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);


       

        public bool AllItemsAdjustedQtyPicklistZero()
        {
            if (ReconciledTokoHeaders == null) return false;
            return ReconciledTokoHeaders.All(item => item.AdjustedQtyPicklist == 0) && !ReconciledTokoHeaders.Any(item => item.AdjustedQtyPicklist < 0);
        }

        public async Task UpdateSingleDetailData(DataByInitialAndItemNo detailData)
        {
            var updateModel = new UpdateRejectDetailDataTokoStatus
            {
                IdDetailDataToko = (int)detailData.IdDetailDataToko,
                Initial = detailData.Initial.ToString(),
                ItemNo = detailData.ItemNo.ToString(),
            };

            QueryModel<UpdateRejectDetailDataTokoStatus> acong = new QueryModel<UpdateRejectDetailDataTokoStatus>();
            acong = new QueryModel<UpdateRejectDetailDataTokoStatus>();
            acong.Data = new UpdateRejectDetailDataTokoStatus();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt16(loginService.activeUser.location);


            var result = await PiditiService.UpdateRejectDetailDataTokoStatus(token, acong);

            if (result.isSuccess)
            {
                IsDetailPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();

            }
            else
            {
                IsDetailPopupVisible = false;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }
        public async Task ViewSelectedDetails()
        {
            isLoading = true;
            DetailData.Clear();
            bool isDataFound = false;
            foreach (var item in selectedItems)
            {
                string waveNumberDecimal = item.Initial.ToString();
                string lottaw = item.Lottable2.ToString();
             

                var dataFound = await ViewDetail(waveNumberDecimal, item.ItemNo, ToSiteId, lottaw);
                if (dataFound)
                {
                    isDataFound = true;
                }
            }

            if (isDataFound)
            {
                IsDetailPopupVisible = true;
            }
            else
            {
                isDataNotFoundVisible = true;
            }
            isLoading = false;
        }

        public async Task<bool> ViewDetail(string initials, string itemNo, string tosideid, string lottaw)
        {
			lottaw = Base64Encode(lottaw);
			var result = await PiditiService.GetDataByInitialAndItemNo(token, initials, itemNo, tosideid, lottaw);
            if (result.isSuccess && result.Data != null && result.Data.Any())
            {
                DetailData.AddRange(result.Data);
                return true;
            }
            return false;
        }

        public async Task ViewSelectedDetailsDC()
        {
            isLoading = true;
            DetailDataDC.Clear();
            bool isDataFound = false;
            foreach (var item in selectedItems)
            {
                string waveNumberDecimal = item.Initial.ToString();
				string lottablenya = item.Lottable2?.ToString() ?? "";



				var dataFound = await ViewDetailDC(decimal.Parse(item.ItemNo), waveNumberDecimal, Convert.ToInt16(loginService.activeUser.location), lottablenya);
                if (dataFound)
                {
                    isDataFound = true;
                }
            }

            if (isDataFound)
            {
                IsDetailPopupVisibleDC = true;
            }
            else
            {
                isDataNotFoundVisible = true;
            }
            isLoading = false;
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<bool> ViewDetailDC(decimal itemNo, string initials, Int16 IdSite, string lottable2)
		{
			// Mengganti nilai null atau string kosong dengan string kosong secara eksplisit
			
            lottable2 = Base64Encode(lottable2);

			var result = await PiditiService.GetDetailDataByItemNoAndWaveNumberDC(token, itemNo, initials, Convert.ToInt16(loginService.activeUser.location), lottable2);
			if (result.isSuccess && result.Data != null && result.Data.Any())
			{
				DetailDataDC.AddRange(result.Data);
				return true;
			}
			return false;
		}



		//private async Task GetDataByWaveNumber()
		//{
		//    var result = await PiditiService.GetDataByWaveNumber(token,Initial);
		//    if (result.isSuccess && result.Data != null)
		//    {
		//        using (var stream = new MemoryStream(result.Data))
		//        {
		//            await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReconciledDC.pdf", "application/pdf", stream.ToArray());
		//        }
		//    }
		//    else Console.WriteLine("Error: " + result.ErrorMessage);
		//}

		private bool showModal = false;

        private void ToggleModal()
        {
            showModal = !showModal;
        }

        //private void OnChangeNoKoli(ChangeEventArgs e)
        //{
        //    SelectedNoKoli = e.Value.ToString();
        //}

       private void Sitenya(ChangeEventArgs e)
    {
        SelectedNoKoli = e.Value.ToString();
        StateHasChanged();
    }

        private async Task ConfirmSelection(string noKoli)
        {
            isLoading = true;


            // Gunakan noKoli sebagai parameter
            var result = await PiditiService.GetDataByWaveNumbertoko(token, Initial,  Convert.ToInt16(loginService.activeUser.location), noKoli);
            if (result.isSuccess && result.Data != null)
            {
                // Handle the response
                await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "DataByWaveNumbertoko.pdf", "application/pdf", result.Data);
            }
            else
            {
                Console.WriteLine("Error: " + result.ErrorMessage);
            }
            isLoading = false;
            IsDetailPopupVisibleDC = false; // Tutup modal setelah selesai
        }

        private void OpenEditPopupStatus(ReconciledTokoHeader item)
        {
            currentItemForEdit = item;
            isEditStatusPopupVisible = true;
        }

        private async Task ShowHistoryrEJECTPicklist(int idDetailPicklist)
        {
            selectedIdDetailPicklist = idDetailPicklist;
            var result = await PiditiService.GetHistoryRejectPicklistByDetailId(token, idDetailPicklist);
            if (result.isSuccess && result.Data != null)
            {
                historyReject = result.Data;
                isHistoryRejectPopupVisible = true;
            }
            else
            {
                // Handle error atau tampilkan pesan tidak ada data
            }

        }
        public async Task UpdateSingleDetailDataPicklist()
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                // Tampilkan alert jika 'reasonnya' kosong
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new PicklistUpdateModel
            {
                IdDetailPicklists = currentItemForEdit.IdDetailPicklist,
                Initial = currentItemForEdit.Initial,
                ItemNo = currentItemForEdit.ItemNo,
                Reasonnya = reason,
                AuditUsername = loginService.activeUser.userName.ToString(),
                AuditActivity = 'U'
            };

            QueryModel<PicklistUpdateModel> acong = new QueryModel<PicklistUpdateModel>();
            acong = new QueryModel<PicklistUpdateModel>();
            acong.Data = new PicklistUpdateModel();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt16(loginService.activeUser.location);

          

            var result = await PiditiService.UpdateDetailDataPicklistStatusToko(token, acong);

            if (result.isSuccess)
            {
                IsDetailPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();
                isEditStatusPopupVisible = false;

            }
            else
            {
                IsDetailPopupVisible = false;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }



    }
}
