using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
// Add the necessary using directive for QueryModel<>
using SupplyChainApplication.Shared.DbModel; // Adjust this if the namespace is different
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class UploadPicklistTambahan : ComponentBase
    {
        private decimal waveNumber;
        private List<LoadData> loadedData = new List<LoadData>();
        private string message = "";

        private string errorMessage;
        private string messageClass = "";
        private bool isLoading = false;
        private string initialDataText;
        private string token;
        private string selectedToSiteId;
        [Inject]
        private IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string Initial { get; set; }
        public int ToSideId { get; set; }
        public string ToSiteName { get; set; }


        protected override async Task OnInitializedAsync()
        {


            token = sessionStorage.GetItem<string>("token");
            GetDataDO(Base64Decode(Initial));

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
        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(';');
                if (tmpVal.Length >= 3) // Memastikan ada cukup bagian dalam data yang didekode
                {
                    // Asumsikan urutannya adalah location;initial;toSiteName
                    Initial = tmpVal[1];
                    ToSiteName = tmpVal[2]; // Menyimpan nama situs ke property
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error parsing data: {ex.Message}";
            }
        }


        private async Task LoadAndDisplayData()
        {
            isLoading = true;
            loadedData.Clear();
            try
            {

                var result = await PiditiService.LoadData(token, waveNumber.ToString(), Convert.ToInt32(loginService.activeUser.location));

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


        private async Task ClearData()
        {
            loadedData.Clear();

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

                Initial = Initial, // Menambahkan nilai initialDataText ke header
                ToSiteId = Convert.ToInt32(firstItem.ToSiteId)
            };

            var filteredData = loadedData.Where(x => x.ToSiteId == selectedToSiteId).ToList();

            if (!filteredData.Any())
            {
                message = "No data matches the selected site to process.";
                messageClass = "alert alert-warning";
                isLoading = false;
                return;
            }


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
                LineNumber = Convert.ToInt64(item.LineNumber.Replace(".00000", "")),
            }).ToList();

            HeaderDetailPicklistModel model = new HeaderDetailPicklistModel
            {
                Header = header,
                Details = details
            };

            QueryModel<HeaderDetailPicklistModel> acong = new QueryModel<HeaderDetailPicklistModel>();
            acong = new QueryModel<HeaderDetailPicklistModel>();
            acong.Data = new HeaderDetailPicklistModel();
            acong.Data = model;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await PiditiService.InsertHeaderAndDetailPicklistTambahan(token, acong);
            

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
