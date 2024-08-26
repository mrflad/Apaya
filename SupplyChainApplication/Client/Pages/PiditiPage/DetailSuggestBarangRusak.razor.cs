using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class DetailSuggestBarangRusak : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string Initial { get; set; }
        [Parameter]
        public string DepartureSite { get; set; }

        [Parameter]
        public string NomorBANYA { get; set; }


        private bool isLoading = true;

        public List<ADetailSuggestBarangRusak> BarangRusak { get; set; }
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        public string token;

        public List<SuggestResult> TempData { get; set; }  // Perubahan dari List<dynamic>
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();

        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        private bool SentTR = false;


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            try
            {
                token = sessionStorage.GetItem<string>("token");

                GetDataDO(Base64Decode(DepartureSite));
                GetDataDO(Base64Decode(NomorBANYA));



                var suggestDetailmodel = new DataSuggestBA
                {

                    NomorBA = NomorBANYA
                };


                QueryModel<DataSuggestBA> acong = new QueryModel<DataSuggestBA>();
                acong = new QueryModel<DataSuggestBA>();
                acong.Data = new DataSuggestBA();
                acong.Data = suggestDetailmodel;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                isLoading = true;
                var result = await PiditiService.GetDetailSuggestBarangRusak(acong, token); ;

               
                if (result.isSuccess)
                {
                    BarangRusak = result.Data.Select(x => new ADetailSuggestBarangRusak()
                    {
                        IdHeaderSuggestBarangRusak = x.IdHeaderSuggestBarangRusak,
                        IdDetailSuggestBarangRusak = x.IdDetailSuggestBarangRusak,
                        Initial = x.Initial,
                        WaveNumber = x.WaveNumber,
                        ShipmentId = x.ShipmentId,
                        NomorBA = x.NomorBA,
                        ItemNo = x.ItemNo,
                        Description = x.Description,
                        Lottable2 = x.Lottable2,
                        TotalQty = x.TotalQty,
                        UOM = x.UOM,
                        KeteranganBarang = x.KeteranganBarang,
                        Decision = x.Decision
                    }).ToList();
                    if (BarangRusak.Any())
                    {
                        NomorBANYA = BarangRusak.First().NomorBA;

                    }
                }

            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            isLoading = false;
        }

        private string GetRowStyle(ADetailSuggestBarangRusak item)
        {
            if (item.WaveNumber == 0)
            {
                return "background-color: #3DDAD7;";
            }

            return "background-color: transparent;";
        }
        private async Task GetDetailSuggestBarangRusakDownload()
        {


            var downloadBarsakHistory = new DataSuggestBADownload
            {


                NomorBA = NomorBANYA

            };


            QueryModel<DataSuggestBADownload> printSuggestBarsak = new QueryModel<DataSuggestBADownload>();
            printSuggestBarsak = new QueryModel<DataSuggestBADownload>();
            printSuggestBarsak.Data = new DataSuggestBADownload();
            printSuggestBarsak.Data = downloadBarsakHistory;
            printSuggestBarsak.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDetailSuggestBarangRusakDownload(printSuggestBarsak, token);

      
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "BeritaAcara" + Initial + ".pdf", "application/pdf", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData))
            {
                Console.WriteLine("Base64 string is null or empty.");
                return string.Empty; // atau handle sesuai kebutuhan
            }


            string cleanBase64String = base64EncodedData.Trim()
                                             .Replace(" ", "+");

            // Coba dekode, dan tangani kesalahan yang mungkin terjadi
            try
            {
                var base64EncodedBytes = Convert.FromBase64String(cleanBase64String);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error decoding Base64 string: {ex.Message}");
                return null;
            }
        }
        private Dictionary<string, object> GetAttributes(ADetailSuggestBarangRusak item)
        {
            var attributes = new Dictionary<string, object>();
            if (item.KeteranganBarang == "BARANG NORMAL" && item.TotalQty < 0)
            {
                attributes.Add("disabled", "disabled");

            }
            return attributes;
        }
        //private async Task ConfirmSuggest()
        //{
        //    var results = new List<SuggestResult>();

        //    var groupedData = PagedFilteredData
        //        .GroupBy(item => new { item.ShipmentId, item.ItemNo, item.WaveNumber, item.Description })
        //        .ToList();

        //    foreach (var group in groupedData)
        //    {
        //        var suggestResult = new SuggestResult
        //        {
        //            WaveNumber = group.Key.WaveNumber,
        //            ItemNo = group.Key.ItemNo,
        //            Description = group.Key.Description,
        //            ShipmentId = group.Key.ShipmentId,

        //            TotalQty = 0 
        //        };

        //        foreach (var item in group)
        //        {
        //            var decision = item.Decision;  // Menggunakan nilai aktual dari input pengguna
        //            var qty = item.TotalQty;

        //            var description = item.KeteranganBarang;

        //            switch (description)
        //            {
        //                case "BARANG CACAT":
        //                    if (decision == "Terima")

        //                        suggestResult.TotalQty += qty;

        //                    break;

        //                case "BARANG RUSAK":
        //                    if (decision == "Terima")

        //                        suggestResult.TotalQty += qty;

        //                        //}else if (decision == "Tolak")
        //                        //{
        //                        //    suggestResult.TotalQty -= qty;
        //                        //}


        //                    break;

        //                case "BARANG NORMAL":
        //                    if (decision == "Terima")  // Memproses hanya jika keputusan adalah "Terima"

        //                        if (qty < 0)
        //                            suggestResult.TotalQty += qty;  // Mengurangi jumlah karena qty negatif
        //                        else if (qty > 0)
        //                            suggestResult.TotalQty += qty;  // Menambah jumlah jika qty positif

        //                    //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
        //                    //    suggestResult.TotalQty -= qty;
        //                    break;

        //                case "TIDAK ADA":
        //                    if (decision == "Terima")  // Memproses hanya jika keputusan adalah "Terima"

        //                        if (qty < 0)
        //                            suggestResult.TotalQty += qty;  // Mengurangi jumlah karena qty negatif
        //                        else if (qty > 0)
        //                            suggestResult.TotalQty += qty;  // Menambah jumlah jika qty positif


        //                    break;

        //                default:
        //                    break;
        //            }
        //        }

        //        results.Add(suggestResult);
        //    }

        //    TempData = results; // Simpan hasilnya untuk ditampilkan
        //    ShowPopup = true; // Atur untuk menampilkan popup
        //    StateHasChanged(); // Pemicu pembaruan UI
        //}





        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                DepartureSite = tmpVal[0].ToString();
                Initial = tmpVal[1].ToString();
                NomorBANYA = tmpVal[2].ToString();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }



        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private IEnumerable<ADetailSuggestBarangRusak> FilteredData => BarangRusak?
   .Where(item =>
       item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.ItemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
       || item.Description?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ADetailSuggestBarangRusak> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);



        private async Task SubmitData(HeaderDetailBarangRusakTokoInsert data)
        {
            // Mengirim data


            QueryModel<HeaderDetailBarangRusakTokoInsert> acong = new QueryModel<HeaderDetailBarangRusakTokoInsert>();
            acong = new QueryModel<HeaderDetailBarangRusakTokoInsert>();
            acong.Data = new HeaderDetailBarangRusakTokoInsert();
            acong.Data = data;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt16(loginService.activeUser.location);


            var queryModel = acong;
            var result = await PiditiService.InsertBarangRusakToko(token, queryModel);
            string msg = result.Data.message.ToString();




            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Behasil");

                //itemLottable2.Clear();


            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg + " Melebihi QTY Atau Lottable Tidak Sesuai ");
            }

            StateHasChanged();
        }

        public async Task ResultSentTR()
        {
            isLoading = true;

            try
            {
                token = sessionStorage.GetItem<string>("token");

                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {
                    NoBA = NomorBANYA,
                    IdDetailTrackingUsers = ""
                };

                var acong = new QueryModel<GetDetailTRDC>
                {
                    Data = updateModelGetHeaderPicklistToko,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.GetDetailTrackingUser(acong, token);
                if (result.isSuccess)
                {
                    TrackingUser = result.Data ?? new List<GetDetailTrackingUserModel>();
                    SentTR = true;
                    StateHasChanged(); // Pastikan UI terupdate
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}
