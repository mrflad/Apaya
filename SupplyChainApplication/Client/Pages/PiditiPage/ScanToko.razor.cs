using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScanToko : ComponentBase
    {
        private string _nokoli;
        private string barcodes;
        private DateTime tanggalPilihan = DateTime.Today;
        List<string> DataItemErr = new List<string>();
        public string token;
        private bool areItemsExpanded = true;




        public string NoKoli
        {
            get => _nokoli;
            set => _nokoli = value;
        }
        public string Barcode
        {
            get => barcodes;
            set => barcodes = value;
        }

        private string errorMessage;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";

        private Dictionary<string, int> itemQty = new Dictionary<string, int>();
        private Dictionary<string, string> itemLottable2 = new Dictionary<string, string>();

        private List<ItemDetailsToko> itemDetails = new List<ItemDetailsToko>();

        private List<NoKoliData> getDataByNoKoli = new List<NoKoliData>();

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
           
        }


        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
        }
        private async Task HandleInputNoKoli(ChangeEventArgs e)
        {
            NoKoli = e.Value.ToString();
            await RefreshNoKoli();
        }

        private void ClearBarcode()
        {
            Barcode = string.Empty;
        }

        private void DeleteItem(ItemDetailsToko item)
        {
            if (item != null)
            {
                itemDetails.Remove(item);
            }
        }

        private async Task RefreshItemDetails()
        {
            if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(NoKoli))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {
                    var result = await PiditiService.GetItemDetailsToko(token, barcodeValue, NoKoli);
                    if (result.isSuccess && result.Data != null)
                    {
                        itemDetails.AddRange(result.Data);
                        Barcode = string.Empty;
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                    }
                }
                else
                {
                    errorMessage = "Barcode tidak valid.";
                }
            }
            else
            {
                errorMessage = "Barcode atau Wave Number tidak valid.";
            }
            StateHasChanged();
        }

        private async Task RefreshNoKoli()
        {
            if (!string.IsNullOrWhiteSpace(NoKoli))
            {
                // Directly use NoKoli since GetDataByNoKoli expects a string
                var result = await PiditiService.GetDataByNoKoli(token, NoKoli);
                if (result.isSuccess && result.Data != null)
                {
                    
                    getDataByNoKoli.AddRange(result.Data); 
                    
                }
                else
                {
                    errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                }
            }
            else
            {
                errorMessage = "Barcode atau Wave Number tidak valid.";
            }
            StateHasChanged();
        }




        private async Task PrepareAndSubmitData()
        {
            var header = new InsertHeaderDataToko
            {
                NoKoli = NoKoli,
                ToSiteId = Convert.ToInt16(loginService.activeUser.location),
                Initial = itemDetails.FirstOrDefault()?.Initial


            };

            //var details = itemDetails.Select(item => new DetailDataDC
            //{
            //    ItemNo = item.ItemNo,
            //    Description = item.ItemName,
            //    //Lottable2 = itemLottable2.ContainsKey(item.ItemNo) ? itemLottable2[item.ItemNo] : string.Empty,
            //    //TotalQty = itemQty.ContainsKey(item.ItemNo) ? decimal.Parse(itemQty[item.ItemNo].ToString()) : 0
            //}).ToList();


            List<InsertDetailDataTokoItem> details = new List<InsertDetailDataTokoItem>();

            foreach (var dataval in itemDetails)
            {
                InsertDetailDataTokoItem valitem = new InsertDetailDataTokoItem();

                valitem.ItemNo = dataval.ItemNo;
                valitem.Description = dataval.Description;
                valitem.Lottable2 = dataval.Lottable2;
                valitem.TotalQty = Convert.ToDecimal(dataval.Qty);
                details.Add(valitem);
            }


            var data = new HeaderDetailDataTokoModelInsert
            {
                HeaderToko = header,
                DetailDataToko = details
            };

            await SubmitData(data);
        }

        private async Task SubmitData(HeaderDetailDataTokoModelInsert data)
        {
            // Mengirim data
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataTokoModelInsert> acong = new QueryModel<HeaderDetailDataTokoModelInsert>();
            acong = new QueryModel<HeaderDetailDataTokoModelInsert>();
            acong.Data = new HeaderDetailDataTokoModelInsert();
            acong.Data = data;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt16(loginService.activeUser.location);


            var queryModel = acong;
            var result = await PiditiService.InsertHeaderAndDetailDataToko(token, queryModel);
            string msg = result.Data.message.ToString();


            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetails.Where(data => data.ItemNo == itemNo).Any() == true)
                    {
                        if (DataItemErr.Where(val => val == itemNo).Any() == false)
                        {
                            DataItemErr.Add(itemNo);
                        }

                    }

                }
            }

            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Behasil Coy Muanteb");
                itemDetails.Clear();
                getDataByNoKoli.Clear();
                itemQty.Clear();
                itemLottable2.Clear();
                NoKoli = string.Empty;
                Barcode = string.Empty;
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg + " Melebihi QTY Atau Lottable Tidak Sesuai ");
            }





            // Menampilkan pesan
            //await JSRuntime.InvokeVoidAsync("alert", msg);

            //if (msg.Contains("BERHASIL"))
            //{
            //    // Jika sukses, bersihkan data dan reset variabel
            //    itemDetails.Clear();
            //    itemQty.Clear();
            //    itemLottable2.Clear();
            //    Initial = string.Empty;
            //    Barcode = string.Empty;
            //}


            StateHasChanged();
        }
        private void ToggleAllItems()
        {
            areItemsExpanded = !areItemsExpanded;
            StateHasChanged();
        }



    }
}
