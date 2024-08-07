using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class GetDetailTrackingUser : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }
        [Parameter]
        public string NoBA { get; set; }

        [Parameter]
        public string toSideId { get; set; }

        private bool isLoading = true;

        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        public string token;

        public List<GetDetailTrackingUserModel> TempData { get; set; }  // Perubahan dari List<dynamic>
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            try
            {
                token = sessionStorage.GetItem<string>("token");
                GetDataDO(Base64Decode(toSideId));

                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {
                    NoBA = NoBA,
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
                 
                    StateHasChanged(); // Pastikan UI terupdate
                }

            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            isLoading = false;
        }

        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                toSideId = tmpVal[0].ToString();
                NoBA = tmpVal[1].ToString();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private string GetRowStyle(ADetailSuggestBarangRusak item)
        {
            if (item.WaveNumber == 0)
            {
                return "background-color: #3DDAD7;";
            }

            return "background-color: transparent;";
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
       




      



        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private IEnumerable<GetDetailTrackingUserModel> FilteredData => TrackingUser?
        .Where(item =>
       item.itemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<GetDetailTrackingUserModel> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);



       


    }
}
