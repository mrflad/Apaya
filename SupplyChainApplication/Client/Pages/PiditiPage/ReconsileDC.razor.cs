using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.Office2010.Drawing.Charts;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ReconsileDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string Initial { get; set; }




        [Parameter]
        public string DepartureSite { get; set; }

        private bool isLoading = true;
        public List<ReconciledDC> ReconsileDcs { get; set; }
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        public bool IsDetailPopupVisible { get; set; } = false;
        public List<DetailData> DetailData { get; set; } = new List<DetailData>();

        private List<ReconciledDC> selectedItems = new List<ReconciledDC>();

        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;

        private bool isEditPopupVisible = false;


        private bool isEditStatusPopupVisible = false;

        private bool isHistoryRejectPopupVisible = false;

        private ReconciledDC currentItemForEdit;


        private int editedQty; // Untuk menyimpan edited QTY
        private string reasonnya; // Untuk menyimpan edited QTY
        private string reason; // Untuk menyimpan edited QTY

        private string reasonnyaReject;


        private bool isHistoryPopupVisible = false;
        private List<HistoryEditPicklistModel> historyData;

        private List<HistoryRejectPicklistModel> historyReject;
        private int selectedIdDetailPicklist;

        public string token;
        private bool isRejectApprove = false;
        private bool isModalVisible = false;
        private bool isWaveNumberPopupVisible = false;

        private string selectedWaveNumber;

        public List<GetWavenumberDC> GetWavenumberDCs { get; set; }
        private string ReasonRejectWave;


        private List<string> pagePrivileges = new();
        private bool CanDo(string code) =>
        pagePrivileges?.Any(p => string.Equals(p?.Trim(), code, StringComparison.OrdinalIgnoreCase)) == true;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            try
            {
                token = sessionStorage.GetItem<string>("token");

                GetDataDO(Base64Decode(DepartureSite));

                var updateModelGetHeaderPicklist = new ReconciledDCGet
                {
                    
                    Initial = Initial
                   
                    
                };


                QueryModel<ReconciledDCGet> acong = new QueryModel<ReconciledDCGet>();
                acong = new QueryModel<ReconciledDCGet>();
                acong.Data = new ReconciledDCGet();
                acong.Data = updateModelGetHeaderPicklist;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);



                


                var result = await PiditiService.GetReconciledDCHeader(acong, token);
                if (result.isSuccess)
                {
                    ReconsileDcs = result.Data;
                }

            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            isLoading = false;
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


        private void ConfirmSelected()
        {
            isRejectApprove = true;
            isModalVisible = true;

            StateHasChanged();
        }

        private void OpenRejectPopupForSelected()
        {
            isRejectApprove = false;
            isModalVisible = true;

            StateHasChanged();

        }

        private async Task SaveEditReject()
        {
            if (string.IsNullOrWhiteSpace(reasonnyaReject))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new AllUpdateModelcs
            {

                Reasonnya = reasonnyaReject,
                Initial = Initial
            };

            QueryModel<AllUpdateModelcs> acong = new QueryModel<AllUpdateModelcs>();
            acong = new QueryModel<AllUpdateModelcs>();
            acong.Data = new AllUpdateModelcs();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.UpdatePicklistStatus(token, acong);

            if (result.isSuccess)
            {
                isModalVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();
            }
            else
            {
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }

        private async Task SaveEditApproved()
        {
            var updateModel = new AllApprovedModelcs
            {


                Initial = Initial
            };

            QueryModel<AllApprovedModelcs> acong = new QueryModel<AllApprovedModelcs>();
            acong = new QueryModel<AllApprovedModelcs>();
            acong.Data = new AllApprovedModelcs();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);



            var result = await PiditiService.UpdateApprovedStatus(token, acong);

            if (result.isSuccess)
            {
                isModalVisible = false;
                await JSRuntime.InvokeVoidAsync("alert", "Data successfully updated.");
                await OnInitializedAsync();
            }
            else
            {
                isModalVisible = false;
                await JSRuntime.InvokeVoidAsync("alert", "Error occurred: " + result.ErrorMessage);
                await OnInitializedAsync();
            }
        }


        public async Task LoadWaveNumbers()
        {
            isLoading = true;

            var getWavenumberAllDc = new ReconciledDCGet
            {

                Initial = Initial


            };


            QueryModel<ReconciledDCGet> acong = new QueryModel<ReconciledDCGet>();
            acong = new QueryModel<ReconciledDCGet>();
            acong.Data = new ReconciledDCGet();
            acong.Data = getWavenumberAllDc;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);






            var result = await PiditiService.GetWavenumberDC(acong, token);

            if (result.isSuccess)
            {
                GetWavenumberDCs = result.Data;
            }
            else
            {
                Console.WriteLine("Error: " + result.ErrorMessage);
            }
            isLoading = false;
            isWaveNumberPopupVisible = true; // Asumsi ada flag untuk menampilkan popup
            StateHasChanged();
        }
        private void WaveNumberSelected(ChangeEventArgs e)
        {
            selectedWaveNumber = e.Value.ToString();
        }

        public async Task UpdateRejectWaveNumberDC()
        {
            if (string.IsNullOrWhiteSpace(ReasonRejectWave))
            {
                // Tampilkan alert jika 'reasonnya' kosong
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new RejectWaveNumberDCModel
            {
                WaveNumber = selectedWaveNumber,
                ReasonReject = ReasonRejectWave,
                Initial = Initial

            };


            QueryModel<RejectWaveNumberDCModel> acong = new QueryModel<RejectWaveNumberDCModel>();
            acong = new QueryModel<RejectWaveNumberDCModel>();
            acong.Data = new RejectWaveNumberDCModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);




            var result = await PiditiService.RejectWaveNumberDCALL(token, acong);

            if (result.isSuccess)
            {
                IsDetailPopupVisible = false;
                isWaveNumberPopupVisible = false;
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



        private void GetDataDO(string dataURL)
        {
            try
            {
                var tmpVal = dataURL.Split(";");
                DepartureSite = tmpVal[0];
                Initial = tmpVal[1];

                // Ambil privileges bila dikirim, trimming & buang empty
                if (tmpVal.Length > 2 && !string.IsNullOrWhiteSpace(tmpVal[2]))
                {
                    pagePrivileges = tmpVal[2]
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .ToList();
                }
                else
                {
                    pagePrivileges = new(); // default: kosong -> semua tombol tersembunyi
                }
            }
            catch { /* abaikan */ }
        }




        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private string GetRowStyle(ReconciledDC item)
        {
            if (item.Diferent < 0) return "background-color: #ffeb3b;";
            if (item.StatusName == "Cancel DC" || item.StatusName == "Cancel Toko") 
            {
                return "background-color: #964B00; color: white;";
            }else if (item.AdjustedQtyPicklist == 0 || item.Diferent < 0) 
            {
                return "background-color: #ff0000; color: white;";
            }
          
            if (item.Diferent == 0) return "background-color: transparent; color: black;";
            return "background-color: transparent;";
        }

        private void HandleCheckboxChange(ReconciledDC item)
        {
            selectedItems.Clear(); // Kosongkan list
            selectedItems.Add(item); // Tambahkan item baru ke list
        }

        public async Task ViewSelectedDetails()
        {
            isLoading = true;
            DetailData.Clear();
            bool isDataFound = false;


            foreach (var item in selectedItems)
            {
                string waveNumberDecimal = item.Initial.ToString();

                DetailData detailData = new DetailData();
                detailData.ItemNo = item.ItemNo.ToString();
                detailData.Initial = item.Initial.ToString();
                detailData.Lottable2 = item.Lottable2.ToString();


                var dataFound = await ViewDetail(detailData);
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



        public async Task<bool> ViewDetail(DetailData detailData)
        {


            var updateModel = new DetailDataDataDC
            {

                ItemNo = detailData.ItemNo.ToString(),
                Initial = detailData.Initial.ToString(),
                Lottable2 = detailData.Lottable2.ToString(),
            };


            QueryModel<DetailDataDataDC> acong = new QueryModel<DetailDataDataDC>();
            acong = new QueryModel<DetailDataDataDC>();
            acong.Data = new DetailDataDataDC();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);
           

                var result = await PiditiService.GetDetailDataByItemNoAndWaveNumber(acong, token);


                if (result.isSuccess && result.Data != null && result.Data.Any())
                {
                    DetailData.AddRange(result.Data);
                    return true;
                }
                return false;
            
            }




        private async Task DownloadReconciledDC()
        {

            var updateModelReconcile = new KoliDataModel
            {


                Initial = Initial

            };


            QueryModel<KoliDataModel> ReconciledDCPost = new QueryModel<KoliDataModel>();
            ReconciledDCPost = new QueryModel<KoliDataModel>();
            ReconciledDCPost.Data = new KoliDataModel();
            ReconciledDCPost.Data = updateModelReconcile;
            ReconciledDCPost.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetReconciledDC(ReconciledDCPost, token);

            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReconciledDC_"+ Initial + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        private IEnumerable<ReconciledDC> FilteredData => ReconsileDcs?
   .Where(item =>
       item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.ItemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.Description?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.InternalShipmentNumber?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.Lottable2?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.WaveNumber?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.UOM?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ReconciledDC> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);


        private async Task GetDataByWaveNumber()
        {

            var updateModelNoKoli = new KoliDataModel
            {


                Initial = Initial

            };


            QueryModel<KoliDataModel> printkoli = new QueryModel<KoliDataModel>();
            printkoli = new QueryModel<KoliDataModel>();
            printkoli.Data = new KoliDataModel();
            printkoli.Data = updateModelNoKoli;
            printkoli.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDataByWaveNumber(printkoli, token);



            
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "KertasKoli_" + Initial + ".pdf", "application/pdf", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        private async Task GetDataSJKoli()
        {
            var updateModelsss = new KoliDataModel
            {

                
                Initial = Initial
               
            };


            QueryModel<KoliDataModel> acong = new QueryModel<KoliDataModel>();
            acong = new QueryModel<KoliDataModel>();
            acong.Data = new KoliDataModel();
            acong.Data = updateModelsss;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDataSJKoli(acong, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "SJKoli_" + Initial + ".pdf", "application/pdf", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        public bool AllItemsAdjustedQtyPicklistZero()
        {
            if (ReconsileDcs == null) return true;

            bool allAdjustedQtyNotZero = ReconsileDcs.All(item => item.IsBalanced != true);

            return allAdjustedQtyNotZero ;


        }



        public async Task UpdateSingleDetailData(DetailData detailData)
        {
            var updateModel = new DetailDataDCStatusUpdateModel
            {
                IdDetailDataDC = (int)detailData.IdDetailDataDC,
                Initial = detailData.Initial.ToString(),
                ItemNo = detailData.ItemNo.ToString(),
            };


            QueryModel<DetailDataDCStatusUpdateModel> acong = new QueryModel<DetailDataDCStatusUpdateModel>();
            acong = new QueryModel<DetailDataDCStatusUpdateModel>();
            acong.Data = new DetailDataDCStatusUpdateModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.UpdateDetailDataDCStatus(token, acong);

         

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
                AuditUsername = "tegar.wirawan@mitra10.com",
                AuditActivity = 'U'
            };


            QueryModel<PicklistUpdateModel> acong = new QueryModel<PicklistUpdateModel>();
            acong = new QueryModel<PicklistUpdateModel>();
            acong.Data = new PicklistUpdateModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);




            var result = await PiditiService.UpdateDetailDataPicklistStatus(token, acong);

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


        private async Task ShowHistoryEditPicklist(int id)
        {


            var updateModel = new ReconciledDCModel
            {
                IdDetailPicklist = id

            };

            QueryModel<ReconciledDCModel> acong = new QueryModel<ReconciledDCModel>();
            acong = new QueryModel<ReconciledDCModel>();
            acong.Data = new ReconciledDCModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

           
            var result = await PiditiService.GetHistoryEditPicklistByDetailId(acong, token);
           
            if (result.isSuccess && result.Data != null)
            {
                historyData = result.Data;
                isHistoryPopupVisible = true;
            }
            else
            {
                // Handle error atau tampilkan pesan tidak ada data
            }

        }

        private async Task ShowHistoryrEJECTPicklist(int idDetailPicklist)
        {
            var updateModel = new ReconciledDCModel
            {
                IdDetailPicklist = idDetailPicklist

            };

            QueryModel<ReconciledDCModel> acong = new QueryModel<ReconciledDCModel>();
            acong = new QueryModel<ReconciledDCModel>();
            acong.Data = new ReconciledDCModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetHistoryRejectPicklistByDetailId(acong, token);


          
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

        private void OpenEditPopupStatus(ReconciledDC item)
        {
            currentItemForEdit = item;
            isEditStatusPopupVisible = true;
        }

        private void OpenEditPopup(ReconciledDC item)
        {
            currentItemForEdit = item;
            isEditPopupVisible = true;
        }


        private async Task SaveEdit()
        {
            if (string.IsNullOrWhiteSpace(reasonnya))
            {
                // Tampilkan alert jika 'reasonnya' kosong
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }

            if (editedQty > currentItemForEdit.OriginalTotalQtyPicklist)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Jumlah yang diinput tidak boleh lebih besar dari {currentItemForEdit.OriginalTotalQtyPicklist}.");
                return;
            }

            if (editedQty == 0 )
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Tidak Boleh 0");
                return;
            }

            var updateModel = new PicklistDetailUpdateModel
            {
                IdDetailPicklist = currentItemForEdit.IdDetailPicklist, // asumsikan ini ada pada currentItemForEdit
                NewTotalQty = editedQty, // Mengubah string editedQty menjadi integer
                Reasonnya = reasonnya, // Mengubah string editedQty menjadi integer
               
                


            };

            QueryModel<PicklistDetailUpdateModel> acong = new QueryModel<PicklistDetailUpdateModel>();
            acong = new QueryModel<PicklistDetailUpdateModel>();
            acong.Data = new PicklistDetailUpdateModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            // Kirim data ke server melalui PiditiService
            var result = await PiditiService.UpdateAndLogDetailPicklistTotalQty(token, acong);
            if (result.isSuccess)
            {
                // Handle jika sukses
                Console.WriteLine("Update berhasil!");
                editedQty = 0;
                reasonnya = string.Empty;
                isEditPopupVisible = false;
                // Mungkin refresh data atau tampilkan pesan sukses

                await OnInitializedAsync();
            }
            else
            {
                // Handle jika gagal
                Console.WriteLine($"Update gagal! Error: {result.ErrorMessage}");
                // Mungkin tampilkan pesan error
                await OnInitializedAsync();
            }
            isEditPopupVisible = false;
        }
        private void NavigateToUploadPicklistTambahan(string initial, string toSiteName)
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{initial};{toSiteName}");
            NavigationManager.NavigateTo($"/UploadPicklistTambahan/{tempurl}");
        }


        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public bool IsAnyItemValid()
        {
            return ReconsileDcs != null && ReconsileDcs.Any(item => item.IdStatus == 1);
        }




    }
}
