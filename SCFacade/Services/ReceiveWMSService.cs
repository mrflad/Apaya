using SCFacade.Models;
using SCFacade.Models.DbModel;
using RestSharp;
using Newtonsoft.Json.Linq;
using SCFacade.Models.ReceiveWMS;
using Newtonsoft.Json;
using System.Collections.Generic;
using SCFacade.Models.Piditi;
using DocumentFormat.OpenXml.Drawing;

namespace SCFacade.Services
{
    public class ReceiveWMSService
    {

        public string GetToken(string url, string client_id, string client_secret, string resource)
        {
            string token = string.Empty;
            try
            {
                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;

                request.AddParameter("client_id", client_id);
                request.AddParameter("client_secret", client_secret);
                request.AddParameter("grant_type", "client_credentials");
                request.AddParameter("resource", resource);


                RestResponse response = client.Execute(request);
                if (response != null && response.IsSuccessful)
                {
                    Models.Piditi.DataScaleAccessTokenResponse? accessTokenResponse = JsonConvert.DeserializeObject<Models.Piditi.DataScaleAccessTokenResponse>(response.Content);
                    token = accessTokenResponse.AccessToken;
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
                Console.WriteLine(ex.Message.ToString());
            }
            return token;
        }

        public async Task<List<SCALEItemUOM>> GetItemUOMs(string url, List<ReceiveWMSChecker> data, string token, string Warehouse)
        {
            List<SCALEItemUOM> result = new();

            try
            {
                var itemNo = data?.FirstOrDefault()?.ItemNo ?? string.Empty;
                var client = new RestClient($"{url}/GetItemUOMs?item={itemNo}&company=cmss");
                RestRequest request = new RestRequest();
                request.Method = Method.Get;
                request.AddHeader("accept", "application/json");
                request.AddHeader("Warehouse", Warehouse);
                request.AddHeader("Authorization", $"Bearer {token}");



                RestResponse response = client.Execute(request);
                if (response.IsSuccessful && response.Content != null)
                {
                    result = System.Text.Json.JsonSerializer.Deserialize<List<SCALEItemUOM>>(response.Content,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<SCALEItemUOM>();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        public async Task<List<RespondValiedateCont>> ContainersValidate(string url, List<ReceiveWMSChecker> data, string token, string Warehouse)
        {
            List<RespondValiedateCont> result = new();

            try
            {
                foreach (var valData in data)
                {
                    var client = new RestClient($"{url}"+valData.LicencePlate + "&warehouse="+ Warehouse + "");
                    RestRequest request = new RestRequest();
                    request.Method = Method.Get;
                    request.AddHeader("accept", "application/json");
                    request.AddHeader("Warehouse", Warehouse);
                    request.AddHeader("Authorization", $"Bearer {token}");

                    RestResponse response = client.Execute(request);
                    if (response.IsSuccessful && response.Content != null)
                    {
                        var temp = System.Text.Json.JsonSerializer.Deserialize<RespondValiedateCont>(
                            response.Content,
                            new System.Text.Json.JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                        temp.Message = temp.Message + "|" + valData.ItemNo + "-"+  valData.ItemName + "|" + valData.LicencePlate;
                        result.Add(temp);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }


        public async Task<Models.ReceiveWMS.Root> ProcessDataScaleReceivingCheckin(ReceiveWMSScaleData dataList)
        {

            CheckinDetailEntity detail = new();
            CheckinContainerEntity cont = new();

            var root = new Models.ReceiveWMS.Root
            {
                PartialError = null,
                InternalContNum = 0,
                ContainerStatus = 0,
                ContainerType = null,
                CheckedInReceiptContainers = new List<object>(),
                CheckedInChildContainers = new List<object>(),
                InternalRecContainerNumbers = null,
                PutawayGroupsResponseEntities = null,
                UnunitizeContainersWithNoValidItemBaseUOM = true,
                InternalReceiptNum = dataList.InternalReceiptNumber,
                ReceivingPreferences = dataList.ReceivingPreferences ?? string.Empty,
                CheckinDetailEntities = new List<CheckinDetailEntity>()
            };


            if (dataList.DispositionCode == "1")
            {
                detail = new CheckinDetailEntity
                {
                    InternalLineNum = dataList.InternalReceiptLineNumber,
                    Quantity = (int)dataList.Qty,
                    LocatingRule = null,
                    ToLocation = null,
                    DispositionCode = dataList.DispositionCode,
                    ReasonCode = null,
                    Error = null,
                    SuppressQCCheck = false,
                    SuppressVerifyItemUOM = true,
                    SuppressItemWithNoDM = true,
                    Uoms = null,
                    LocInvAttributesId = null,
                    ItemUms = null,
                    CheckinContainerEntities = new List<CheckinContainerEntity>()
                };


                cont = new CheckinContainerEntity
                {
                    ERPLineNumber = null,
                    InternalContainerNum = 0,
                    InternalReceiptLineNum = 0,
                    IncludeInterfaced = false,
                    Item = null,
                    ItemDesc = null,
                    ItemImageUrl = null,
                    Company = null,
                    ConvertedLocQty = Convert.ToInt32(dataList.ConvertedLocQty),
                    ConvertedLocUm = dataList.ConvertedLocUm,
                    Quantity = (int)dataList.Qty,
                    QuantityUm = dataList.UOM,
                    LicensePlate = dataList.LicencePlate,
                    CatchWeightItems = null,
                    SerialNums = null,
                    Lot = dataList.Lottable,
                    LotExpiration = dataList.LotExpiration,
                    InventoryStatus = null,
                    Frozen = false,
                    LotAttributes = null,
                    Selected = false,
                    ReasonCode = null,
                    DispositionCode = dataList.DispositionCode,
                    LocatingRule = null,
                    LocInvAttributesId = null,
                    ToLocation = null,
                    X = 1,
                    Y = 1
                };
            }
            else
            {
                detail = new CheckinDetailEntity
                {
                    InternalLineNum = dataList.InternalReceiptLineNumber,
                    Quantity = (int)dataList.Qty,
                    LocatingRule = dataList.DispositionCodeName,
                    ToLocation = null,
                    DispositionCode = dataList.DispositionCode,
                    ReasonCode = null,
                    Error = null,
                    SuppressQCCheck = false,
                    SuppressVerifyItemUOM = true,
                    SuppressItemWithNoDM = true,
                    Uoms = null,
                    LocInvAttributesId = null,
                    ItemUms = null,
                    CheckinContainerEntities = new List<CheckinContainerEntity>()
                };


                cont = new CheckinContainerEntity
                {
                    ERPLineNumber = null,
                    InternalContainerNum = 0,
                    InternalReceiptLineNum = 0,
                    IncludeInterfaced = false,
                    Item = null,
                    ItemDesc = null,
                    ItemImageUrl = null,
                    Company = null,
                    ConvertedLocQty = Convert.ToInt32(dataList.ConvertedLocQty),
                    ConvertedLocUm = dataList.ConvertedLocUm,
                    Quantity = (int)dataList.Qty,
                    QuantityUm = dataList.UOM,
                    LicensePlate = dataList.LicencePlate,
                    CatchWeightItems = null,
                    SerialNums = null,
                    Lot = dataList.Lottable,
                    LotExpiration = dataList.LotExpiration,
                    InventoryStatus = null,
                    Frozen = false,
                    LotAttributes = null,
                    Selected = false,
                    ReasonCode = null,
                    DispositionCode = dataList.DispositionCode,
                    LocatingRule = dataList.DispositionCodeName,
                    LocInvAttributesId = null,
                    ToLocation = null,
                    X = 1,
                    Y = 1
                };
            }

    

            #region Old
            //if (decimal.TryParse(Convert.ToString(dataList.AuditActivity), out decimal result))
            //{
            //    if (dataList.Qty >= Convert.ToDecimal(dataList.AuditActivity))
            //    {
            //        cont = new CheckinContainerEntity
            //        {
            //            ERPLineNumber = null,
            //            InternalContainerNum = 0,
            //            InternalReceiptLineNum = 0,
            //            IncludeInterfaced = false,
            //            Item = null,
            //            ItemDesc = null,
            //            ItemImageUrl = null,
            //            Company = null,
            //            ConvertedLocQty = 1,
            //            ConvertedLocUm = "PL",
            //            Quantity = (int)dataList.Qty,
            //            QuantityUm = dataList.UOM,
            //            LicensePlate = dataList.LicencePlate,
            //            CatchWeightItems = null,
            //            SerialNums = null,
            //            Lot = dataList.Lottable,
            //            LotExpiration = dataList.LotExpiration,
            //            InventoryStatus = null,
            //            Frozen = false,
            //            LotAttributes = null,
            //            Selected = false,
            //            ReasonCode = null,
            //            DispositionCode = dataList.DispositionCode,
            //            LocatingRule = null,
            //            LocInvAttributesId = null,
            //            ToLocation = null,
            //            X = 1,
            //            Y = 1
            //        };
            //    }
            //    else
            //    {
            //        cont = new CheckinContainerEntity
            //        {
            //            ERPLineNumber = null,
            //            InternalContainerNum = 0,
            //            InternalReceiptLineNum = 0,
            //            IncludeInterfaced = false,
            //            Item = null,
            //            ItemDesc = null,
            //            ItemImageUrl = null,
            //            Company = null,
            //            ConvertedLocQty = (int)dataList.Qty,
            //            ConvertedLocUm = dataList.UOM,
            //            Quantity = (int)dataList.Qty,
            //            QuantityUm = dataList.UOM,
            //            LicensePlate = dataList.LicencePlate,
            //            CatchWeightItems = null,
            //            SerialNums = null,
            //            Lot = dataList.Lottable,
            //            LotExpiration = dataList.LotExpiration,
            //            InventoryStatus = null,
            //            Frozen = false,
            //            LotAttributes = null,
            //            Selected = false,
            //            ReasonCode = null,
            //            DispositionCode = dataList.DispositionCode,
            //            LocatingRule = null,
            //            LocInvAttributesId = null,
            //            ToLocation = null,
            //            X = 1,
            //            Y = 1
            //        };
            //    }
            //}
            //else
            //{
            //    cont = new CheckinContainerEntity
            //    {
            //        ERPLineNumber = null,
            //        InternalContainerNum = 0,
            //        InternalReceiptLineNum = 0,
            //        IncludeInterfaced = false,
            //        Item = null,
            //        ItemDesc = null,
            //        ItemImageUrl = null,
            //        Company = null,
            //        ConvertedLocQty = (int)dataList.Qty,
            //        ConvertedLocUm = dataList.UOM,
            //        Quantity = (int)dataList.Qty,
            //        QuantityUm = dataList.UOM,
            //        LicensePlate = dataList.LicencePlate,
            //        CatchWeightItems = null,
            //        SerialNums = null,
            //        Lot = dataList.Lottable,
            //        LotExpiration = dataList.LotExpiration,
            //        InventoryStatus = null,
            //        Frozen = false,
            //        LotAttributes = null,
            //        Selected = false,
            //        ReasonCode = null,
            //        DispositionCode = dataList.DispositionCode,
            //        LocatingRule = null,
            //        LocInvAttributesId = null,
            //        ToLocation = null,
            //        X = 1,
            //        Y = 1
            //    };
            //}
            #endregion


            detail.CheckinContainerEntities.Add(cont);

            root.CheckinDetailEntities.Add(detail);
          

            return root;
        }


        public async Task<List<LocatedContainer>> ProcessDataScaleReceivingLocate(ReceiveWMSScaleData data)
        {
            var result = new List<LocatedContainer>();

            if (data.InternalRecContainerNumbers != 0)
            {
                result.Add(new LocatedContainer
                {
                    InternalReceiptContainerNum = data.InternalRecContainerNumbers,
                    InternalReceiptNum = data.InternalReceiptNumber,
                    ProcessImmediateNeeds = 0,
                    AdditionalInfoRequired = true,
                    RecPref = "Trailer Check-In"
                });
            }

            return result;
        }


        public async Task<List<InternalReceipt>> ProcessDataScaleAssignedToTrailerId(List<ReceiveWMSTrailer> data)
        {
            var result = new List<InternalReceipt>();

            foreach (var value in data)
            {
                result.Add(new InternalReceipt
                {
                    InternalReceiptNum = value.InternalReceiptNo
                });

            }



            return result;
        }


        public async Task<List<InternalReceiptLine>> ProcessDataScaleDeletedReceiptDetails(ReceiveWMSDetail data)
        {
            var result = new List<InternalReceiptLine>();
     
            result.Add(new InternalReceiptLine
            {
                InternalReceiptLineNum = data.InternalReceiptLineNumber
            });
         
            return result;
        }

        public async Task<ReceiptDetail> ProcessDataScaleReceiveDetailUpdateQty(ReceiveWMSDetail data, ReceiveWMSHeader Header)
        {
            //var result = new ReceiptDetail
            //{
            //    InternalReceiptLineNum = data.InternalReceiptLineNumber,
            //    CatchWeightReqd = false,
            //    Company = "CMSS",
            //    DateTimeStamp = DateTime.Now, 
            //    InternalReceiptNum = data.InternalReceiptNumber,
            //    Item = data.ItemNo,
            //    ItemDesc = data.ItemName,
            //    Lot = null,
            //    OpenQty = data.OpenQty,
            //    OriginalTotalQuantity = data.OriginalTotalQuantity,
            //    ProcessStamp = "ValidateDO",
            //    PurchaseOrderDetailId = data.InternalOrderLineNumber,
            //    PurchaseOrderId = data.PurchaseOrderId,
            //    PurchaseOrderLineNumber = data.PurchaseOrderLineNumber,
            //    QuantityUm = data.UOM,
            //    ReceiptDate = DateTime.Now,
            //    ReceiptId = data.ReceiptId,
            //    ShipFrom = Header.SourceId,
            //    TotalQty = data.AllocatedQty,
            //    UserDef1 = data.UOM, 
            //    UserStamp = Header.AuditUserName,
            //    Warehouse = Header.Warehouse,
            //    LotControlled = data.LotControlled
            //};

            var result = new ReceiptDetail
            {
                InternalReceiptLineNum = data.InternalReceiptLineNumber,
                CatchWeightReqd = false,
                Company = "CMSS",
                ConversionHeight = 0,
                ConversionLength = 0,
                ConversionQty = 0,
                ConversionUm = null,
                ConversionWeight = 0,
                ConversionWidth = 0,
                CustomerOrderNum = null,
                DateTimeStamp = DateTime.Now,
                ErpOrderLineNum = Convert.ToInt32(data.ERPOrderLineNum),
                ErpOrderNum = null,
                ErpOrderType = null,
                ExpectedInvSts = null,
                ExpirationDateTime = null,
                HazardousCode = null,
                InterfaceRecordId = null,
                InternalReceiptNum = data.InternalReceiptNumber,
                InventorySts = null,
                Item = data.ItemNo,
                ItemCategory1 = data.ItemCategory1?.ToString() ?? string.Empty,
                ItemCategory2 = data.ItemCategory2?.ToString(),
                ItemCategory3 = data.ItemCategory3?.ToString(),
                ItemCategory4 = data.ItemCategory4?.ToString(),
                ItemCategory5 = data.ItemCategory5?.ToString(),
                ItemCategory6 = data.ItemCategory6?.ToString(),
                ItemCategory7 = null,
                ItemCategory8 = null,
                ItemCategory9 = null,
                ItemCategory10 = null,
                ItemClass = null,
                ItemColor = null,
                ItemDepartment = null,
                ItemDesc = data.ItemName,
                ItemDimensionUm = data.DimensionUm,
                ItemDivision = null,
                ItemHeight = data.Height,
                ItemLength = data.Length,
                ItemListPrice = 0,
                ItemNetPrice = 0,
                ItemSize = null,
                ItemStyle = null,
                ItemWeight = data.Weight,
                ItemWidth = data.Width,
                LaunchNum = 0,
                LocatingRule = null,
                Lot = null,
                LotControlled = data.LotControlled,
                ManuallyEntered = null,
                ManufacturedDateTime = null,
                OpenQty = data.OpenQty,
                OriginalTotalQuantity = data.OriginalTotalQuantity,
                Priority = 0,
                ProcessStamp = "ValidateDO",
                PurchaseOrderDetailId = data.InternalOrderLineNumber,
                PurchaseOrderId = data.PurchaseOrderId,
                PurchaseOrderLineNumber = data.PurchaseOrderLineNumber,
                PutListNum = 0,
                PutLoc = null,
                PutZone = null,
                QuantityUm = data.UOM,
                ReceiptDate = DateTime.Now,
                ReceiptId = data.ReceiptId,
                SerialNumReqd = null,
                ShipFrom = Header.SourceId,
                SourceId = null,
                StatusFlowName = null,
                TotalQty = data.AllocatedQty,
                TotalWeight = data.TotalWeight,
                UserDef1 = data.UserDef1,
                UserDef2 = null,
                UserDef3 = null,
                UserDef4 = null,
                UserDef5 = null,
                UserDef6 = null,
                UserDef7 = 0,
                UserDef8 = 0,
                UserStamp = Header.AuditUserName,
                Value = 0,
                VolumeUm = null,
                Warehouse = Header.Warehouse,
                WeightUm = data.WeightUm
            };


            return result;
        }

        public async Task<List<RootNewItemUnitOfMeasure>> ProcessDataitemUnitOfMeasuresApiNew(List<ReceiveWMSItemUOM> data)
        {
            var result = new List<RootNewItemUnitOfMeasure>();

            foreach (var value in data)
            {

                var newItemUOM = new NewItemUnitOfMeasureDO
                {
                    Company = "CMSS",
                    Item = value.ItemNo,
                    ConversionQty = value.ConvertionQty,
                    Length = value.Length,
                    Width = value.Width,
                    Height = value.Height,
                    Weight = value.Weight,
                    MovementCls = null,
                    Sequence = 0,
                    TreatFullPct = value.TreatPercent,
                    TreatAsLoose = value.TreatLoose,
                    DimensionUm = value.DimensionUm,
                    WeightUm = value.WeightUm,
                    QuantityUm = value.QtyUm,
                    DateTimeStamp = DateTime.Now,
                    UserStamp = value.AuditUserName,
                    InternalItemUm = 0,
                    EpcPackageId = 0,
                    ItemClass = null,
                    ProcessStamp = null,
                    SlottingId = null,
                    SlottingPalletHi = 0,
                    SlottingPalletTi = 0,
                    UserDef1 = null, 
                    UserDef2 = null,
                    UserDef3 = null,
                    UserDef4 = null,
                    UserDef5 = null,
                    UserDef6 = null,
                    UserDef7 = 0,
                    UserDef8 = 0
                };

                result.Add(new RootNewItemUnitOfMeasure
                {
                    NewItemUnitOfMeasureDO = newItemUOM,
                    Validated = false,
                    LocUMWarningForExistingInventoryProcessed = false,
                    LocUMWarningForExistingOverridesProcessed = false,
                    UserChoiceOnLocUmWarningForExistingInventory = false
                });
            }
            return result;
        }

        public async Task<List<RootNewItemUnitOfMeasure>> ProcessDataitemUnitOfMeasuresApiUpdate(List<ReceiveWMSItemUOM> data)
        {
            var result = new List<RootNewItemUnitOfMeasure>();

            foreach (var value in data)
            {

                var newItemUOM = new NewItemUnitOfMeasureDO
                {
                    Company = "CMSS",
                    Item = value.ItemNo,
                    ConversionQty = value.ConvertionQty,
                    Length = value.Length,
                    Width = value.Width,
                    Height = value.Height,
                    Weight = value.Weight,
                    MovementCls = null,
                    Sequence = value.Sequence,
                    TreatFullPct = value.TreatPercent,
                    TreatAsLoose = value.TreatLoose,
                    DimensionUm = value.DimensionUm,
                    WeightUm = value.WeightUm,
                    QuantityUm = value.QtyUm,
                    DateTimeStamp = DateTime.Now,
                    UserStamp = value.AuditUserName,
                    InternalItemUm = value.ItemId,
                    EpcPackageId = 0,
                    ItemClass = null,
                    ProcessStamp = null,
                    SlottingId = null,
                    SlottingPalletHi = 0,
                    SlottingPalletTi = 0,
                    UserDef1 = null,
                    UserDef2 = null,
                    UserDef3 = null,
                    UserDef4 = null,
                    UserDef5 = null,
                    UserDef6 = null,
                    UserDef7 = 0,
                    UserDef8 = 0
                };

                result.Add(new RootNewItemUnitOfMeasure
                {
                    NewItemUnitOfMeasureDO = newItemUOM,
                    Validated = false,
                    LocUMWarningForExistingInventoryProcessed = false,
                    LocUMWarningForExistingOverridesProcessed = false,
                    UserChoiceOnLocUmWarningForExistingInventory = false
                });
            }
            return result;
        }

        public async Task<List<DeleteReceipt>> ProcessDataScaleDeletedReceipt(ReceiveWMSDetail data)
        {
            var result = new List<DeleteReceipt>();

            result.Add(new DeleteReceipt
            {
                InternalReceiptNum = data.InternalReceiptNumber.ToString()
            });

            return result;
        }



        public async Task<ReceiveWMSGeneralModel> receiptcheckin(string url, ReceiveWMSGeneralModel GeneralData, string token, string Username)
        {
            foreach (var dataGroup in GeneralData.ReceiveWMSScaleData)
            {
                ReceiveWMSScaleTracking tracking = new();

                Models.ReceiveWMS.Root root = await ProcessDataScaleReceivingCheckin(dataGroup);

                try
                {
                    var client = new RestClient(url);
                    RestRequest request = new RestRequest();
                    request.Method = Method.Post;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", GeneralData.Warehouse);
                    request.AddHeader("UserName", "randy.kautsar");
                    request.AddHeader("Authorization", "Bearer " + token);

                    request.AddJsonBody(root);
                    var jsonContent = JsonConvert.SerializeObject(root);

                    RestResponse response = client.Execute(request);
                    string contentData = response.Content ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                    {
                        var json = JObject.Parse(contentData);
                        string message = json["Message"]?.ToString() ?? "Unknown error occurred.";
                     
                        dataGroup.Remark = message;
                        
                    }
                    else
                    {
                        var json = JObject.Parse(contentData);
                        var TmpContainer = json["CheckedInReceiptContainers"]?.ToObject<List<ContainerData>>();                     
                       
                        int numbers = TmpContainer.Where(x => x.CONTAINER_ID == dataGroup.LicencePlate).FirstOrDefault()?.INTERNAL_REC_CONT_NUM ?? 0;

                        dataGroup.Status = 7;
                        dataGroup.InternalRecContainerNumbers = numbers;
                        dataGroup.Remark = string.Empty;
                       
                        
                    }

                    tracking.ReceiveTrackingId = Guid.NewGuid().ToString();
                    tracking.ReceiveScaleId = dataGroup.ReceiveScaleId;
                    tracking.SentJson = jsonContent;
                    tracking.RespondJson = contentData;
                    tracking.AuditUserName = Username;
                    tracking.AuditDateTime = DateTime.Now;
                    tracking.AuditActivity = "I";

                    GeneralData.ReceiveWMSScaleTracking.Add(tracking);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    throw;
                }
            }

            return GeneralData;
        }

        public async Task<ReceiveWMSGeneralModel> LocatedContainer(string url, ReceiveWMSGeneralModel GeneralData, string token, string Username)
        {

            ReceiveWMSScaleTracking tracking = new();

            foreach (var dataGroup in GeneralData.ReceiveWMSScaleData)
            {
                List<LocatedContainer> Cons = await ProcessDataScaleReceivingLocate(dataGroup);

                try
                {
                    var client = new RestClient(url);
                    RestRequest request = new RestRequest();
                    request.Method = Method.Post;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", GeneralData.Warehouse);
                    request.AddHeader("UserName", "randy.kautsar");
                    request.AddHeader("Authorization", "Bearer " + token);

                    request.AddJsonBody(Cons);
                    var jsonContent = JsonConvert.SerializeObject(Cons);

                    RestResponse response = client.Execute(request);

                    string contentData = response.Content;


                    if (response.Content.Contains("ErrorType") || response.Content == "")
                    {
                        var json = JObject.Parse(response.Content);

                        foreach (var item in Cons)
                        {
                            var valData = GeneralData.ReceiveWMSScaleData.Where(x => x.InternalRecContainerNumbers == item.InternalReceiptContainerNum).FirstOrDefault();

                            string message = json["Message"]?.ToString();
                            valData.Remark = message ?? "Unknown error occurred.";
                        }

                    }
                    else
                    {
                        foreach (var item in Cons)
                        {
                            var valData = GeneralData.ReceiveWMSScaleData.Where(x => x.InternalRecContainerNumbers == item.InternalReceiptContainerNum).FirstOrDefault();

                            valData.Status = 8;
                            valData.Remark = "";
                        }


                    }

                    foreach (var data in GeneralData.ReceiveWMSScaleData)
                    {
                        tracking.ReceiveTrackingId = Guid.NewGuid().ToString();
                        tracking.ReceiveScaleId = data.ReceiveScaleId;
                        tracking.SentJson = jsonContent;
                        tracking.RespondJson = contentData ?? string.Empty;
                        tracking.AuditUserName = Username;
                        tracking.AuditDateTime = DateTime.Now;
                        tracking.AuditActivity = "I";

                        GeneralData.ReceiveWMSScaleTrackingLocate.Add(tracking);
                    }



                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                }
            }



            return GeneralData;
        }

        public async Task<ReceiveWMSTrailerData> AssignedToTrailerId(string url, ReceiveWMSTrailerData Data, string token, string Username)
        {
            var groupedData = Data.ReceiveWMSTrailer
                .GroupBy(x => x.TrailerId)
                .Select(g => new
                {
                    TrailerId = g.Key,
                    Items = g.ToList()
                })
                .ToList();

            foreach (var group in groupedData)
            {
                var Cons = await ProcessDataScaleAssignedToTrailerId(group.Items);
                var jsonContent = JsonConvert.SerializeObject(Cons);
                string contentData = "";
                string remark = "";
                int status = 10;

                try
                {
                    RestRequest request = new RestRequest();
                    var client = new RestClient($"{url}?trailerId={group.TrailerId}&processConfirmation=false");
                    request.Method = Method.Post;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", group.Items.FirstOrDefault()?.Warehouse ?? string.Empty);
                    request.AddHeader("UserName", Username);
                    request.AddHeader("Authorization", "Bearer " + token);
                    request.AddJsonBody(Cons);

                    var response = await client.ExecuteAsync(request);
                    contentData = response?.Content ?? "";

                    if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                    {
                        try
                        {
                            var json = JObject.Parse(contentData);
                            remark = json["Message"]?.ToString() ?? "Unknown error occurred.";
                        }
                        catch
                        {
                            remark = "Failed to parse error message.";
                        }
                    }
                    else
                    {
                        status = 9;
                        remark = "";
                    }
                }
                catch (Exception ex)
                {
                    remark = $"Exception: {ex.Message}";
                }


                foreach (var item in group.Items)
                {
                    item.Status = status;
                    item.Remark = remark;


                    Data.ReceiveWMSScaleTracking.Add(new ReceiveWMSScaleTracking
                    {
                        ReceiveTrackingId = Guid.NewGuid().ToString(),
                        ReceiveScaleId = item.ReceiveTrailerId, 
                        TrailerId = item.TrailerId,
                        SentJson = jsonContent,
                        RespondJson = contentData,
                        AuditUserName = item.AuditUserName,
                        AuditDateTime = DateTime.Now,
                        AuditActivity = "I"
                    });
                }
            }

            return Data;
        }

        public async Task<ReceiveWMSTrailerData> SaveReceiptHeader(string urlGetReceipt, string urlSaveReceipt, ReceiveWMSTrailerData Data, string token, string Username)
        {
            var groupedData = Data.ReceiveWMSTrailer
                .GroupBy(x => new { x.LMNo, x.TONo })
                .Select(g => new
                {
                    LMNo = g.Key.LMNo,
                    TONo = g.Key.TONo,
                    Items = g.ToList()
                })
                .ToList();



            foreach (var group in groupedData)
            {
                ReceiptHeader Header = new();
                string contentDataGet = "";
                string remarkGet = "";

                try
                {
                    RestRequest request = new RestRequest();
                    var client = new RestClient($"{urlGetReceipt}?receiptId={group.TONo}&warehouse={group.Items.FirstOrDefault()?.Warehouse}&recPref=Trailer%20Check-In");
                    request.Method = Method.Get;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", group.Items.FirstOrDefault()?.Warehouse ?? string.Empty);
                    request.AddHeader("UserName", Username);
                    request.AddHeader("Authorization", "Bearer " + token);

                    var response = await client.ExecuteAsync(request);
                    contentDataGet = response?.Content ?? "";

                    if (string.IsNullOrWhiteSpace(contentDataGet) || contentDataGet.Contains("ErrorType"))
                    {
                        try
                        {
                            var json = JObject.Parse(contentDataGet);
                            remarkGet = json["Message"]?.ToString() ?? "Unknown error occurred.";
                        }
                        catch
                        {
                            remarkGet = "Failed to parse error message.";
                        }
                    }
                    else
                    {
                        var jsonObj = JObject.Parse(contentDataGet);
                        var header = jsonObj["receipts"]?[0]?["ReceiptHeader"]
                                      .ToObject<ReceiptHeader>();

                        header.TrailerId = group.LMNo;
                        header.UserDef1 = group.LMNo;
                        Header = header;
                    }
                }
                catch (Exception ex)
                {
                    remarkGet = $"Exception: {ex.Message}";
                }


                if (Header.InternalReceiptNum != "0" || Header.InternalReceiptNum != null)
                {
                 
                    var jsonContent = JsonConvert.SerializeObject(Header);
                    string contentData = "";
                    string remark = "";
                    int status = 10;

                    try
                    {
                        RestRequest request = new RestRequest();
                        var client = new RestClient($"{urlSaveReceipt}?InternalReceiptNum={Header.InternalReceiptNum}");
                        request.Method = Method.Put;
                        request.AddHeader("Content-Type", "application/json");
                        request.AddHeader("Accept", "application/json");
                        request.AddHeader("Warehouse", group.Items.FirstOrDefault()?.Warehouse ?? string.Empty);
                        request.AddHeader("UserName", Username);
                        request.AddHeader("Authorization", "Bearer " + token);
                        request.AddJsonBody(Header);

                        var response = await client.ExecuteAsync(request);
                        contentData = response?.Content ?? "";

                        if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                        {
                            try
                            {
                                var json = JObject.Parse(contentData);
                                remark = json["Message"]?.ToString() ?? "Unknown error occurred.";
                            }
                            catch
                            {
                                remark = "Failed to parse error message.";
                            }
                        }
                        else
                        {
                            status = 9;
                            remark = "";
                        }
                    }
                    catch (Exception ex)
                    {
                        remark = $"Exception: {ex.Message}";
                    }

                    foreach (var item in group.Items)
                    {
                        item.Status = status;
                        item.Remark = remark;


                        Data.ReceiveWMSScaleTracking.Add(new ReceiveWMSScaleTracking
                        {
                            ReceiveTrackingId = Guid.NewGuid().ToString(),
                            ReceiveScaleId = item.ReceiveTrailerId,
                            TrailerId = item.TrailerId,
                            SentJson = jsonContent,
                            RespondJson = contentData,
                            AuditUserName = item.AuditUserName,
                            AuditDateTime = DateTime.Now,
                            AuditActivity = "I"
                        });
                    }
                 }
            }
         return Data;
        }

        public async Task<ReceiveWMSHeaderDetail> DetailUpdateQty(string url, ReceiveWMSHeaderDetail Data, string token, string Username)
        {
            var Cons = await ProcessDataScaleReceiveDetailUpdateQty(Data.ReceiveWMSDetail.FirstOrDefault(), Data.ReceiveWMSHeader);

            var jsonContent = JsonConvert.SerializeObject(Cons);
            string contentData = "";
            string remark = "";

            try
            {
                RestRequest request = new RestRequest();
                var client = new RestClient($"{url}?internalReceiptLineNum={Data.ReceiveWMSDetail.FirstOrDefault().InternalReceiptLineNumber}");
                request.Method = Method.Put;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", Data.ReceiveWMSHeader.Warehouse);
                request.AddHeader("UserName", Username);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(Cons);

                var response = await client.ExecuteAsync(request);
                contentData = response?.Content ?? "";

                if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                {
                    try
                    {
                        var json = JObject.Parse(contentData);
                        remark = json["Message"]?.ToString() ?? "Unknown error occurred.";
                        Data.ReceiveWMSDetail.FirstOrDefault().Remarks = remark;
                    }
                    catch
                    {
                        remark = "Failed to parse error message.";
                        Data.ReceiveWMSDetail.FirstOrDefault().Remarks = remark;
                    }
                }
                else
                {
                    Data.ReceiveWMSDetail.FirstOrDefault().TotalQty = Cons.TotalQty;
                    Data.ReceiveWMSDetail.FirstOrDefault().OpenQty = Cons.TotalQty;
                    Data.ReceiveWMSDetail.FirstOrDefault().ReceivedQty = Cons.TotalQty;

                    remark = "";
                    Data.ReceiveWMSDetail.FirstOrDefault().Remarks = remark;
                }
            }
            catch (Exception ex)
            {
                Data.ReceiveWMSDetail.FirstOrDefault().Remarks = ex.Message;
            }


            Data.ReceiveWMSDetailTracking.Add(new ReceiveWMSScaleTracking
            {
                ReceiveTrackingId = Guid.NewGuid().ToString(),
                ReceiveScaleId = Data.ReceiveWMSDetail.FirstOrDefault().ReceiveDetailId,
                SentJson = jsonContent,
                RespondJson = contentData,
                AuditUserName = Username,
                AuditDateTime = DateTime.Now,
                AuditActivity = "I"
            });


            return Data;
        }

        public async Task<ReceiveWMSHeaderDetail> DeletedReceiptDetails(string url, ReceiveWMSHeaderDetail Data, string token, string Username)
        {
            var Cons = await ProcessDataScaleDeletedReceiptDetails(Data.ReceiveWMSDetail.FirstOrDefault());

            var jsonContent = JsonConvert.SerializeObject(Cons);
            string contentData = "";
            string remark = "";

            try
            {
                RestRequest request = new RestRequest();
                var client = new RestClient(url);
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", Data.ReceiveWMSHeader.Warehouse);
                request.AddHeader("UserName", Username);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(Cons);

                var response = await client.ExecuteAsync(request);
                contentData = response?.Content ?? "";

                if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                {
                    try
                    {
                        var json = JObject.Parse(contentData);
                        remark = json["Message"]?.ToString() ?? "Unknown error occurred.";
                        Data.ReceiveWMSDetail.FirstOrDefault().Remarks = remark;
                    }
                    catch
                    {
                        remark = "Failed to parse error message.";
                        Data.ReceiveWMSDetail.FirstOrDefault().Remarks = remark;
                    }
                }
                else
                {
                    Data.ReceiveWMSDetail.FirstOrDefault().Status = 5;


                    remark = "";
                }
            }
            catch (Exception ex)
            {
                Data.ReceiveWMSDetail.FirstOrDefault().Remarks = ex.Message;
            }


            Data.ReceiveWMSDetailTracking.Add(new ReceiveWMSScaleTracking
            {
                ReceiveTrackingId = Guid.NewGuid().ToString(),
                ReceiveScaleId = Data.ReceiveWMSDetail.FirstOrDefault().ReceiveDetailId,
                SentJson = jsonContent,
                RespondJson = contentData,
                AuditUserName = Username,
                AuditDateTime = DateTime.Now,
                AuditActivity = "I"
            });


            return Data;
        }

        public async Task<ReceiveWMSItemUOMData> itemUnitOfMeasuresApiNew(string url, ReceiveWMSItemUOMData Data, string token, string Username)
        {
            var GetDataApi = await ProcessDataitemUnitOfMeasuresApiNew(Data.ReceiveWMSItemUOM);

            foreach (var ValData in GetDataApi)
            {
                var jsonContent = JsonConvert.SerializeObject(ValData);
                string contentData = "";
                string remark = "";
                int status = 10;

                try
                {
                    RestRequest request = new RestRequest();
                    var client = new RestClient(url);
                    request.Method = Method.Post;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", Data.ReceiveWMSItemUOM.FirstOrDefault()?.SiteId ?? string.Empty);
                    request.AddHeader("UserName", Username);
                    request.AddHeader("Authorization", "Bearer " + token);
                    request.AddJsonBody(ValData);

                    var response = await client.ExecuteAsync(request);
                    contentData = response?.Content ?? "";

                    if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                    {
                        try
                        {
                            var json = JObject.Parse(contentData);
                            remark =  json["Message"]?.ToString() ?? "Unknown error occurred.";
                        }
                        catch
                        {
                            remark = "Failed to parse error message.";
                        }
                    }
                    else
                    {
                        status = 9;
                        remark = "";
                    }
                }
                catch (Exception ex)
                {
                    remark = $"Exception: {ex.Message}";
                }


                foreach (var item in Data.ReceiveWMSItemUOM)
                {
                    item.Status = status;
                    item.Remark = remark;


                    Data.ReceiveWMSScaleTracking.Add(new ReceiveWMSScaleTracking
                    {
                        ReceiveTrackingId = Guid.NewGuid().ToString(),
                        ReceiveScaleId = item.ReceiveItemUOMNewId,
                        TrailerId = string.Empty,
                        SentJson = jsonContent,
                        RespondJson = contentData,
                        AuditUserName = item.AuditUserName,
                        AuditDateTime = DateTime.Now,
                        AuditActivity = "I"
                    });
                }
            }

            return Data;
        }

        public async Task<ReceiveWMSItemUOMData> itemUnitOfMeasuresApiUpdate(string url, ReceiveWMSItemUOMData Data, string token, string Username)
        {
            var GetDataApi = await ProcessDataitemUnitOfMeasuresApiUpdate(Data.ReceiveWMSItemUOM);

            foreach (var ValData in GetDataApi)
            {
                var jsonContent = JsonConvert.SerializeObject(ValData);
                string contentData = "";
                string remark = "";
                int status = 10;

                try
                {
                    RestRequest request = new RestRequest();
                    var client = new RestClient(url);
                    request.Method = Method.Put;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", Data.ReceiveWMSItemUOM.FirstOrDefault()?.SiteId ?? string.Empty);
                    request.AddHeader("UserName", Username);
                    request.AddHeader("Authorization", "Bearer " + token);
                    request.AddJsonBody(ValData);

                    var response = await client.ExecuteAsync(request);
                    contentData = response?.Content ?? "";

                    if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                    {
                        try
                        {
                            var json = JObject.Parse(contentData);
                            remark = json["Message"]?.ToString() ?? "Unknown error occurred.";
                        }
                        catch
                        {
                            remark = "Failed to parse error message.";
                        }
                    }
                    else
                    {
                        status = 9;
                        remark = "";
                    }
                }
                catch (Exception ex)
                {
                    remark = $"Exception: {ex.Message}";
                }


                foreach (var item in Data.ReceiveWMSItemUOM)
                {
                    item.Status = status;
                    item.Remark = remark;


                    Data.ReceiveWMSScaleTracking.Add(new ReceiveWMSScaleTracking
                    {
                        ReceiveTrackingId = Guid.NewGuid().ToString(),
                        ReceiveScaleId = item.ReceiveItemUOMNewId,
                        TrailerId = string.Empty,
                        SentJson = jsonContent,
                        RespondJson = contentData,
                        AuditUserName = item.AuditUserName,
                        AuditDateTime = DateTime.Now,
                        AuditActivity = "I"
                    });
                }
            }

            return Data;
        }

        public async Task<ReceiveWMSHeaderDetail> DeletedReceipt(string url, ReceiveWMSHeaderDetail Data, string token, string Username)
        {
            var Cons = await ProcessDataScaleDeletedReceipt(Data.ReceiveWMSDetail.FirstOrDefault());

            var jsonContent = JsonConvert.SerializeObject(Cons);
            string contentData = "";
            string remark = "";

            try
            {
                RestRequest request = new RestRequest();
                var client = new RestClient(url);
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", Data.ReceiveWMSHeader.Warehouse);
                request.AddHeader("UserName", Username);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(Cons);

                var response = await client.ExecuteAsync(request);
                contentData = response?.Content ?? "";

                if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                {
                    try
                    {
                        var json = JObject.Parse(contentData);
                        remark = json["Message"]?.ToString() ?? "Unknown error occurred.";

                        foreach (var tmpVal in Data.ReceiveWMSDetail)
                        {
                            tmpVal.Remarks = remark;
                        }
                    }
                    catch
                    {
                        remark = "Failed to parse error message.";
                        foreach (var tmpVal in Data.ReceiveWMSDetail)
                        {
                            tmpVal.Remarks = remark;
                        }
                    }
                }
                else
                {
                    foreach (var tmpVal in Data.ReceiveWMSDetail)
                    {
                        tmpVal.Status = 5;
                    }


                    remark = "";
                }
            }
            catch (Exception ex)
            { 
                foreach (var tmpVal in Data.ReceiveWMSDetail)
                {
                    tmpVal.Remarks = ex.Message;
                }
            }


            foreach (var tmpVal in Data.ReceiveWMSDetail)
            {
                Data.ReceiveWMSDetailTracking.Add(new ReceiveWMSScaleTracking
                {
                    ReceiveTrackingId = Guid.NewGuid().ToString(),
                    ReceiveScaleId = tmpVal.ReceiveDetailId,
                    SentJson = jsonContent,
                    RespondJson = contentData,
                    AuditUserName = Username,
                    AuditDateTime = DateTime.Now,
                    AuditActivity = "I"
                });
            }


            return Data;
        }

    }
}
