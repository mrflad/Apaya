using Blazored.SessionStorage;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{

        public partial class ApprovedMod : ComponentBase
        {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IJSRuntime JSRuntime { get; set; }
        [Inject] public ISyncSessionStorageService SessionStorage { get; set; }
        [Inject] public ILoginServices loginService { get; set; }
        public List<IsiDataMOD> FileResult { get; set; } = new List<IsiDataMOD>();
        public List<IsiDetailDataMOD> FileResultDetailData { get; set; } = new List<IsiDetailDataMOD>();
        private bool HideActionButtons { get; set; } = false;
        IJSObjectReference _jsModule;
        public string token;

        private bool isLoading = true;
        public string? alertMessage = "";
        private bool showDetailModal = false;
        private string message = "";
        private bool showMessageModal = false;
        private IsiDataMOD? SelectedHeader { get; set; }
        private bool CanApprove => SelectedHeader is not null;
        protected override async Task OnInitializedAsync()
        {
            token = SessionStorage.GetItem<string>("token");
            await LoadData();
            isLoading = false;
        }


        private async Task LoadData()
        {
            var getDataMod = new GetDataMODParam
            {
                OutbondId = ""
            };

            var reqGetDataMod = new QueryModel<GetDataMODParam>
            {
                Data = getDataMod,
                userEmail = loginService?.activeUser?.userName?.ToString(),
                locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
            };

            var resultGetDataMod = await TransportTrackingV2.GetDataModApproved(reqGetDataMod, token);
            if (resultGetDataMod?.Data is not null)
            {
                FileResult = resultGetDataMod.Data;
            }
            StateHasChanged();
        }

        private async Task OpenDetail(IsiDataMOD row)
        {
            SelectedHeader = row; // simpan pilihan dari tabel
            HideActionButtons = false;
            await DetailDataApprovedMOD(row.OutbondId);
            
            showDetailModal = true;
            StateHasChanged();
        }

        private async Task DetailDataApprovedMOD(string outboundID)
        {
            var getDetailDataMod = new GetDataMODParam
            {
                OutbondId = outboundID
            };

            var reqGetDetailDataMod = new QueryModel<GetDataMODParam>
            {
                Data = getDetailDataMod,
                userEmail = loginService?.activeUser?.userName?.ToString(),
                locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
            };

            var resultGetDetailDataMod = await TransportTrackingV2.GetDetailDataModApproved(reqGetDetailDataMod, token);
            FileResultDetailData = resultGetDetailDataMod?.Data ?? new List<IsiDetailDataMOD>();
            HideActionButtons = FileResultDetailData?.Any(x => (x?.IdStatus ?? 0) == 1) == true;

            StateHasChanged();
        }


        private async Task UpdateApprovedMOD(string outboundID)
        {
            var getDetailDataMod = new GetDataMODParam { OutbondId = outboundID };
            var reqGetDetailDataMod = new QueryModel<GetDataMODParam>
            {
                Data = getDetailDataMod,
                userEmail = loginService?.activeUser?.userName?.ToString(),
                locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
            };

            var resultGetDetailDataMod = await TransportTrackingV2.GetDetailDataModApproved(reqGetDetailDataMod, token);
            FileResultDetailData = resultGetDetailDataMod?.Data ?? new List<IsiDetailDataMOD>();

            // Terapkan juga di jalur ini
            HideActionButtons = FileResultDetailData?.Any(x => (x?.IdStatus ?? 0) == 1) == true;

            showDetailModal = true;
            StateHasChanged();
        }





        private void CloseDetailModal()
        {
            showDetailModal = false;
            HideActionButtons = false; // reset saat modal ditutup
            SelectedHeader = null;
        }
        private async Task RejectSelected()
        {
            if (SelectedHeader is null) return;

            // TODO: panggil endpoint reject jika ada
            showDetailModal = false;
            alertMessage = "Ditolak.";
            StateHasChanged();
        }

        private async Task ApproveSelected()
        {
            if (SelectedHeader is null) return;

            var typeFromDetail = FileResultDetailData?.FirstOrDefault()?.Type ?? string.Empty;

            var param = new UpdateApprovedMODParam
            {
                OutbondId = SelectedHeader.OutbondId,
                FromSiteId = (loginService?.activeUser?.location ?? "0"),
                Type = typeFromDetail,
                nourut = FileResultDetailData.FirstOrDefault().NoAntrian
            };

            var req = new QueryModel<UpdateApprovedMODParam>
            {
                Data = param,
                userEmail = loginService?.activeUser?.userName?.ToString(),
                locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
            };

            var result = await TransportTrackingV2.UpdateApprovedMOD(token, req);
            var msg = result?.Data?.message?.ToString() ?? string.Empty;

            // PERBAIKAN: Gunakan Contains atau StartsWith, bukan Equals
            if (msg.Contains("BERHASIL", StringComparison.OrdinalIgnoreCase))
            {
                message = "Selamat, data berhasil disimpan. Selamat ya 🥳";
                showMessageModal = true;
                showDetailModal = false; // Tutup modal detail

                await LoadData(); // Refresh data
                StateHasChanged();
            }
            else
            {
                // Tampilkan pesan error jika ada
                message = string.IsNullOrEmpty(msg) ? "Terjadi kesalahan saat menyimpan data" : msg;
                showMessageModal = true;
                StateHasChanged();
            }
        }

    }
}
