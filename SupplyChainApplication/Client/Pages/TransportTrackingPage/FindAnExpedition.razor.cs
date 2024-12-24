using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;
using Blazored.SessionStorage;
using Location = SupplyChainApplication.Shared.MainModel.Location;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Client.Services.CrossDock;
using OneOf.Types;
using AntDesign;
using static SupplyChainApplication.Client.Pages.TransportTrackingPage.FindAnExpedition;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
    public partial class FindAnExpedition : ComponentBase
    {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        private string message = "";
        private string errorMessage = "";
        private string token;
        private bool isLoading = true;

        public List<SearchExpeditionModel> SearchExpedition { get; set; } = new List<SearchExpeditionModel>();

        private Location location = new();

        private List<SuggestExpeditionModel> SuggestExpeditionData = new List<SuggestExpeditionModel>();
        public string SelectedExpedition { get; set; }
        private LoginUser user { get; set; } = new LoginUser();
        private bool searchPerformed = false;

        List<string> DataItemErr = new List<string>();
   

        List<TransportTrackingInitial> TransportTrackingVendor = new List<TransportTrackingInitial>();
        private string SupplierTokoSelecteds = string.Empty;


        private string ToSiteIdSelected { get; set; } = string.Empty; // Untuk menyimpan ToSiteId
        private string FullLocationInfo { get; set; } = string.Empty;

        private bool isModalVisible = false;
        private string reasonnya;
        private bool showOtherReasonInput = false;
        private bool isEditPopupVisible = false;
        private bool isConfirmSave = false;
        private bool isGanjilGenap = false;
        public class InputContainer
        {
            public string SupplierTokoSelected { get; set; } = string.Empty;
        }

      
        List<InputContainer> inputContainers = new List<InputContainer>();



        protected override async Task OnInitializedAsync()
        {
            token = SessionStorage.GetItem<string>("token");
            inputContainers.Add(new InputContainer());
            
            await base.OnInitializedAsync();


            var updateModelGetHeaderPicklistToko = new GetInitialTransportTracking
            {
                FromSite = Convert.ToInt32(loginService.activeUser.location)
            };

            QueryModel<GetInitialTransportTracking> acong = new QueryModel<GetInitialTransportTracking>
            {
                Data = updateModelGetHeaderPicklistToko
            };

            var result = await TransportTrackingService.SearchExpedition(acong, token);
           
            if (result.isSuccess)
            {
                // Menugaskan result.Data langsung ke SearchExpedition
                SearchExpedition = result.Data;

                isLoading = false;
            }
            else
            {
                errorMessage = "Failed to load expeditions.";
                isLoading = false;
            }
            getLocationsByCompany();

            await LoadMaster();

        }

        private async Task SaveCancel()
        {
            isEditPopupVisible = true;
           



        }

        private async Task SaveCancelGanjilGenap()
        {
            isGanjilGenap = true;
            isConfirmSave = false;



        }


        private string selectedReason
        {
            get => reasonnya;
            set
            {
                reasonnya = value;
                showOtherReasonInput = value == "OTHER";

                // Only set reasonnya for OTHER, else use selected option value
                if (!showOtherReasonInput)
                {
                    reasonnya = value;
                }

                StateHasChanged(); // Update the UI
            }
        }

        private async Task SentCancel(string idheaderlpdc)
        {
            var itemsToRemove = new List<SuggestExpeditionModel>();
            string msg = string.Empty;
            foreach (var item in SuggestExpeditionData.ToList())
            {
                try
                {

                    var updateModelsss = new SentScanLPDCCancel
                    {


                        IdHeaderLPDC = idheaderlpdc,
                        Reason = reasonnya

                    };


                    QueryModel<SentScanLPDCCancel> acong = new QueryModel<SentScanLPDCCancel>();
                    acong = new QueryModel<SentScanLPDCCancel>();

                    acong.Data = updateModelsss;
                    acong.locationid = Convert.ToInt32(loginService.activeUser.location);
                    acong.userEmail = loginService.activeUser.userName;


                    var canceldata = await TransportTrackingService.CancelData(token, acong);
                    msg = canceldata.Data.message.ToString();

                    if (canceldata.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        user.locationId = "99999";
                       
                        
                        isEditPopupVisible = false;
                    }
                    else
                    {
                        DataItemErr.Add(msg);
                        break;
                    }



                }

                catch (Exception ex)
                {
                    message = "Exception occurred: " + ex.Message;

                }
            }
            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);


                foreach (var item in itemsToRemove)
                {
                    SuggestExpeditionData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }

        private void AddNewContainer()
        {
            // Tambahkan container baru ke dalam list
            inputContainers.Add(new InputContainer());
            StateHasChanged(); // Memperbarui UI untuk menampilkan input baru
        }

        private async Task LoadMaster()
        {
            try
            {
                // Pastikan token valid
                if (string.IsNullOrEmpty(token))
                {
                    token = SessionStorage.GetItem<string>("token");
                }

                TransportTrackingVendor.Clear();

                var updateModelGetHeaderPicklistToko = new GetInitialTransportTracking
                {
                    FromSite = Convert.ToInt32(loginService.activeUser.location)
                };

                QueryModel<GetInitialTransportTracking> acong = new QueryModel<GetInitialTransportTracking>
                {
                    Data = updateModelGetHeaderPicklistToko
                };

                var VendorData = await TransportTrackingService.GetInitialTransportTrackingService(acong, token);

                if (VendorData.isSuccess && VendorData.Data.Any())
                {
                    // Mengambil semua data dan menambahkannya ke dalam TransportTrackingVendor
                    var groupedData = VendorData.Data
                        .Select(g => new TransportTrackingInitial
                        {
                            Initial = g.Initial,
                            ToSiteId = g.ToSiteId
                        }).ToList();

                    // Tambahkan semua data yang telah diproses ke dalam list
                    TransportTrackingVendor.AddRange(groupedData);
                }
                else
                {
                    errorMessage = "Data Vendor tidak ditemukan atau kosong.";
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                errorMessage = $"Terjadi kesalahan saat memuat data Vendor: {ex.Message}";
                TransportTrackingVendor.Clear();
            }
        }




        private void OnSupplierTokoChanged(ChangeEventArgs e, int index)
        {
            var selectedInitial = e.Value?.ToString()?.Trim();

            if (!string.IsNullOrEmpty(selectedInitial))
            {
                // Cek apakah Initial sudah ada di dalam list inputContainers
                if (inputContainers.Any(container => container.SupplierTokoSelected == selectedInitial))
                {
                    // Tampilkan alert jika Initial sudah ada
                    JSRuntime.InvokeVoidAsync("alert", "INITIAL SUDAH ADA");

                    // Hapus item yang baru diinput jika terjadi duplikasi
                    if (index > 0 && index < inputContainers.Count)
                    {
                        inputContainers.RemoveAt(index);
                        StateHasChanged(); // Memperbarui UI
                    }
                    return; // Keluar dari metode ini karena kondisi duplikasi ditemukan
                }

                var selectedItem = TransportTrackingVendor.FirstOrDefault(x => x.Initial == selectedInitial);

                if (selectedItem != null)
                {
                    // Cek apakah ToSiteIdSelected sudah ada dan berbeda dengan selectedItem.ToSiteId
                    if (!string.IsNullOrEmpty(ToSiteIdSelected) && ToSiteIdSelected != selectedItem.ToSiteId)
                    {
                        // Jika ToSiteIdSelected berbeda, tampilkan alert dan hapus input baru
                        JSRuntime.InvokeVoidAsync("alert", "HARUS SATU PENGIRIMAN.");

                        // Hapus item yang baru diinput jika terjadi perbedaan
                        if (index > 0 && index < inputContainers.Count)
                        {
                            inputContainers.RemoveAt(index);
                            StateHasChanged(); // Memperbarui UI
                        }
                        return; // Keluar dari metode ini karena kondisi berbeda ditemukan
                    }

                    // Jika tidak berbeda atau ini adalah input pertama
                    inputContainers[index].SupplierTokoSelected = selectedItem.Initial;
                    ToSiteIdSelected = selectedItem.ToSiteId;

                    // Cari lokasi yang cocok dengan ToSiteIdSelected dan update FullLocationInfo
                    var selectedLocation = loginService.locationsList.FirstOrDefault(x => x.locationId == ToSiteIdSelected);
                    if (selectedLocation != null)
                    {
                        FullLocationInfo = $"{ToSiteIdSelected} - {selectedLocation.locationName}";
                    }
                    else
                    {
                        FullLocationInfo = ToSiteIdSelected;
                    }
                }
                else
                {
                    inputContainers[index].SupplierTokoSelected = "";
                    ToSiteIdSelected = "";
                    FullLocationInfo = "";
                }
            }
            else
            {
                inputContainers[index].SupplierTokoSelected = "";
                ToSiteIdSelected = "";
                FullLocationInfo = "";
            }

            StateHasChanged(); // Perbarui UI
        }




        private void RemoveContainer(int index)
        {
            if (index >= 0 && index < inputContainers.Count)
            {
                inputContainers.RemoveAt(index);
                StateHasChanged(); // Memperbarui UI untuk menampilkan perubahan
            }
        }



        public async Task ConfirmSelected()
        {
            try
            {
                token = sessionStorage.GetItem<string>("token");
                var updateModelGetHeaderPicklistToko = new SearchExpeditionModel
                {
                    Type = SelectedExpedition,
                    Brand = ""
                };

                QueryModel<SearchExpeditionModel> acong = new QueryModel<SearchExpeditionModel>
                {
                    Data = updateModelGetHeaderPicklistToko,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await TransportTrackingService.SuggestExpedition(acong, token);

                if (result.isSuccess && result.Data.Any())
                {
                    var groupedData = result.Data
                        .GroupBy(x => new { x.IdHeaderLPDC })
                        .Select(g => new SuggestExpeditionModel
                        {
                            IdHeaderLPDC = g.Key.IdHeaderLPDC,
                            TransporterName = g.First().TransporterName,
                            Plat_Nomor = g.First().Plat_Nomor,
                            Jenis_Kendaraan = g.First().Jenis_Kendaraan,
                            Type = g.First().Type
                        }).FirstOrDefault();

                    if (groupedData != null)
                    {
                        SuggestExpeditionData.Clear(); // Hapus semua data lama sebelum menambah yang baru
                        SuggestExpeditionData.Add(groupedData);
                    }

                    searchPerformed = false; // Set ke false karena data ditemukan
                    errorMessage = string.Empty;
                }
                else
                {
                    SuggestExpeditionData.Clear(); // Hapus data lama jika data tidak ditemukan
                    searchPerformed = true; // Set ke true karena data tidak ditemukan
                    errorMessage = "Data tidak ditemukan";
                }
            }
            catch (Exception ex)
            {
                SuggestExpeditionData.Clear(); // Hapus data lama jika terjadi kesalahan
                searchPerformed = true; // Set ke true karena terjadi kesalahan
                message = "Exception occurred: " + ex.Message;
            }
        }




        private async void getLocationsByCompany()
        {
            try
            {
                user.companyId = 1;

                location.Condition = $"a.CompanyId=1";
                location.PageIndex = 1;
                location.PageSize = 100;
                location.FieldOrder = "a.CompanyId";
                location.MethodOrder = "ASC";

                var res = await loginService.getCompanyLocation(location);

                if (res.isSuccess)
                {
                    user.locationId = "99999";
                    loginService.locationsList = res.Data;
                }
                else
                {
                    user.locationId = "99999";

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }




      
        private void OnExpeditionChanged(ChangeEventArgs e)
        {
            SelectedExpedition = e.Value.ToString();
        }


        private async Task OpenPopUpConfirm()
        {
            isConfirmSave = true;

        }

            private async Task SimpanExpedition(string idheaderlpdc)
        {
            token = sessionStorage.GetItem<string>("token");
            var itemsToRemove = new List<SuggestExpeditionModel>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop

          
            var transportTrackingInitialList = inputContainers
                .Select(container => new SentInitial
                {
                    Initial = container.SupplierTokoSelected
                }).ToList();

            foreach (var item in SuggestExpeditionData.ToList()) // Menggunakan ToList untuk menghindari modifikasi koleksi saat iterasi
            {
                try
                {
                    var sentSuggestExpeditionDC = new SentSuggestExpedition
                    {
                        IdHeaderLPDC = idheaderlpdc,
                        ToSideID = ToSiteIdSelected,
                        Initial = SupplierTokoSelecteds
                    };

                    // Step 2: Membuat model bundling dengan list TransportTrackingInitial
                    var acong = new QueryModel<TransportTrackingInitialMoel>
                    {
                        Data = new TransportTrackingInitialMoel
                        {
                            SentScanLPDC = sentSuggestExpeditionDC,
                            TransportTrackingInitial = transportTrackingInitialList // Kirim list dari inputContainers
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentSuggestExpeditionData(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        FullLocationInfo = "";
                        SupplierTokoSelecteds = string.Empty;
                       
                        SearchExpedition.Clear();
                        isConfirmSave = false;
                    }
                    else
                    {
                        DataItemErr.Add(msg);
                        break;
                    }


                }
                catch (Exception ex)
                {
                    message = "Exception occurred: " + ex.Message;
                    break;
                }
            }

            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);

                foreach (var item in itemsToRemove)
                {
                    SuggestExpeditionData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }

            // Re-initialize the data after processing all items
            await OnInitializedAsync();
        }

        private string IsOddOrEven(int number)
        {
            return number % 2 == 0 ? "GENAP" : "GANJIL";
        }

        private int GetLastDigit(string platNomor)
        {
            // Ambil hanya digit dari platNomor
            var digits = new string(platNomor.Where(char.IsDigit).ToArray());

            // Jika tidak ada digit, kembalikan 0
            if (digits.Length == 0)
            {
                return 0;
            }

            // Ambil digit terakhir
            return int.Parse(digits.Last().ToString());
        }

    }



   
}
