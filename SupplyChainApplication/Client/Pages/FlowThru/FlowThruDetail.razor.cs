using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.FlowThru;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Client.Services.FlowThru;
using SupplyChainApplication.Client.Services.ImportTrackingV2;

namespace SupplyChainApplication.Client.Pages.FlowThru
{
    public partial class FlowThruDetail : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        IJSObjectReference _jsModule;

        ModelFlowThruDataPO FileResult = new ModelFlowThruDataPO();
        private bool isLoading = false;
        private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private ImportRequestVendorResultV2 ImportRequestVendorResult = new ImportRequestVendorResultV2();
        private List<ModelFlowThruDataStore> FlowThruDataStore = new List<ModelFlowThruDataStore>();
        private List<ModelFlowThruDataDC> FlowThruDataDC = new List<ModelFlowThruDataDC>();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailOutbond.razor.js");
            await LoadData();

            isLoading = false;
            StateHasChanged();
        }

        private HashSet<ModelFlowThruDataStore> expandedRows = new HashSet<ModelFlowThruDataStore>();

        private HashSet<ModelFlowThruStoreHeaderTR> expandedRowsTR = new HashSet<ModelFlowThruStoreHeaderTR>();

        private HashSet<ModelFlowThruDataDC> expandedRowsDC = new HashSet<ModelFlowThruDataDC>();

        private HashSet<ModelFlowThruDCHeaderTR> expandedRowsTRDC = new HashSet<ModelFlowThruDCHeaderTR>();

        private void ToggleRow(ModelFlowThruDataStore data)
        {
            if (expandedRows.Contains(data))
            {
                expandedRows.Remove(data);
            }
            else
            {
                expandedRows.Add(data);
            }
        }

        private void ToggleRowTR(ModelFlowThruStoreHeaderTR data)
        {
            if (expandedRowsTR.Contains(data))
            {
                expandedRowsTR.Remove(data);
            }
            else
            {
                expandedRowsTR.Add(data);
            }
        }

        private void ToggleRowDC(ModelFlowThruDataDC data)
        {
            if (expandedRowsDC.Contains(data))
            {
                expandedRowsDC.Remove(data);
            }
            else
            {
                expandedRowsDC.Add(data);
            }
        }

        private void ToggleRowTRDC(ModelFlowThruDCHeaderTR data)
        {
            if (expandedRowsTRDC.Contains(data))
            {
                expandedRowsTRDC.Remove(data);
            }
            else
            {
                expandedRowsTRDC.Add(data);
            }
        }


        private async Task LoadData()
        {
            try
            {
                FileResult = new();

                QueryModel<ModelFlowThruHeaderPO> ModelFlowThruHeaderPO = new QueryModel<ModelFlowThruHeaderPO>();
                ModelFlowThruHeaderPO.Data = new ModelFlowThruHeaderPO();
                ModelFlowThruHeaderPO.Data.DocumentNo = Id;
                //ModelFlowThruHeaderPO.Data.FromSiteId = loginService.activeUser.location;

                var data = await FlowThruServices.FlowThruDataPO(loginService.activeUser.token, ModelFlowThruHeaderPO);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }


                await CheckItem();
                await CheckVendor();

                StateHasChanged();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private async Task CheckItem()
        {
            try
            {
                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                foreach (var data in FileResult.ModelFlowThruDetailPO.GroupBy(x => x.ItemNo))
                {
                    if (data.Key != "SAMPLE")
                    {
                        ImportDetailV2 valData = new ImportDetailV2();
                        valData.IdItem = data.Key;
                        item.Data.ImportDetail.Add(valData);
                    }
                }

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ImportRequestItemResult = getItem.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private async Task CheckVendor()
        {
            try
            {
                QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                Vendor.Data = new ImportDataV2();
                Vendor.Data.ImportHeader.IdVendor = FileResult.ModelFlowThruHeaderPO.SourceofSupplied;


                var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                if (getVendor.Data != null)
                {
                    ImportRequestVendorResult = getVendor.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task GetStoreData()
        {
            isLoading = true;
            try
            {
                QueryModel<ModelFlowThruHeaderPO> Store = new QueryModel<ModelFlowThruHeaderPO>();
                Store.Data = new ModelFlowThruHeaderPO();
                Store.Data.DocumentNo = FileResult.ModelFlowThruHeaderPO.DocumentNo;


                var getStore = await FlowThruServices.FlowThruDataStore(loginService.activeUser.token, Store);
                if (getStore.Data != null)
                {
                    FlowThruDataStore = getStore.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
        }

        private async Task GetDCData()
        {
            isLoading = true;
            try
            {
                QueryModel<ModelFlowThruHeaderPO> DC = new QueryModel<ModelFlowThruHeaderPO>();
                DC.Data = new ModelFlowThruHeaderPO();
                DC.Data.DocumentNo = FileResult.ModelFlowThruHeaderPO.DocumentNo;


                var getDC = await FlowThruServices.FlowThruDataDC(loginService.activeUser.token, DC);
                if (getDC.Data != null)
                {
                    FlowThruDataDC = getDC.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
        }

    }
}
