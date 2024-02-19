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
        private List<MasterItem> loadedData = new List<MasterItem>(); // Pastikan list ini diinisialisasi
        private bool isLoading = false;

        private string message = "";

        private string errorMessage;
        private string messageClass = "";

        [Inject]
        private IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }


        public string ItemNo
        {
            get => _itemno;
            set => _itemno = value;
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


            }
            isLoading = false; // Ini dipindahkan ke luar blok if-else untuk menghindari redundansi

        }
    }
}
