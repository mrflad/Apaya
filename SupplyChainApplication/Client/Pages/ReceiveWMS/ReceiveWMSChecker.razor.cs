using DocumentFormat.OpenXml;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Security.Cryptography;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.ExtendedProperties;
using AntDesign;
using DocumentFormat.OpenXml.Bibliography;

namespace SupplyChainApplication.Client.Pages.ReceiveWMS
{
    public partial class ReceiveWMSChecker : ComponentBase
    {
        List<ReceiveWMSHeader> ListTrailer = new List<ReceiveWMSHeader>();
        ReceiveWMSHeader Header = new ReceiveWMSHeader();
        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSDetail> Detail = new();
        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> Checker = new();
        List<SCALEItemUOM> UOM = new();
        List<ReceiveWMSStatus> Status = new List<ReceiveWMSStatus>();

        List<ReceiveWMSDispCode> ReceiveWMSDispCode = new List<ReceiveWMSDispCode>();
        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> CheckerVal = new();

        string SiteNameData = "";

        List<ReceiveWMSCheckerTMP> TMPChecker = new();
        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> HistoryChecker = new();


        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> TmpFileResult = new();

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private bool isLoading = false;
        private IJSObjectReference _jsModule;
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;

        private bool isAdvancedFilterActive { get; set; } = false;
        private bool isInputDisabledTrailerId = false;
        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private int fundReturnPageActive = 0;
        private string advanceFilterOperandi = "AND";
        private List<fundReturnFilterValue> advanceFilter = new();

        public class fundReturnFilterValue
        {
            public string type { get; set; } = "ItemNo";
            public string value { get; set; } = string.Empty;
        }



        string TrailerId = "";
        public string idTrailer
        {
            get => TrailerId;
            set => TrailerId = value;
        }

        string Barcode = "";
        public string barcode
        {
            get => Barcode;
            set => Barcode = value;
        }

        private class ReceiveWMSCheckerTMP
        {
            public string Id { get; set; } = string.Empty;
           
            public string ItemNo { get; set; } = string.Empty;
            public string ItemName { get; set; } = string.Empty;
            public decimal Qty { get; set; } = 0;
            public List<ReceiveWMSCheckerLPN> LPN { get; set; } = new();
            public string UOM { get; set; } = string.Empty;
            public string Lottable { get; set; } = string.Empty;
            public string LotExpiration { get; set; } = string.Empty;
            public string LicencePlate { get; set; } = string.Empty;
            public string DispositionCode { get; set; } = string.Empty;
            public string DispositionCodeName { get; set; } = string.Empty;
            public bool LotControlled { get; set; } = false;
            public string Notes { get; set; } = string.Empty;
            public DateTime AuditDateTime { get; set; } = DateTime.Now; 
            public string TrailerId { get; set; } = string.Empty;

        }

        private class ReceiveWMSCheckerLPN
        {
            public decimal Qty { get; set; } = 0;
            public string QuantityUm { get; set; } = "";

            public decimal ConvertedLocQty { get; set; } = 0;
            public string ConvertedLocUm { get; set; } = "";  
            public string LicencePlate { get; set; } = string.Empty;
            public int InternalReceiptLineNumber { get; set; } = 0;

        }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;

            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailInbond.razor.js");
            SiteNameData = loginService.locationName;
            await GetPriv();
            fuelStockPageActive = 1;
            await GetReceiveWMSCheckerByUserPageTotal("");
            await LoadData(fuelStockPageActive, "");
            advanceFilter.Clear();
            advanceFilter.Add(new());

            isLoading = false;
            StateHasChanged();
        }

