using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Client.Services.PiditiServices;
// Add the necessary using directive for QueryModel<>
using SupplyChainApplication.Shared.DbModel; // Adjust this if the namespace is different
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class UploadPicklist : ComponentBase
    {
        private decimal waveNumber;
        private List<LoadData> loadedData;
        private string message = "";
        private string messageClass = "";
        private bool isLoading = false;
        private string initialDataText;

        [Inject]
        private IPiditiService PiditiService { get; set; }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            var initialResult = await PiditiService.GenerateInitial();
            if (initialResult.isSuccess && initialResult.Data != null)
            {
                // Konversi initialResult.Data ke string
                initialDataText = initialResult.Data.NewInitial;
            }
            else
            {
                initialDataText = "Failed to load initial data";
            }
            isLoading = false;
        }


        private async Task LoadAndDisplayData()
        {
            isLoading = true;
            var result = await PiditiService.LoadData(waveNumber.ToString());

            // Cek apakah loadedData sudah diinisialisasi
            if (loadedData == null)
            {
                loadedData = new List<LoadData>();
            }

            // Tambahkan hasil baru ke daftar yang ada
            loadedData.AddRange(result);

            isLoading = false;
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
            var header = new GetNewHeaderPicklist
            {
              
                Initial = "" // Menambahkan nilai initialDataText ke header
            };

            var details = loadedData.Select(item => new DetailPicklist
            {
                InternalShipmentLineNumber = Convert.ToInt32(item.InternalShipmentLineNumber),
                InternalShipmentNumber = Convert.ToInt32(item.InternalShipmentNumber),
                ShipmentId = item.ShipmentId,
                TypeTr = item.TypeTr,
                WaveNumber = Convert.ToInt32(item.WaveNumber),
                ToSiteId = Convert.ToInt32(item.ToSiteId),
                ToSiteName = item.ToSiteName,
                ItemNo = item.Item,
                Description = item.Description.Replace("\"", ""),
                TotalQty = Convert.ToDecimal(item.TotalQty),
                Lottable2 = item.Lottable2,
                UOM = item.Uom,
                Weight = Convert.ToDecimal(item.Weight),
                Comment =item.Comment
            }).ToList();

            HeaderDetailPicklistModel model = new HeaderDetailPicklistModel
            {
                Header = header,
                Details = details
            };

            var result = await PiditiService.InsertHeaderAndDetailPicklist(new QueryModel<HeaderDetailPicklistModel> { Data = model });

            if (result.isSuccess)
            {
                message = "Data successfully inserted.";
                isLoading = false;
            }
            else
            {
                message = "Error occurred: " + result.ErrorMessage;
                isLoading = false;
            }
        }
    }
}
