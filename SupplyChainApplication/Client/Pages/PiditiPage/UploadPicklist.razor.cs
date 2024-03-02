using AntDesign;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
// Add the necessary using directive for QueryModel<>
using SupplyChainApplication.Shared.DbModel; // Adjust this if the namespace is different
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{

    public partial class UploadPicklist : ComponentBase
    {
        private decimal waveNumber;
        private List<LoadData> loadedData = new List<LoadData>();
        private string message = "";
        private string messageClass = "";
        private bool isLoading = false;
        private string initialDataText;
       private string selectedToSiteId;




        [Inject]
        private IPiditiService PiditiService { get; set; }
        public string token;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }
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
            loadedData.Clear();
            try
            {

                var result = await PiditiService.LoadData(token, waveNumber.ToString(), Convert.ToInt16(loginService.activeUser.location));

                if (result.Count != 0)
                {
                    foreach (var valuedata in result)
                    {
                        if (valuedata.WaveNumber == waveNumber.ToString())
                        {
                            loadedData.Add(valuedata);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;

        }

        private async Task InsertData()
        {
            isLoading = true;
            message = "";
            messageClass = "alert alert-info";

            if (loadedData == null || !loadedData.Any())
            {
                message = "No data loaded to process.";
                messageClass = "alert alert-danger";
                isLoading = false;
                return;
            }

            // Filter data berdasarkan selectedToSiteId sebelum proses insert
            var filteredData = loadedData.Where(x => x.ToSiteId == selectedToSiteId).ToList();

            if (!filteredData.Any())
            {
                message = "No data matches the selected site to process.";
                messageClass = "alert alert-warning";
                isLoading = false;
                return;
            }

            // Menggunakan data yang telah difilter untuk proses insert
            var firstItem = filteredData.First();
            var header = new GetNewHeaderPicklist
            {
                Initial = "",
                ToSiteId = Convert.ToInt32(firstItem.ToSiteId)
            };

            var details = filteredData.Select(item => new DetailPicklist
            {
                InternalShipmentLineNumber = Convert.ToInt32(item.InternalShipmentLineNumber),
                InternalShipmentNumber = Convert.ToInt32(item.InternalShipmentNumber),
                ShipmentId = item.ShipmentId,
                TypeTr = item.TypeTr,
                WaveNumber = Convert.ToInt32(item.WaveNumber),
                ToSiteName = item.ToSiteName,
                ItemNo = item.Item,
                Description = item.Description.Replace("\"", ""),
                TotalQty = Convert.ToDecimal(item.TotalQty),
                Lottable2 = item.Lottable2,
                UOM = item.Uom,
                Weight = Convert.ToDecimal(item.Weight),
                Comment = item.Comment,
                LineNumber = Convert.ToInt64(item.LineNumber.Replace(".00000", ""))
            }).ToList();

            HeaderDetailPicklistModel model = new HeaderDetailPicklistModel
            {
                Header = header,
                Details = details
            };

            QueryModel<HeaderDetailPicklistModel> acong = new QueryModel<HeaderDetailPicklistModel>
            {
                Data = model,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt16(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertHeaderAndDetailPicklist(token, acong);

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
            isLoading = false;
        }

    }
}
