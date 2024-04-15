using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Piditi;


namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScaleDCDetail : ComponentBase
    {
        [Parameter]
        public string IdHeaderPicklist { get; set; }


        public List<DataScale> FileResult = new List<DataScale>();


        public string? alertMessage;
        public bool showModal = false;

        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isLoading = false;


        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        IJSObjectReference _jsModule;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        string NoKoliEdit = string.Empty;
        int LineNumberEdit = 0;
        int InternalShipmentLineNumberEdit = 0;
        int IdStatusEdit = 0;
        string RemarkEdit = string.Empty;
        int idDetailPicklistEdit = 0;
        string idItemEdit = string.Empty;
        string ItemNameEdit = string.Empty;
        int TypeData = 0;
        string token = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            //await GetPriv();
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/InventoryControl/OTSTask.razor.js");
            //fuelStockPageActive = 1;
            //var restRow = await PurchaseImportServices.GetImportTotalRow("1,6", loginService.activeUser.token, "|*|");
            //fuelStockNumberofPages = restRow.Data;
            token = sessionStorage.GetItem<string>("token");
            await LoadData();
            isLoading = false;
        }

        private async Task LoadData()
        {
            FileResult.Clear();

            QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
            scaleDC.Data = new DataScale();
            scaleDC.Data.IdHeaderPiclist = Convert.ToInt32(IdHeaderPicklist);
            scaleDC.Data.DepartureSite = Convert.ToInt32(loginService.activeUser.location);

            var data = await PiditiServices.GetDetailDataDCScale(scaleDC, token);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
            StateHasChanged();
        }

        private void ApproveHeaderAsync(int Type)
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            TypeData = Type;

            StateHasChanged();
        }


        private async Task HandleUserChoiceAsync(bool choice)
        {
            isLoading = true;
            alertMessage = null;

            if (choice == true && isConfirmButtonClicked == true)
            {

                if (TypeData == 1)
                {
                    isModalVisible = false;

                    QueryModel<List<DataScale>> scaleDC = new QueryModel<List<DataScale>>();
                    scaleDC.Data = new List<DataScale>();
                    scaleDC.Data = FileResult;
                    scaleDC.Data.ForEach(scale => scale.Remark = "");
                    foreach (DataScale valdata in scaleDC.Data)
                    {
                        valdata.DepartureSite = Convert.ToInt32(loginService.activeUser.location);
                    }

                    await PiditiServices.SentDataScale(scaleDC, token);
                    await LoadData();
                }

                if (TypeData == 2)
                {
                    isModalVisible = false;

                    QueryModel<List<DataScale>> scaleDC = new QueryModel<List<DataScale>>();
                    scaleDC.Data = new List<DataScale>();
                    scaleDC.userEmail = loginService.activeUser.userName;

                    DataScale dataTmp = new DataScale();             
                    dataTmp.IdDetailPicklist = idDetailPicklistEdit;
                    dataTmp.IdStatus = IdStatusEdit;
                    dataTmp.DepartureSite = Convert.ToInt32(loginService.activeUser.location);
                    scaleDC.Data.Add(dataTmp);


                    await PiditiServices.UpdateDetailDataDCScale(scaleDC, token);
                    await LoadData();
                }
            }

            if (choice == false)
            {
                isModalVisible = false;
                await LoadData();
            }

            isLoading = false;
            StateHasChanged();

        }


        private void EditStatus(int Id, string NoKoli, int lineNumber, int internalshipmentLine, int idStatus, string remark, string iditem, string itemname)
        {
            idDetailPicklistEdit = Id;
            InternalShipmentLineNumberEdit = internalshipmentLine;
            LineNumberEdit = lineNumber;
            NoKoliEdit = NoKoli;
            IdStatusEdit = idStatus;
            RemarkEdit = remark;
            idItemEdit = iditem;
            ItemNameEdit = itemname;

            StateHasChanged();
        }



    }
}
