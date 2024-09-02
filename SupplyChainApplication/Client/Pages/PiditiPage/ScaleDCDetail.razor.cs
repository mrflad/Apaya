using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Piditi;
using static System.Net.WebRequestMethods;


namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScaleDCDetail : ComponentBase
    {
        [Parameter]
        public string IdHeaderPicklist { get; set; }


        public List<DataScale> FileResult = new List<DataScale>();
        private List<LoadData> loadedData = new List<LoadData>();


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
                //await LoadAndDisplayData();
            }
            StateHasChanged();
        }

        private async Task LoadAndDisplayData()
        {
            isLoading = true;
            loadedData.Clear();
            List<DataScale> TmpValData = new List<DataScale>();
            try
            {
                var GroupWave = FileResult.GroupBy(x => x.WaveNumber).Select(group => group.Key).ToList();

                await Parallel.ForEachAsync(GroupWave, new ParallelOptions { MaxDegreeOfParallelism = 10 }, async (data, i) =>
                {
                    var result = await PiditiServices.LoadData(token, data.ToString(), Convert.ToInt32(loginService.activeUser.location));

                    if (result.Count != 0)
                    {
                        var val = FileResult.Where(z => z.WaveNumber == data).ToList();

                        bool hasDuplicates = result.GroupBy(x => $"{x.WaveNumber}_{x.ShipmentId}_{x.Item}_{x.Lottable2}")
                          .Any(g => g.Count() > 1);

                        if (hasDuplicates == false)
                        {
                            var resultDict = result.ToDictionary(x => $"{x.WaveNumber}_{x.ShipmentId}_{x.Item}_{x.Lottable2}");

                            foreach (var v in val)
                            {
                                if (resultDict.TryGetValue($"{v.WaveNumber}_{v.ShipmentId}_{v.ItemNo}_{v.Lottable2}", out var TmpValue) == true)
                                {
                                    if (!string.Equals(v.InternalShipmentNumber.ToString(), TmpValue.InternalShipmentNumber) || !string.Equals(v.InternalShipmentLineNumber.ToString(), TmpValue.InternalShipmentLineNumber))
                                    {
                                        QueryModel<DataScale> dataTmp = new QueryModel<DataScale>();
                                        dataTmp.Data = new DataScale();

                                        dataTmp.Data.IdDetailPicklist = v.IdDetailPicklist;
                                        dataTmp.Data.InternalShipmentNumber = Convert.ToInt32(TmpValue.InternalShipmentNumber);
                                        dataTmp.Data.InternalShipmentLineNumber = Convert.ToInt32(TmpValue.InternalShipmentLineNumber);
                                        dataTmp.locationid = Convert.ToInt32(loginService.activeUser.location);
                                        dataTmp.userEmail = loginService.activeUser.userName;

                                        var valtmpData = await PiditiServices.UpdateInternalShimpentScale(dataTmp, token);
                                        if (valtmpData.Data == true)
                                        {
                                            FileResult.Clear();

                                            QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
                                            scaleDC.Data = new DataScale();
                                            scaleDC.Data.IdHeaderPiclist = Convert.ToInt32(IdHeaderPicklist);
                                            scaleDC.Data.DepartureSite = Convert.ToInt32(loginService.activeUser.location);

                                            var Send = await PiditiServices.GetDetailDataDCScale(scaleDC, token);
                                            if (Send.Data != null)
                                            {
                                                FileResult = Send.Data;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                });

                #region oldVersion
                //await Task.WhenAll(GroupWave.Select(async data =>
                //{
                //    var result = await PiditiServices.LoadData(token, data.ToString(), Convert.ToInt32(loginService.activeUser.location));

                //    if (result.Count != 0)
                //    {
                //        var val = FileResult.Where(z => z.WaveNumber == data).ToList();

                //        bool hasDuplicates = result.GroupBy(x => $"{x.WaveNumber}_{x.ShipmentId}_{x.Item}_{x.Lottable2}")
                //          .Any(g => g.Count() > 1);

                //        if (hasDuplicates == false)
                //        {
                //            var resultDict = result.ToDictionary(x => $"{x.WaveNumber}_{x.ShipmentId}_{x.Item}_{x.Lottable2}");

                //            foreach (var v in val)
                //            {
                //                if (resultDict.TryGetValue($"{v.WaveNumber}_{v.ShipmentId}_{v.ItemNo}_{v.Lottable2}", out var TmpValue) == true)
                //                {
                //                    if (!string.Equals(v.InternalShipmentNumber.ToString(), TmpValue.InternalShipmentNumber) || !string.Equals(v.InternalShipmentLineNumber.ToString(), TmpValue.InternalShipmentLineNumber))
                //                    {
                //                        DataScale valdata = new DataScale();
                //                        valdata.IdDetailPicklist = v.IdDetailPicklist;
                //                        valdata.InternalShipmentNumber = Convert.ToInt32(TmpValue.InternalShipmentNumber);
                //                        valdata.InternalShipmentLineNumber = Convert.ToInt32(TmpValue.InternalShipmentLineNumber);
                //                        TmpValData.Add(valdata);
                //                    }
                //                }
                //            }
                //        }
                //    }
                //}));

                //if (TmpValData.Count() != 0)
                //{
                //    foreach (var val in TmpValData)
                //    {
                //        QueryModel<DataScale> data = new QueryModel<DataScale>();
                //        data.Data = new DataScale();

                //        data.Data.IdDetailPicklist = val.IdDetailPicklist;
                //        data.Data.InternalShipmentNumber = val.InternalShipmentNumber;
                //        data.Data.InternalShipmentLineNumber = val.InternalShipmentLineNumber;
                //        data.locationid = Convert.ToInt32(loginService.activeUser.location);
                //        data.userEmail = loginService.activeUser.userName;

                //        var valtmpData = await PiditiServices.UpdateInternalShimpentScale(data, token);
                //        if (valtmpData.Data == true)
                //        {
                //            FileResult.Clear();

                //            QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
                //            scaleDC.Data = new DataScale();
                //            scaleDC.Data.IdHeaderPiclist = Convert.ToInt32(IdHeaderPicklist);
                //            scaleDC.Data.DepartureSite = Convert.ToInt32(loginService.activeUser.location);

                //            var Send = await PiditiServices.GetDetailDataDCScale(scaleDC, token);
                //            if (Send.Data != null)
                //            {
                //                FileResult = Send.Data;
                //            }
                //        }
                //    }
                //}
                #endregion
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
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
