using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using SupplyChainApplication.Client.Services.ReceiveWMS;
using AntDesign;

namespace SupplyChainApplication.Client.Pages.ReceiveWMS
{
    public partial class ReceiveWMSGetTrailer : ComponentBase
    {

        private bool isLoading = false;
        private string TrailerId = string.Empty;

        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        List<ReceiveWMSReportReceiptTrailer> FileResult = new List<ReceiveWMSReportReceiptTrailer>();

        protected override async Task OnInitializedAsync()
        {
            await GetPriv();
        }

        private async Task GetPriv()
        {
            try
            {
                if (!loginService.activeUser.userPrivileges.IsNullOrEmpty())
                {
                    loginService.activeUser.userPrivileges.Clear();
                }


                if (sessionStorage.ContainKey("PagePrivileges"))
                    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ReceiveWMSGetTrailer")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ReceiveWMSGetTrailer")).moduleId);
                            }
                        }
                    }

                    privilegeDataParam.moduleId = moduleid;
                    privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam = new();
                    privilegeDataParam.userLocationParam.SessionId = sessionStorage.GetItem<string>("SessionId");
                    privilegeDataParam.userLocationParam.MacAddress = "";
                    privilegeDataParam.userLocationParam.IpClient = "";
                    privilegeDataParam.userLocationParam.ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV"));
                    privilegeDataParam.userLocationParam.LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1];
                    privilegeDataParam.userLocationParam.Name = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam.CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]);
                    privilegeDataParam.userLocationParam.PageIndex = 1;
                    privilegeDataParam.userLocationParam.PageSize = 100;
                    privilegeDataParam.privileges = new();
                }

                var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);

                userPriv.Clear();

                if (res.isSuccess)
                {
                    if (res.Data.privileges.Any())
                    {
                        foreach (var priv in res.Data.privileges)
                        {
                            userPriv.Add(priv.privilegeId);
                        }
                    }

                    sessionStorage.SetItem("PagePrivileges", userPriv);

                    loginService.activeUser.userPrivileges = userPriv;
                    sessionStorage.RemoveItem("ModuleId");

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }


        private async Task GetTrailer()
        {
            isLoading = true;

            FileResult.Clear();
            QueryModel<ReceiveWMSReportReceiptTrailer> Trailer = new QueryModel<ReceiveWMSReportReceiptTrailer>();
            Trailer.Data = new();
            Trailer.Data.Warehouse = loginService.activeUser.location;
            Trailer.Data.TrailerId = TrailerId;

            var data = await ReceiveWMSServices.GetReceiveDataTrailer(loginService.activeUser.token, Trailer);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
            isLoading = false;

            StateHasChanged();
        }


        private async Task Clear()
        {
            FileResult.Clear();
            TrailerId = string.Empty;
        }

        private void ApproveHeaderAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            if (choice == true && isConfirmButtonClicked == true)
            {
                await SaveData();
            }

            isModalVisible = false;
            StateHasChanged();

        }

        private async Task SaveData()
        {
            isLoading = true;

            try
            {
                //var groupedData = FileResult
                //    .GroupBy(x => new { x.TrailerId, x.Warehouse, x.SourceId }).ToList();

                //if (groupedData.Count() == 1)
                //{
                    if (FileResult.Any(x => x.TrailingStatus == "Check In Pending" && x.LeadingStatus == "Check In Pending"))
                    {
                        QueryModel<ReceiveWMSHeaderDetail> TmpTrailer = new QueryModel<ReceiveWMSHeaderDetail>();
                        TmpTrailer.Data = new();
                        TmpTrailer.Data.ReceiveWMSHeader.ReceiveHeaderId = Guid.NewGuid().ToString();
                        TmpTrailer.Data.ReceiveWMSHeader.TrailerId = FileResult.FirstOrDefault()?.TrailerId;

                        TmpTrailer.Data.ReceiveWMSHeader.Warehouse = FileResult.FirstOrDefault()?.Warehouse;
                        TmpTrailer.Data.ReceiveWMSHeader.WarehouseName = loginService.locationsList.Where(x => x.locationId == TmpTrailer.Data.ReceiveWMSHeader.Warehouse).FirstOrDefault().locationName;


                        var sourceId = FileResult
                                       .Where(f => !string.IsNullOrEmpty(f.SourceId))
                                       .GroupBy(f => f.SourceId)
                                       .Select(g => g.Key)
                                       .Take(50)
                                       .ToList();

                        TmpTrailer.Data.ReceiveWMSHeader.SourceId = string.Join(",", sourceId);

                        var sourceName = FileResult
                                            .Where(f => !string.IsNullOrEmpty(f.SourceName))
                                            .GroupBy(f => f.SourceName)
                                            .Select(g => g.Key)
                                            .Take(100)
                                            .ToList();

                        TmpTrailer.Data.ReceiveWMSHeader.SourceName = string.Join(",", sourceName);
                        TmpTrailer.userEmail = loginService.activeUser.userName;

                        foreach (var valData in FileResult)
                        {
                            var receiveDetail = new SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSDetail
                            {
                                ReceiveDetailId = Guid.NewGuid().ToString(),
                                ReceiveHeaderId = TmpTrailer.Data.ReceiveWMSHeader.ReceiveHeaderId,
                                ReceiptId = valData.ReceiptId,
                                ReceiptType = valData.ReceiptType,
                                PurchaseOrderId = valData.PurchaseOrderId,
                                PurchaseOrderLineNumber = valData.PurchaseOrderLineNumber,
                                InternalOrderLineNumber = valData.InternalOrderLineNumber,
                                InternalReceiptNumber = valData.InternalReceiptNum,
                                InternalReceiptLineNumber = valData.InternalReceiptLineNum,
                                ERPOrderLineNum = valData.ErpOrderLineNum.ToString(),
                                ItemNo = valData.Item,
                                ItemName = valData.ItemDesc,
                                OriginalTotalQuantity = valData.OriginalTotalQuantityPO,
                                TotalQty = valData.TotalQty,
                                OpenQty = valData.OpenQty,
                                ReceivedQty = valData.ReceivedQty,
                                AllocatedQty = 0, // default kosong
                                UOM = valData.UOM,
                                LotControlled = valData.LotControlled == "Yes" ? true : false,
                                Notes = valData.Notes,
                                Status = 4,
                                Remarks = string.Empty,
                                AuditUserName = loginService.activeUser.userName,
                                AuditDateTime = DateTime.Now,
                                AuditActivity = "I",

                                UserDef1 = valData.UserDef1 ?? string.Empty,
                                Length = valData.Length,
                                Width = valData.Width,
                                Height = valData.Height,
                                DimensionUm = valData.DimensionUm ?? string.Empty,
                                Volume = valData.Volume,
                                TotalVolume = valData.TotalVolume,
                                Weight = valData.Weight,
                                WeightUm = valData.WeightUm ?? string.Empty,
                                TotalWeight = valData.TotalWeight,
                                ItemCategory1 = valData.ItemCategory1 ?? string.Empty,
                                ItemCategory2 = valData.ItemCategory2 ?? string.Empty,
                                ItemCategory3 = valData.ItemCategory3 ?? string.Empty,
                                ItemCategory4 = valData.ItemCategory4 ?? string.Empty,
                                ItemCategory5 = valData.ItemCategory5 ?? string.Empty,
                                ItemCategory6 = valData.ItemCategory6 ?? string.Empty,
                                NoSuratJalan = valData.NoSuratJalan ?? string.Empty

                            };

                            TmpTrailer.Data.ReceiveWMSDetail.Add(receiveDetail);
                        }


                        var ValResult = await ReceiveWMSServices.InsertReceiveWMSHeaderAndDetail(loginService.activeUser.token, TmpTrailer);
                        if (ValResult.isSuccess == true)
                        {
                            isLoading = false;
                            isModalVisible = false;
                            await Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Success, "Insert Data Success !");
                         
                        }
                        else
                        {
                            isLoading = false;
                            isModalVisible = false;
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, ValResult.ErrorMessage);
                        }
                    }
                    else
                    {
                        isLoading = false;
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "Status must be Check In Pending !");
                    }
                //}
                //else
                //{
                //    isLoading = false;
                //    isModalVisible = false;
                //    StateHasChanged();
                //    await NoticeWithIcon(NotificationType.Error, "Error Multiple Trailer or Source !");
                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                isLoading = false;
            }
         
        }


        private async Task NoticeWithIcon(NotificationType type, string Desc)
        {
            await _notice.Open(new NotificationConfig()
            {
                Message = "Notification",
                Description = Desc,
                Duration = 3,
                NotificationType = type
            });
        }

    }
}
