using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScanDC : ComponentBase
    {
        private string barcodes;
        private string _initial;
        private List<ItemDetails> itemDetails = new List<ItemDetails>();
        private string errorMessage;
        private Dictionary<string, int> itemQty = new Dictionary<string, int>();
        private Dictionary<string, string> itemLottable2 = new Dictionary<string, string>();
        List<string> DataItemErr = new List<string>();
        private string noKolis;


        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";
        public string token;


        public string Barcode
        {
            get => barcodes;
            set => barcodes = value;
        }

        public string Initial
        {
            get => _initial;
            set => _initial = value;
        }

        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
        }

        private void ClearBarcode()
        {
            Barcode = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
			var noKoliss = await PiditiService.GetItemDetailsByBarcodess(token, Convert.ToInt16(loginService.activeUser.location));
            foreach (var item in noKoliss.Data)
            {
                noKolis = item.NoKoli.ToString();
            }
        }

            private async Task RefreshItemDetails()
        {
            if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(Initial))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {
                    var result = await PiditiService.GetItemDetailsByBarcode(token, barcodeValue, Initial, Convert.ToInt16(loginService.activeUser.location));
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


        private void DeleteItem(ItemDetails item)
        {
            if (item != null)
            {
                itemDetails.Remove(item);
            }
        }

        private async Task PrepareAndSubmitData()
        {
            var header = new HeaderDataDC
            {
                Initial = Initial,
                NoKoli = noKolis,
                

            };

            //var details = itemDetails.Select(item => new DetailDataDC
            //{
            //    ItemNo = item.ItemNo,
            //    Description = item.ItemName,
            //    //Lottable2 = itemLottable2.ContainsKey(item.ItemNo) ? itemLottable2[item.ItemNo] : string.Empty,
            //    //TotalQty = itemQty.ContainsKey(item.ItemNo) ? decimal.Parse(itemQty[item.ItemNo].ToString()) : 0
            //}).ToList();


            List<DetailDataDC> details = new List<DetailDataDC>();

            foreach (var dataval in itemDetails)
            {
                DetailDataDC valitem = new DetailDataDC();

                valitem.ItemNo = dataval.ItemNo;
                valitem.Description = dataval.ItemName;
                valitem.Lottable2 = dataval.Lottable2;
                valitem.TotalQty = Convert.ToDecimal(dataval.Qty);
                details.Add(valitem);
            }


            var data = new HeaderDetailDataDCModel
            {
                Header = header,
                Details = details
            };

            await SubmitData(data);
        }
        private async Task SubmitData(HeaderDetailDataDCModel data)
        {
            // Mengirim data
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataDCModel> acong = new QueryModel<HeaderDetailDataDCModel>();
            acong = new QueryModel<HeaderDetailDataDCModel>();
            acong.Data = new HeaderDetailDataDCModel();
            acong.Data = data;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt16(loginService.activeUser.location);




            var queryModel = acong;
            var result = await PiditiService.InsertHeaderAndDetailDataDC(token, queryModel);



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
                itemQty.Clear();
                itemLottable2.Clear();
                Initial = string.Empty;
                Barcode = string.Empty;


                var noKoliss = await PiditiService.GetItemDetailsByBarcodess(token, Convert.ToInt16(loginService.activeUser.location));
                foreach (var item in noKoliss.Data)
                {
                    noKolis = item.NoKoli.ToString();
                }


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



    }
}
