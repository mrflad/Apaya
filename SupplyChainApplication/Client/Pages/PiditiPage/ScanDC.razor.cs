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

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";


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

        private async Task RefreshItemDetails()
        {
            if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(Initial))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {
                    var result = await PiditiService.GetItemDetailsByBarcode(barcodeValue, Initial);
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
                Initial = Initial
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
            var queryModel = new QueryModel<HeaderDetailDataDCModel> { Data = data };
            var result = await PiditiService.InsertHeaderAndDetailDataDC(queryModel);

            if (result.isSuccess)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data successfully inserted.");
                itemDetails.Clear();
                itemQty.Clear();
                itemLottable2.Clear();
                Initial = string.Empty;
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
                    errorMessage = "Error occurred: Qty Tidak Valid" ;
                    
                }
            }

            StateHasChanged();
        }


    }
}
