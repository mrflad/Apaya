using System.Linq;
using Blazored.SessionStorage;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
    public partial class DetailTrackingMobilDC : ComponentBase
    {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        [Parameter]
        public string PlatNomor { get; set; }
        [Parameter]
        public string DepartureSite { get; set; }

        public string token;
        public string? alertMessage = "";
        private bool isLoading = true;

        private List<DetailTrackingMobil> getLocationData = new List<DetailTrackingMobil>();
        private List<IGrouping<(string Initial, string Nomor_LD, string ToSideId), DetailTrackingMobil>> getLocationDataGrouped = new List<IGrouping<(string Initial, string Nomor_LD, string ToSideId), DetailTrackingMobil>>();

        // IdStatus order
        private readonly List<int> statusOrder = new List<int> { 1, 11, 2, 3, 4, 5, 6, 7 };

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            GetDataDO(Base64Decode(DepartureSite));
            GetDataDO(Base64Decode(PlatNomor));
            await LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                var CekNopol = new DetailTrackingMobilModel
                {
                    IdHeaderLPDC = PlatNomor
                };

                QueryModel<DetailTrackingMobilModel> acongceknopol = new QueryModel<DetailTrackingMobilModel>
                {
                    Data = CekNopol,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var resultceknopol = await TransportTrackingService.GetDetailTrackingMobilDC(acongceknopol, token);
                if (resultceknopol.isSuccess)
                {
                    isLoading = false;
                    var groupedData = resultceknopol.Data
                        .Where(g => int.TryParse(g.IdStatus, out int parsedId) && statusOrder.Contains(parsedId))
                        .Select(g => new DetailTrackingMobil
                        {
                            TransporterName = g.TransporterName,
                            Plat_Nomor = g.Plat_Nomor,
                            Type = g.Type,
                            Initial = g.Initial,
                            Nama_Status = g.Nama_Status,
                            ToSideId = g.ToSideId,
                            Nomor_LD = g.Nomor_LD,
                            AuditDateTime = g.AuditDateTime,
                            IdStatus = g.IdStatus
                        }).ToList();

                    if (groupedData != null)
                    {

                        isLoading = false;
                        getLocationData = groupedData;
                        getLocationDataGrouped = getLocationData
                            .GroupBy(x => (x.Initial, x.Nomor_LD, x.ToSideId))
                            .ToList();

                    }
                    else
                    {
                        alertMessage = "Data tidak ditemukan.";

                        isLoading = false;
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
                isLoading = false;
            }
        }

        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                DepartureSite = tmpVal[0].ToString();
                PlatNomor = tmpVal[1].ToString();
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData))
            {
                Console.WriteLine("Base64 string is null or empty.");
                return string.Empty;
            }

            string cleanBase64String = base64EncodedData.Trim()
                                             .Replace(" ", "+");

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
    }
}