        private async Task GetReceiveWMSChecker(string ReceiveHeaderId)
        {
            try
            {
                QueryModel<ReceiveWMSHeader> ReceiveWMSHeader = new QueryModel<ReceiveWMSHeader>();
                ReceiveWMSHeader.Data = new ReceiveWMSHeader();
                ReceiveWMSHeader.Data.Warehouse = loginService.activeUser.location;
                ReceiveWMSHeader.Data.ReceiveHeaderId = ReceiveHeaderId;

                var data = await ReceiveWMSServices.GetReceiveWMSChecker(loginService.activeUser.token, ReceiveWMSHeader);
                if (data.Data != null)
                {
                    CheckerVal = data.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }


        private async Task GetReceiveWMSCheckerByUserPageTotal(string filter)
        {
            try
            {
                QueryModel<ReceiveWMSTrailerData> ReceiveWMSHeader = new QueryModel<ReceiveWMSTrailerData>();
                ReceiveWMSHeader.Data = new ReceiveWMSTrailerData();
                ReceiveWMSHeader.Data.Warehouse = loginService.activeUser.location;
                ReceiveWMSHeader.Data.Condition = filter;
                ReceiveWMSHeader.userEmail = loginService.activeUser.userName;

                var restRow = await ReceiveWMSServices.GetReceiveWMSCheckerByUserPageTotal(loginService.activeUser.token, ReceiveWMSHeader);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ReceiveWMSChecker")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ReceiveWMSChecker")).moduleId);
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

        private async Task LoadData(int PageNumber, string filter)
        {
            isLoading = true;
            HistoryChecker.Clear();
            TmpFileResult.Clear();
            Clearsync();

            QueryModel<ReceiveWMSTrailerData> ReceiveWMSHeader = new QueryModel<ReceiveWMSTrailerData>();
            ReceiveWMSHeader.Data = new ReceiveWMSTrailerData();
            ReceiveWMSHeader.Data.Warehouse = loginService.activeUser.location;
            ReceiveWMSHeader.Data.PageNumber = PageNumber;
            ReceiveWMSHeader.Data.Condition = filter;
            ReceiveWMSHeader.userEmail = loginService.activeUser.userName;

            var data = await ReceiveWMSServices.GetReceiveWMSCheckerByUserPage(loginService.activeUser.token, ReceiveWMSHeader);
            if (data.Data != null)
            {
                TmpFileResult = data.Data;
            }


            QueryModel<ReceiveWMSHeader> Trail = new QueryModel<ReceiveWMSHeader>();
            Trail.Data = new ReceiveWMSHeader();
            Trail.Data.Warehouse = loginService.activeUser.location;
            Trail.Data.Status = 1;
            Trail.userEmail = loginService.activeUser.userName;

            var dataTrail = await ReceiveWMSServices.GetReceiveWMSHeaderStatus(loginService.activeUser.token, Trail);
            if (dataTrail.Data != null)
            {
                ListTrailer = dataTrail.Data;
            }


            Status.Clear();
            QueryModel<string> TmpVal = new QueryModel<string>();
            TmpVal.Data = string.Empty;

            var restRow = await ReceiveWMSServices.GetReceiveWMSStatus(loginService.activeUser.token, TmpVal);
            Status = restRow.Data;


            QueryModel<ReceiveWMSDispCode> TmpDisp = new QueryModel<ReceiveWMSDispCode>();
            TmpDisp.Data = new ReceiveWMSDispCode();
            TmpDisp.Data.SiteId = loginService.activeUser.location;

            var Valdata = await ReceiveWMSServices.GetReceiveDataDispCode(loginService.activeUser.token, TmpDisp);
            if (Valdata.Data != null)
            {
                ReceiveWMSDispCode = Valdata.Data;
            }


            isLoading = false;
            StateHasChanged();
        }


        private async Task HandleInputIdSystem(ChangeEventArgs e)
        {
            isLoading = true;
            idTrailer = e.Value.ToString();
            await GetData(idTrailer);
            await GetReceiveWMSChecker(Header.ReceiveHeaderId);
            isLoading = false;
            StateHasChanged();
           
        }

        private async Task HandleBarcode(ChangeEventArgs e)
        {
            isLoading = true;
            try
            {
                barcode = e.Value.ToString();
                if (barcode != "" && barcode != string.Empty)
                {
                    await GetDataBarcode(barcode);
                }

  
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        //private async Task OnQtyChanged(string id)
        //{
        //    isLoading = true;

        //    var item = TMPChecker.FirstOrDefault(x => x.Id == id);
        //    if (item == null)
        //    {
        //        isLoading = false;
        //        StateHasChanged();
        //        return;
        //    }

        //    if (item.Qty <= 0)
        //    {
        //        item.LPN.Clear();
        //        isLoading = false;
        //        StateHasChanged();
        //        return;
        //    }

        //    item.LPN.Clear();


        //    var dataUOM = UOM
        //        .FirstOrDefault(x => x.Item == item.ItemNo && x.QuantityUM == "PL")
        //        ?.ConversionQty ?? 0;


        //    var DetailData = Detail
        //        .Where(x => x.ItemNo == item.ItemNo)
        //        .ToList();

        //    // ambil total existing qty dari CheckerVal (sudah ada di memory)
        //    var existingQtyDict = CheckerVal
        //        .Where(c => c.ItemNo == item.ItemNo)
        //        .GroupBy(c => c.InternalReceiptLineNumber)
        //        .ToDictionary(
        //            g => g.Key,            // key: line number (int)
        //            g => g.Sum(x => x.Qty) // value: total existing qty
        //        );

        //    decimal remainingQty = item.Qty;

        //    foreach (var po in DetailData)
        //    {
        //        if (remainingQty <= 0) break;

        //        // cek existing qty line ini
        //        existingQtyDict.TryGetValue(po.InternalReceiptLineNumber, out decimal existingQty);

        //        // hitung sisa open qty (openQty - existing)
        //        decimal sisaOpenQty = po.OpenQty - existingQty;

        //        if (sisaOpenQty <= 0)
        //            continue; // line sudah terpenuhi, skip

        //        decimal lineQtyToAllocate = Math.Min(sisaOpenQty, remainingQty);

        //        while (lineQtyToAllocate > 0)
        //        {
        //            decimal qtyForThisLPN;

        //            if (dataUOM > 0)
        //                qtyForThisLPN = Math.Min(dataUOM, lineQtyToAllocate);
        //            else
        //                qtyForThisLPN = lineQtyToAllocate;

        //            string lpnNumber = await onQtyChangedDispCode(item);

        //            item.LPN.Add(new ReceiveWMSCheckerLPN
        //            {
        //                Qty = qtyForThisLPN,
        //                LicencePlate = lpnNumber,
        //                InternalReceiptLineNumber = po.InternalReceiptLineNumber
        //            });

        //            lineQtyToAllocate -= qtyForThisLPN;
        //            remainingQty -= qtyForThisLPN;
        //        }
        //    }

        //    // kalau masih ada sisa qty setelah semua line terpenuhi
        //    if (remainingQty > 0)
        //    {
        //        // aturan bisnis: default taruh ke line terakhir
        //        var lastPo = DetailData.LastOrDefault();
        //        if (lastPo != null)
        //        {
        //            string lpnNumber = await onQtyChangedDispCode(item);

        //            item.LPN.Add(new ReceiveWMSCheckerLPN
        //            {
        //                Qty = remainingQty,
        //                LicencePlate = lpnNumber,
        //                InternalReceiptLineNumber = lastPo.InternalReceiptLineNumber
        //            });

        //            remainingQty = 0;
        //        }
        //    }

        //    isLoading = false;
        //    StateHasChanged();
        //}


        private async Task OnQtyChanged(string id)
        {
            isLoading = true;

            var item = TMPChecker.FirstOrDefault(x => x.Id == id);
            if (item == null)
            {
                isLoading = false;
                StateHasChanged();
                return;
            }

            if (item.Qty <= 0)
            {
                item.LPN.Clear();
                isLoading = false;
                StateHasChanged();
                return;
            }

            item.LPN.Clear();

            // Ambil list UOM item, urutkan terbesar → terkecil
            var uoms = UOM
                .Where(x => x.Item == item.ItemNo)
                .OrderByDescending(x => x.ConversionQty)
                .ToList();

            // Cari UOM sequence paling rendah (base UOM → contoh: MTR)
            var baseUom = uoms.OrderBy(x => x.Sequence).FirstOrDefault();
            if (baseUom == null)
            {
                isLoading = false;
                return;
            }

            decimal remainingQty = item.Qty;

            // Detail data line PO
            var detailData = Detail
                .Where(x => x.ItemNo == item.ItemNo && x.Status == 4)
                .ToList();

            // Hitung qty existing yg sudah dialokasikan per line
            var existingQtyDict = CheckerVal
                .Where(c => c.ItemNo == item.ItemNo && c.Status == 4)
                .GroupBy(c => c.InternalReceiptLineNumber)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Qty)
                );

            foreach (var po in detailData)
            {
                if (remainingQty <= 0) break;

                existingQtyDict.TryGetValue(po.InternalReceiptLineNumber, out decimal existingQty);
                decimal sisaOpenQty = po.OpenQty - existingQty;
                if (sisaOpenQty <= 0) continue;

                decimal lineQtyToAllocate = Math.Min(sisaOpenQty, remainingQty);

                // pecah line ini ke UOM terbesar → terkecil
                foreach (var uom in uoms)
                {
                    if (lineQtyToAllocate <= 0) break;

                    //var uomCount = Math.Floor(lineQtyToAllocate / uom.ConversionQty);
                    //if (uomCount > 0)
                    //{
                    //    decimal allocatedQty = uomCount * uom.ConversionQty;

                    //    string lpnNumber = await onQtyChangedDispCode(item);

                    //    item.LPN.Add(new ReceiveWMSCheckerLPN
                    //    {
                    //        Qty = allocatedQty,                   // selalu dalam base UOM (contoh: MTR)
                    //        QuantityUm = baseUom.QuantityUM,

                    //        ConvertedLocQty = uomCount,           // contoh: 1
                    //        ConvertedLocUm = uom.QuantityUM,      // contoh: ROLL / PALLET / MTR

                    //        LicencePlate = lpnNumber,
                    //        InternalReceiptLineNumber = po.InternalReceiptLineNumber
                    //    });

                    //    lineQtyToAllocate -= allocatedQty;
                    //    remainingQty -= allocatedQty;
                    //}

                    var uomCount = Math.Floor(lineQtyToAllocate / uom.ConversionQty);
                    if (uomCount > 0)
                    {
                        decimal allocatedQty = uomCount * uom.ConversionQty;

                        if (uom.QuantityUM == "PL" && uomCount > 1)
                        {
                            // pecah per LPN
                            for (int i = 0; i < uomCount; i++)
                            {
                                string lpnNumber = await onQtyChangedDispCode(item);

                                item.LPN.Add(new ReceiveWMSCheckerLPN
                                {
                                    Qty = uom.ConversionQty,              // setiap LPN 1 konversi qty
                                    QuantityUm = baseUom.QuantityUM,      // PL

                                    ConvertedLocQty = 1,                  // tiap LPN = 1 PL
                                    ConvertedLocUm = uom.QuantityUM,      // contoh: PL

                                    LicencePlate = lpnNumber,
                                    InternalReceiptLineNumber = po.InternalReceiptLineNumber
                                });

                                lineQtyToAllocate -= uom.ConversionQty;
                                remainingQty -= uom.ConversionQty;
                            }
                        }
                        else
                        {
                            // default, seperti semula
                            string lpnNumber = await onQtyChangedDispCode(item);

                            item.LPN.Add(new ReceiveWMSCheckerLPN
                            {
                                Qty = allocatedQty,                   // dalam base UOM
                                QuantityUm = baseUom.QuantityUM,

                                ConvertedLocQty = uomCount,
                                ConvertedLocUm = uom.QuantityUM,

                                LicencePlate = lpnNumber,
                                InternalReceiptLineNumber = po.InternalReceiptLineNumber
                            });

                            lineQtyToAllocate -= allocatedQty;
                            remainingQty -= allocatedQty;
                        }
                    }



                }

                // kalau ada sisa kecil yg tidak bisa dibagi ke UOM besar → masukkan ke base UOM
                if (lineQtyToAllocate > 0)
                {
                    string lpnNumber = await onQtyChangedDispCode(item);

                    item.LPN.Add(new ReceiveWMSCheckerLPN
                    {
                        Qty = lineQtyToAllocate,
                        QuantityUm = baseUom.QuantityUM,

                        ConvertedLocQty = lineQtyToAllocate,
                        ConvertedLocUm = baseUom.QuantityUM,

                        LicencePlate = lpnNumber,
                        InternalReceiptLineNumber = po.InternalReceiptLineNumber
                    });

                    remainingQty -= lineQtyToAllocate;
                    lineQtyToAllocate = 0;
                }
            }

            // kalau masih ada sisa qty → taruh ke line terakhir (aturan bisnis)
            if (remainingQty > 0)
            {
                var lastPo = detailData.LastOrDefault();
                if (lastPo != null)
                {
                    string lpnNumber = await onQtyChangedDispCode(item);

                    item.LPN.Add(new ReceiveWMSCheckerLPN
                    {
                        Qty = remainingQty,
                        QuantityUm = baseUom.QuantityUM,

                        ConvertedLocQty = remainingQty,
                        ConvertedLocUm = baseUom.QuantityUM,

                        LicencePlate = lpnNumber,
                        InternalReceiptLineNumber = lastPo.InternalReceiptLineNumber
                    });

                    remainingQty = 0;
                }
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task GetData(string TrailerId)
        {
            try
            {
                Header = new ReceiveWMSHeader();

                QueryModel<ReceiveWMSHeader> TmpHeader = new QueryModel<ReceiveWMSHeader>();
                TmpHeader.Data = new ReceiveWMSHeader();
                TmpHeader.Data.TrailerId = TrailerId;
                TmpHeader.Data.Warehouse = loginService.activeUser.location;

                var data = await ReceiveWMSServices.GetReceiveWMSHeaderByTrailerId(loginService.activeUser.token, TmpHeader);
                if (data.Data != null)
                {
                    Header = data.Data;
                }

                if (Header.TrailerId != string.Empty)
                {
                    Detail.Clear();
                    QueryModel<ReceiveWMSHeader> TmpDetail = new QueryModel<ReceiveWMSHeader>();
                    TmpDetail.Data = new ReceiveWMSHeader();
                    TmpDetail.Data.ReceiveHeaderId = Header.ReceiveHeaderId;
                    TmpDetail.Data.Warehouse = loginService.activeUser.location;

                    var dataDetail = await ReceiveWMSServices.GetReceiveWMSDetail(loginService.activeUser.token, TmpDetail);
                    if (dataDetail.Data != null)
                    {
                        Detail = dataDetail.Data;
                    }

                    isInputDisabledTrailerId = true;
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Invalid Trailer Id");
                    isInputDisabledTrailerId = false;
                }


            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task GetDataBarcode(string barcodeTmp)
        {
            try
            {
                QueryModel<ReceiveWMSMasterItem> TmpDetail = new QueryModel<ReceiveWMSMasterItem>();
                TmpDetail.Data = new ReceiveWMSMasterItem();
                TmpDetail.Data.Barcode = barcodeTmp;

                var dataDetail = await ReceiveWMSServices.GetReceiveWMSBarcode(loginService.activeUser.token, TmpDetail);
                if (dataDetail.Data != null)
                {
                    if (Header.TrailerId != string.Empty)
                    {
                        Detail.Clear();
                        QueryModel<ReceiveWMSHeader> valTmpDetail = new QueryModel<ReceiveWMSHeader>();
                        valTmpDetail.Data = new ReceiveWMSHeader();
                        valTmpDetail.Data.ReceiveHeaderId = Header.ReceiveHeaderId;
                        valTmpDetail.Data.Warehouse = loginService.activeUser.location;

                        var dataDetailVal = await ReceiveWMSServices.GetReceiveWMSDetail(loginService.activeUser.token, valTmpDetail);
                        if (dataDetailVal.Data != null)
                        {
                            Detail = dataDetailVal.Data;
                        }

                        var check = Detail.Where(a => dataDetail.Data.Any(b => b.ItemNo == a.ItemNo)).ToList();

                        if (check.Count() != 0)
                        {
                            ReceiveWMSCheckerTMP data = new();
                            data.Id = Guid.NewGuid().ToString();
                            data.ItemNo = check.FirstOrDefault().ItemNo;
                            data.ItemName = check.FirstOrDefault().ItemName;
                            data.AuditDateTime = DateTime.Now;
                            data.UOM = check.FirstOrDefault().UOM;
                            data.Qty = 0;
                            data.Notes = string.Join(";", check.Where(x => !string.IsNullOrEmpty(x.Notes)).Select(x => x.Notes));
                            data.LotControlled = check.FirstOrDefault()?.LotControlled ?? false;

                            await CheckUOM(data.ItemNo);

                            TMPChecker.Add(data);
                            barcode = string.Empty;
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Invalid Item");
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Error TrailerId..!");
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Invalid Item");
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckUOM(string ItemNo)
        {
            isLoading = true;

            try
            {
                var dataDetail = new QueryModel<ReceiveWMSHeaderDetail>
                {
                    Data = new ReceiveWMSHeaderDetail(),
                    userEmail = loginService.activeUser.userName
                };

                var tmpVal = new SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker
                {
                    ItemNo = ItemNo
                };

                dataDetail.Data.ReceiveWMSHeader.Warehouse = Header.Warehouse;
                dataDetail.Data.ReceiveWMSChecker.Add(tmpVal);

                var result = await ReceiveWMSServices.GetItemUOMs(loginService.activeUser.token, dataDetail);

                if (result.isSuccess)
                {
                    var newItems = result.Data; 
                    if (newItems != null)
                    {
                        foreach (var newItem in newItems)
                        {
                            var existing = UOM.FirstOrDefault(x =>
                                x.Sequence == newItem.Sequence &&
                                x.Item.Equals(newItem.Item, StringComparison.OrdinalIgnoreCase) &&
                                x.QuantityUM.Equals(newItem.QuantityUM, StringComparison.OrdinalIgnoreCase)
                            );

                            if (existing != null)
                            {
                                existing.ConversionQty = newItem.ConversionQty;
                                existing.Description = newItem.Description;
                                existing.DimensionUM = newItem.DimensionUM;
                                existing.InternalItemUM = newItem.InternalItemUM;
                            }
                            else
                            {
                                UOM.Add(newItem);
                            }
                        }
                    }
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        string GenerateUniqueNumber(int length)
        {
            if (length <= 0 || length > 18) // max 18 digit untuk ulong
                throw new ArgumentException("Length must be between 1 and 18", nameof(length));

            byte[] bytes = new byte[8]; // 8 byte = 64 bit
            RandomNumberGenerator.Fill(bytes);

            ulong randomValue = BitConverter.ToUInt64(bytes, 0);

            ulong maxValue = (ulong)Math.Pow(10, length);
            randomValue %= maxValue;

            return randomValue.ToString("D" + length);
        }

        private void DeleteChecker(ReceiveWMSCheckerTMP data)
        {
            TMPChecker.Remove(data);
        }

        private async Task SaveAsync()
        {
            try
            {
                if (TMPChecker.Count() != 0)
                {
                    isConfirmButtonClicked = true;
                    isModalVisible = true;
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No data scan..!");
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            try
            {
                if (choice == true && isConfirmButtonClicked == true)
                {
                    if (Header.TrailerId != string.Empty)
                    {
                        await SaveCheck();
                      
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "TrailerID Invalid..!");
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isModalVisible = false;
            StateHasChanged();

        }


        static string NormalizeLP(string? lp) => (lp ?? string.Empty).Replace("\uFEFF", "").Trim().Trim('"').ToUpperInvariant();

        private async Task SaveCheck()
        {
            isLoading = true;
            try
            {

                foreach (var LPN in TMPChecker)
                {
                    foreach (var dataLPN in LPN.LPN)
                    {
                        if (await CheckLPN(dataLPN.LicencePlate) == true)
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "LPN already exist..! " + LPN.ItemNo + " - " + dataLPN.LicencePlate);
                            throw new Exception();
                        }
                    }
                }

                Checker.Clear();
                foreach (var dataTmp in TMPChecker)
                {

                    if (dataTmp.LPN == null || !dataTmp.LPN.Any())
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>(
                            "showAlert",
                            $"Item : {dataTmp.ItemNo} ({dataTmp.ItemName}) Invalid Licence Plate..!"
                        );
                        Checker.Clear();
                        break;
                    }
                    if (dataTmp.LPN.Any(x => string.IsNullOrWhiteSpace(x.LicencePlate)))
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>(
                            "showAlert",
                            $"License Plate : {dataTmp.ItemNo} ({dataTmp.ItemName}) is null or empty..!"
                        );
                        Checker.Clear();
                        break;
                    }
                    if (dataTmp.LPN.Any(x => x.LicencePlate.Length > 25))
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>(
                            "showAlert",
                            $"License Plate : {dataTmp.ItemNo} ({dataTmp.ItemName}) must not exceed 25 characters..!"
                        );
                        Checker.Clear();
                        break;
                    }
                    if (dataTmp.LotControlled == true && dataTmp.Lottable == string.Empty)
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>(
                            "showAlert",
                            $"Lottable : {dataTmp.ItemNo} ({dataTmp.ItemName})  is null or empty..!"
                        );
                        Checker.Clear();
                        break;
                    }


                    var valTotalQtyDetail = Detail.Where(x => x.ItemNo == dataTmp.ItemNo).ToList().Sum(y => y.OpenQty);
                    var valTotalQtyAllLPN = TMPChecker.Where(x => x.ItemNo == dataTmp.ItemNo).Sum(y => y.LPN.Sum(t => t.Qty));

                    if (valTotalQtyAllLPN <= valTotalQtyDetail)
                    {
                        foreach (var tmpVal in dataTmp.LPN)
                        {
                            SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker tmp = new();
                            tmp.ReceiveCheckerHeaderId = Guid.NewGuid().ToString();
                            tmp.ReceiveHeaderId = Header.ReceiveHeaderId;
                            tmp.InternalReceiptLineNumber = tmpVal.InternalReceiptLineNumber;
                            tmp.ItemNo = dataTmp.ItemNo;
                            tmp.ItemName = dataTmp.ItemName;
                            tmp.Qty = tmpVal.Qty;
                            tmp.UOM = tmpVal.QuantityUm;
                            tmp.ConvertedLocQty = tmpVal.ConvertedLocQty;
                            tmp.ConvertedLocUm = tmpVal.ConvertedLocUm;
                            tmp.Lottable = dataTmp.Lottable.ToUpper();
                            tmp.LotExpiration = dataTmp.LotExpiration;
                            tmp.LicencePlate = tmpVal.LicencePlate;
                            tmp.DispositionCode = dataTmp.DispositionCode;
                            tmp.DispositionCodeName = dataTmp.DispositionCodeName;

                            Checker.Add(tmp);
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>(
                                "showAlert",
                                $"Over Qty : {dataTmp.ItemNo} ({dataTmp.ItemName})\n Maksimum Qty: {valTotalQtyDetail.ToString("N2")}"
                            );

                        Checker.Clear();
                        break;
                    }
                }
           
                var dup = Checker
                              .Where(x => !string.IsNullOrWhiteSpace(x.LicencePlate))
                              .Select(x => new { LP = NormalizeLP(x.LicencePlate), Row = x })
                              .GroupBy(x => x.LP)
                              .Where(g => g.Count() > 1)  
                              .Select(g => new { LP = g.Key, Count = g.Count() })
                              .ToList();

                if (dup.Any())
                {
                    var first = dup.First();
                    await _jsModule.InvokeAsync<IJSObjectReference>(
                    "showAlert",
                           $"Duplicate Licence Plate: {first.LP}"
                       );

                    Checker.Clear();
                }
                else
                {
                    if (Checker.Count() != 0)
                    {
                        QueryModel<ReceiveWMSHeaderDetail> dataDetail = new QueryModel<ReceiveWMSHeaderDetail>();
                        dataDetail.Data = new ReceiveWMSHeaderDetail();

                        dataDetail.Data.ReceiveWMSHeader.Warehouse = Header.Warehouse;
                        dataDetail.Data.ReceiveWMSChecker = Checker;
                        dataDetail.userEmail = loginService.activeUser.userName;

                        var result = await ReceiveWMSServices.InsertReceiveWMSChecker(loginService.activeUser.token, dataDetail);
                        if (result.isSuccess == true)
                        {
                            Checker.Clear();
                            TMPChecker.Clear();

                            await GetData(idTrailer);
                            await GetReceiveWMSChecker(Header.ReceiveHeaderId);

                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async void ClearTrailer()
        {
            isLoading = true;
            TrailerId = string.Empty;
            Header = new ReceiveWMSHeader();
            Detail.Clear();
            Checker.Clear();
            TMPChecker.Clear();
            isInputDisabledTrailerId = false;


            QueryModel<ReceiveWMSHeader> Trail = new QueryModel<ReceiveWMSHeader>();
            Trail.Data = new ReceiveWMSHeader();
            Trail.Data.Warehouse = loginService.activeUser.location;
            Trail.Data.Status = 1;
            Trail.userEmail = loginService.activeUser.userName;

            var dataTrail = await ReceiveWMSServices.GetReceiveWMSHeaderStatus(loginService.activeUser.token, Trail);
            if (dataTrail.Data != null)
            {
                ListTrailer = dataTrail.Data;
            }

            isLoading = false;
            StateHasChanged();
        }

        private async void Clearsync()
        {
            isLoading = true;
            try
            {
                TrailerId = string.Empty;
                Header = new ReceiveWMSHeader();
                Detail.Clear();
                Checker.Clear();
                TMPChecker.Clear();
                isInputDisabledTrailerId = false;

                QueryModel<ReceiveWMSHeader> Trail = new QueryModel<ReceiveWMSHeader>();
                Trail.Data = new ReceiveWMSHeader();
                Trail.Data.Warehouse = loginService.activeUser.location;
                Trail.Data.Status = 1;
                Trail.userEmail = loginService.activeUser.userName;

                var dataTrail = await ReceiveWMSServices.GetReceiveWMSHeaderStatus(loginService.activeUser.token, Trail);
                if (dataTrail.Data != null)
                {
                    ListTrailer = dataTrail.Data;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task<bool> CheckLPN(string LPN)
        {
            bool result = false;
            try
            {
                QueryModel<ReceiveWMSHeaderDetail> dataDetail = new QueryModel<ReceiveWMSHeaderDetail>();
                dataDetail.Data = new ReceiveWMSHeaderDetail();

                SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker data = new();
                data.LicencePlate = LPN;

                dataDetail.Data.ReceiveWMSHeader.Warehouse = Header.Warehouse;
                dataDetail.Data.ReceiveWMSChecker.Add(data);
                dataDetail.userEmail = loginService.activeUser.userName;

                var valTmp = await ReceiveWMSServices.GetReceiveWMSCheckLicencePlate(loginService.activeUser.token, dataDetail);
                if (valTmp.Data != null)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }


        private async Task LPNPreviewAll(string Id, string LicensePlate)
        {
            isLoading = true;
            try
            {
                QueryModel<ReceiveWMSHeader> TmpHeader = new();
                TmpHeader.Data = new();
                if (LicensePlate == string.Empty)
                {
                    TmpHeader.Data.ReceiveHeaderId = Id;
                    TmpHeader.Data.Warehouse = loginService.activeUser.location;
                }
                else
                {
                    TmpHeader.Data.ReceiveHeaderId = Id;
                    TmpHeader.Data.TrailerId = LicensePlate;
                    TmpHeader.Data.Warehouse = loginService.activeUser.location;
                }

                var result = await ReceiveWMSServices.ReceiveWMSGetReportLPN(loginService.activeUser.token, TmpHeader);

                if (result.isSuccess == true)
                {
                    var base64 = Convert.ToBase64String(result.Data);
                    var url = $"data:application/pdf;base64,{base64}";
                    await _jsModule.InvokeVoidAsync("openPdf", url);
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task LPNPreviewChecker(ReceiveWMSCheckerLPN dataDetail, ReceiveWMSCheckerTMP dataDetailHeader)
        {
            isLoading = true;
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> TmpHeader = new();
                TmpHeader.Data = new();
                TmpHeader.Data.LicencePlate = dataDetail.LicencePlate;
                TmpHeader.Data.ItemNo = dataDetailHeader.ItemNo;
                TmpHeader.Data.ItemName = dataDetailHeader.ItemName;
                TmpHeader.Data.TrailerId = idTrailer;
                TmpHeader.Data.AuditDateTime = DateTime.Now;
                TmpHeader.userAction = loginService.locationsList.Where(x => x.locationId == loginService.activeUser.location).FirstOrDefault()?.locationName ?? string.Empty;
                TmpHeader.Data.Qty = dataDetail.Qty;
                TmpHeader.Data.Lottable = dataDetailHeader.Lottable;

                var result = await ReceiveWMSServices.ReceiveWMSGetReportLPNChecker(loginService.activeUser.token, TmpHeader);

                if (result.isSuccess == true)
                {
                    var base64 = Convert.ToBase64String(result.Data);
                    var url = $"data:application/pdf;base64,{base64}";
                    await _jsModule.InvokeVoidAsync("openPdf", url);
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        internal string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        string? FormatDate(string? date)
        {
            if (DateTime.TryParse(date, out var dt))
                return dt.ToString("yyyy-MM-dd");
            return null;
        }

        void OnLotExpirationChanged(string? value, ReceiveWMSCheckerTMP val)
        {
            if (DateTime.TryParse(value, out var dt))
            {
                val.LotExpiration = dt.ToString("yyyy-MM-dd");
            }
            else
            {
                val.LotExpiration = string.Empty;
            }
        }

        private async Task OnDispCodeChanged(ChangeEventArgs e, ReceiveWMSCheckerTMP dataTmp)
        {
            var selectedCode = e.Value?.ToString();
            dataTmp.DispositionCode = selectedCode;

            var selectedItem = ReceiveWMSDispCode.FirstOrDefault(x => x.Id == selectedCode);
            dataTmp.DispositionCodeName = selectedItem?.Description ?? string.Empty;

            await OnQtyChanged(dataTmp.Id);
        }

        private async Task<string> onQtyChangedDispCode(ReceiveWMSCheckerTMP dataTmp)
        {
            string result = string.Empty;

            try
            {
                var selectedItem = ReceiveWMSDispCode.FirstOrDefault(x => x.Id == dataTmp.DispositionCode);
                string Description = selectedItem?.Description ?? string.Empty;

                if (Description == "TO-TI")
                {
                    bool isExist = true;
                    int attempt = 0;
                    const int maxAttempt = 20;

                    while (isExist && attempt < maxAttempt)
                    {
                        result = loginService.activeUser.location
                                 + Header.TrailerId.Substring(Header.TrailerId.Length - 13)
                                 + GenerateUniqueNumber(5);

                        isExist = await CheckLPN(result);
                        attempt++;
                    }

                    if (isExist)
                    {
                        throw new Exception("Failed to generate unique LPN after max attempts.");
                    }
                }
                else if (Description == "FLOWTHRU")
                {
                    bool isExist = true;
                    int attempt = 0;
                    const int maxAttempt = 20;

                    while (isExist && attempt < maxAttempt)
                    {
                        result = loginService.activeUser.location + DateTime.Now.ToString("yyMMdd") + "FT" + GenerateUniqueNumber(7);

                        isExist = await CheckLPN(result);
                        attempt++;
                    }

                    if (isExist)
                    {
                        throw new Exception("Failed to generate unique LPN after max attempts.");
                    }
                }
                else
                {
                    bool isExist = true;
                    int attempt = 0;
                    const int maxAttempt = 20;

                    while (isExist && attempt < maxAttempt)
                    {
                        result = loginService.activeUser.location + DateTime.Now.ToString("yyMMdd") + GenerateUniqueNumber(12);

                        isExist = await CheckLPN(result);
                        attempt++;
                    }

                    if (isExist)
                    {
                        throw new Exception("Failed to generate unique LPN after max attempts.");
                    }
                }



            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;

        }


        private async Task GetPage(int page)
        {
            fundReturnPageActive = page;
            isLoading = true;
            string getFundReturnDocumentParam = string.Empty;

            if (isAdvancedFilterActive)
            {
                string compileCond = "AND ";

                foreach (var fil in advanceFilter)
                {
                    if (fil.type.Equals("ItemNo"))
                    {
                        compileCond += $"a.ItemNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("ItemName"))
                    {
                        compileCond += $"a.ItemName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("TrailerId"))
                    {
                        compileCond += $"b.TrailerId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                  
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, "");
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                if (!advanceFilter.Any(x => x.type.Length < 1))
                {
                    if (advanceFilter.Any(x => !validateInputFilter(x.value)))
                    {
                        await _jsModule.InvokeVoidAsync("showAlert", "Input Value is not Valid !");
                        return;
                    }

                    QueryModel<string> param = new();
                    //fundReturnFilterActive = true;
                    isAdvancedFilterActive = true;
                    isLoading = true;
                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "AND ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("ItemNo"))
                        {
                            compileCond += $"a.ItemNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("ItemName"))
                        {
                            compileCond += $"a.ItemName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("TrailerId"))
                        {
                            compileCond += $"b.TrailerId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetReceiveWMSCheckerByUserPageTotal(compileCond);

                    isLoading = false;
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                //fundReturnFilterActive = false;
                isAdvancedFilterActive = false;
                fundReturnPageActive = 1;
                QueryModel<string> param = new();

                await GetReceiveWMSCheckerByUserPageTotal("");
                await LoadData(1, "");

                isLoading = false;
                advanceFilter.Clear();
                advanceFilter.Add(new());

                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private bool validateInputFilter(string paramValue)
        {
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }

        private async Task OnTabScan()
        {
            isLoading = true;
            try
            {
                await LoadData(fuelStockPageActive, "");
                advanceFilter.Clear();
                advanceFilter.Add(new());

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task OnTabHistory()
        {
            isLoading = true;
            try
            {
                TmpFileResult.Clear();

                await GetReceiveWMSCheckerByUserPageTotal("");

                QueryModel<ReceiveWMSTrailerData> ReceiveWMSHeader = new QueryModel<ReceiveWMSTrailerData>();
                ReceiveWMSHeader.Data = new ReceiveWMSTrailerData();
                ReceiveWMSHeader.Data.Warehouse = loginService.activeUser.location;
                ReceiveWMSHeader.Data.PageNumber = 1;
                ReceiveWMSHeader.Data.Condition = "";
                ReceiveWMSHeader.userEmail = loginService.activeUser.userName;

                var data = await ReceiveWMSServices.GetReceiveWMSCheckerByUserPage(loginService.activeUser.token, ReceiveWMSHeader);
                if (data.Data != null)
                {
                    TmpFileResult = data.Data;
                }


            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private void GetReportReceive()
        {
            //System.Data.DataTable dt = new System.Data.DataTable();
            //dt.Columns.Add("LicensePlate");
            //dt.Columns.Add("ItemNo");
            //dt.Columns.Add("ItemName");
            //dt.Columns.Add("TrailerId");
            //dt.Columns.Add("ReceiptDate");
            //dt.Columns.Add("QRCode");

            //DataRow dr = dt.NewRow();
            //foreach (var value in Checker)
            //{
            //    DataRow dr = dt.NewRow();
            //    dr["LicensePlate"] = value.LicencePlate ?? "";
            //    dr["ItemNo"] = value.ItemNo ?? "";
            //    dr["ItemName"] = value.ItemName ?? "";
            //    dr["TrailerId"] = value.TrailerId ?? "";
            //    dr["ReceiptDate"] = value.AuditDateTime?.ToString("yyyy-MM-dd HH:mm");
            //    dr["QRCode"] = value.QRCode ?? "";
            //    dt.Rows.Add(dr);
            //}



            //string mimeType = string.Empty;
            //int extension = 1;

            //string url = navigate.ToAbsoluteUri($"/Reports/ReceiveWMSLicensePlate.rdlc").ToString();

            //Dictionary<string, string> param = new();

            //LocalReport localReport = new LocalReport(url);
            //localReport.AddDataSource("ReceiveWMSLicensePlate", dt);
            //var result = localReport.Execute(RenderType.Pdf, extension, param, mimeType);
            //return File(result.MainStream, "application/pdf");

        }

    }
}
