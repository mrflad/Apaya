using AntDesign;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class MasterItemAdd : ComponentBase
    {
        private string _itemno;
        private string _itemname;
        private string _barcode;
        private string _ItemNoSeacrhnya;
        private List<MasterItem> loadedData = new List<MasterItem>(); // Pastikan list ini diinisialisasi

        private List<Item> loadedDataSearch = new List<Item>(); // Pastikan list ini diinisialisasi
                                                                // Inisialisasi dictionary untuk menyimpan status edit
        public Dictionary<string, bool> EditStatus { get; set; } = new Dictionary<string, bool>();
        public Dictionary<int, string> ItemEditValues { get; set; } = new Dictionary<int, string>();


        [Inject]
        private IPiditiService piditiService { get; set; }
        private bool isLoading = false;

        private string message = "";

        private string errorMessage;
        private string messageClass = "";

        [Inject]
        private IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        private bool dataLoaded = false; // Penanda apakah data sudah dimuat
        private bool showSearchResults = false;



        public string ItemNo
        {
            get => _itemno;
            set => _itemno = value;
        }

        public string ItemNoSeacrh
        {
            get => _ItemNoSeacrhnya;
            set => _ItemNoSeacrhnya = value;
        }

        public string ItemName
        {
            get => _itemname;
            set => _itemname = value;
        }

        public string Barcode
        {
            get => _barcode;
            set => _barcode = value;
        }
        private string token;

        private bool searchResultsLoaded = false;

        protected override async Task OnInitializedAsync()
        {


            token = sessionStorage.GetItem<string>("token");


            //    isLoading = true;
            //    var initialResult = await PiditiService.GenerateInitial();
            //    if (initialResult.isSuccess && initialResult.Data != null)
            //    {
            //        // Konversi initialResult.Data ke string
            //        initialDataText = initialResult.Data.NewInitial;
            //    }
            //    else
            //    {
            //        initialDataText = "Failed to load initial data";
            //    }
            //    isLoading = false;
        }

        private async Task SearchDataMasterItem()
        {

            showSearchResults = true;
            StateHasChanged();
        }


        private async Task SearchData()
        {
            isLoading = true;
            StateHasChanged();



            var updateModelsss = new ItemModel
            {


                ItemNo = ItemNoSeacrh

            };


            QueryModel<ItemModel> acong = new QueryModel<ItemModel>();
            acong = new QueryModel<ItemModel>();
            acong.Data = new ItemModel();
            acong.Data = updateModelsss;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var searchResults = await PiditiService.GetItemByItemNoMasterItem(acong, token);

           
            isLoading = false;

            if (searchResults.isSuccess && searchResults.Data != null)
            {
                loadedDataSearch = searchResults.Data.Select(item => new Item
                {
                    IdItem = item.IdItem,
                    ItemNo = item.ItemNo,
                    ItemName = item.ItemName,
                    Barcode = item.Barcode
                }).ToList();
                searchResultsLoaded = true;
            }
            else
            {
                loadedDataSearch.Clear();
                searchResultsLoaded = true; // Ini diubah menjadi true untuk menunjukkan pencarian selesai tapi tidak menemukan data
            }
            StateHasChanged();
        }




        private async Task AddData()
        {


            showSearchResults = false;
            searchResultsLoaded = false;
            ItemNoSeacrh = string.Empty;
            StateHasChanged();

        }

        private async Task LoadAndDisplayData()
        {
            isLoading = true;
            StateHasChanged(); // Memaksa UI untuk diupdate

            // Membuat objek MasterItem baru dengan data dari input pengguna
            var newItem = new MasterItem
            {
                ItemNo = this.ItemNo,
                ItemName = this.ItemName,
                Barcode = this.Barcode
            };

            // Menambahkan item baru ke dalam list
            loadedData.Add(newItem);

            dataLoaded = true; // Setelah data berhasil dimuat

            isLoading = false;
            StateHasChanged(); // Memaksa UI untuk diupdate lagi setelah data dimuat
        }


        private async Task InsertData()
        {
            isLoading = true;
            if (loadedData == null || !loadedData.Any())
            {
                message = "No data loaded to process.";
                return;
            }

            var firstItem = loadedData.First();


            var filteredData = loadedData.ToList();

            if (!filteredData.Any())
            {
                message = "No data matches the selected site to process.";
                messageClass = "alert alert-warning";
                isLoading = false;
                return;
            }


            var details = filteredData.Select(item => new MasterItem
            {

                ItemNo = item.ItemNo,
                ItemName = item.ItemName,
                Barcode = item.Barcode

               ,
            }).ToList();

            MasterItemModel model = new MasterItemModel
            {

                DataMasterItem = details
            };

            QueryModel<MasterItemModel> acong = new QueryModel<MasterItemModel>();
            acong = new QueryModel<MasterItemModel>();
            acong.Data = new MasterItemModel();
            acong.Data = model;
            acong.userEmail = loginService.activeUser.userName.ToString();


            var result = await PiditiService.InsertMasterItem(token, acong);


            string msg = result.Data.message.ToString();


            if (!result.isSuccess)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);


            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);
                loadedData.Clear();

                ItemNo = string.Empty;
                ItemName = string.Empty;
                Barcode = string.Empty;


            }
            isLoading = false; // Ini dipindahkan ke luar blok if-else untuk menghindari redundansi

        }
        void EnableEdit(string idItem)
        {
            if (EditStatus.ContainsKey(idItem))
            {
                EditStatus[idItem] = true;
            }
            else
            {
                EditStatus.Add(idItem, true);
            }
            StateHasChanged(); // Untuk memicu UI update
        }

        void HandleInputChange(int idItem, string newValue)
        {
            if (ItemEditValues.ContainsKey(idItem))
            {
                ItemEditValues[idItem] = newValue;
            }
            else
            {
                ItemEditValues.Add(idItem, newValue);
            }
        }


        async void SaveEdit(string idItem)
        {


            if (!int.TryParse(idItem, out int itemId))
            {
                // Handle konversi idItem gagal
                return;
            }

            if (!ItemEditValues.TryGetValue(itemId, out var newItemName))
            {
                // Handle tidak ada nilai baru
                return;
            }

            var editItemData = new EditItemName
            {
                IdItem = itemId,
                NewItemName = newItemName,
                AuditUsername = loginService.activeUser.userName.ToString() // Sesuaikan pengambilan auditUsername
            };

            var queryData = new QueryModel<EditItemName>
            {
                Data = editItemData
            };

            // Dapatkan token dari sesi atau storage


            var result = await piditiService.UpdateItemName(token, queryData);

            if (result.isSuccess)
            {
                // Proses berhasil, update UI atau tampilkan pesan sukses
                EditStatus[idItem] = false;
                await SearchData();
            }
            else
            {

            }

            //await OnInitializedAsync();
        }



        void CancelEdit(string idItem)
        {
            if (EditStatus.ContainsKey(idItem))
            {
                EditStatus[idItem] = false;
            }
            StateHasChanged(); // Untuk memicu UI update
        }



    }
}
