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

        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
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
                    var result = await PiditiService.GetItemDetailsToko(barcodeValue, NoKoli);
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



        private async Task PrepareAndSubmitData()
        {
            var header = new InsertHeaderDataToko
            {
                NoKoli = NoKoli,
                ToSiteId = 10007,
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
            var queryModel = new QueryModel<HeaderDetailDataTokoModelInsert> { Data = data };
            var result = await PiditiService.InsertHeaderAndDetailDataToko(queryModel);

            if (result.isSuccess)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data successfully inserted.");
                itemDetails.Clear();
                itemQty.Clear();
                itemLottable2.Clear();
                NoKoli = string.Empty;
                Barcode = string.Empty;
                errorMessage = ""; // Clear any existing error message
            }
            else
            {
                if (result.ErrorMessage.Contains("QTY Tidak boleh lebih besar dari yang ada di DetailPicklist"))
                {
                    errorMessage = "Error validasi TotalQty: " + result.ErrorMessage;
                }
                else
                {
                    errorMessage = "Error occurred: Qty Tidak Valid";
                    errorMessage = "";
                }
            }

            StateHasChanged();
        }
    }
}
