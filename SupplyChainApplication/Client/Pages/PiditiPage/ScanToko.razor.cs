using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using static SupplyChainApplication.Client.Pages.PiditiPage.ScanDC;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScanToko : ComponentBase
    {
        private string _nokoli;
        private string barcodes;
        private DateTime? tanggalPilihan = null;


        List<string> DataItemErr = new List<string>();
        public string token;
        private bool areItemsExpanded = true;
        private string lott;
        private bool isAlertShowns = false;
        private List<TempLotables> DataLottables = new List<TempLotables>();


        public string NoKoli
        {
            get => _nokoli;
            set => _nokoli = value;
        }
        public string Barcode
        {
            get => barcodes;
            set => barcodes = value;
        }

        public class TempLotables
        {
            public string itemNo { get; set; } = string.Empty;
            public string Lottable { get; set; } = string.Empty;

        }
        private string errorMessage;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";

        private Dictionary<string, int> itemQty = new Dictionary<string, int>();


        private List<ItemDetailsToko> itemDetailssss = new List<ItemDetailsToko>();

        private List<NoKoliData> getDataByNoKoli = new List<NoKoliData>();
        public IEnumerable<IGrouping<string, NoKoliData>> groupedFileResults;


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");


        }


        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
        }
        private async Task HandleInputNoKoli(ChangeEventArgs e)
        {
            NoKoli = e.Value.ToString();
            await RefreshNoKoli();
        }

        private void ClearBarcode()
        {
            Barcode = string.Empty;
        }

        private void DeleteItem(ItemDetailsToko item)
        {
            if (item != null)
            {
                itemDetailssss.Remove(item);
            }
        }

        private HashSet<string> processedItemNos = new HashSet<string>();



        private async Task RefreshItemDetails()
        {
            processedItemNos.Clear();

            if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(NoKoli))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {

                    var barcodescan = new ItemDetailsTokoModel
                    {
                        Barcodes = Barcode,
                        NoKoli = NoKoli,

                    };

                    QueryModel<ItemDetailsTokoModel> acong = new QueryModel<ItemDetailsTokoModel>();
                    acong = new QueryModel<ItemDetailsTokoModel>();
                    acong.Data = new ItemDetailsTokoModel();
                    acong.Data = barcodescan;
                    acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                    var result = await PiditiService.GetItemDetailsToko(acong, token);




                   
                    if (result.isSuccess && result.Data != null && result.Data.Any())
                    {
                        Barcode = string.Empty;
                        foreach (var item in result.Data)
                        {

                            TempLotables dataLot = new TempLotables
                            {
                                itemNo = item.ItemNo,
                                Lottable = item.Lottable2
                            };


                            if (!DataLottables.Any(dl => dl.itemNo == dataLot.itemNo && dl.Lottable == dataLot.Lottable))
                            {
                                DataLottables.Add(dataLot);
                            }


                            if (!processedItemNos.Contains(item.ItemNo))
                            {
                                if (DataLottables.Any(x => x.itemNo.Equals(item.ItemNo)))
                                {
                                    if (HasLottabless(item.ItemNo))
                                    {
                                        itemDetailssss.Insert(0, new ItemDetailsToko()
                                        {
                                            ItemNo = item.ItemNo,
                                            Description = item.Description,
                                            Qty = item.Qty,
                                            NoKoli = item.NoKoli,
                                            Initial = item.Initial,
                                            Lottable2 = "lottablesss"
                                        });
                                    }
                                    else
                                    {
                                        itemDetailssss.Insert(0, new ItemDetailsToko()
                                        {
                                            ItemNo = item.ItemNo,
                                            Description = item.Description,
                                            Qty = item.Qty,
                                            NoKoli = item.NoKoli,
                                            Initial = item.Initial,
                                            Lottable2 = ""
                                        });
                                    }
                                  

                                }
                                //if (HasLottable(item.ItemNo))
                                //{

                                //    item.Lottable2 = "lottablesss";
                                //}

                                //itemDetails.Add(item);
                                processedItemNos.Add(item.ItemNo);
                            }
                        }
                       
                      
                        
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                        
                    }
                }
                else
                {
                    errorMessage = "Barcode tidak valid.";
                    
                }
            }
            else
            {
                errorMessage = "Barcode atau Initial tidak valid.";
                
            }
            StateHasChanged();
        }
        private List<string> GetdataLotabless(string itemNo)
        {
            List<string> val = new List<string>();
            try
            {
                var data = DataLottables.Where(result => result.itemNo == itemNo).ToList();

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        val.Add(item.Lottable);
                    }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return val;
        }


        private bool HasLottabless(string itemNo)
        {
            DataLottables.Any(dl => dl.itemNo == itemNo && !string.IsNullOrWhiteSpace(dl.Lottable));
            return DataLottables.Any(dl => dl.itemNo == itemNo && dl.Lottable != null && dl.Lottable != "");
        }


        private void SelectDatass(ChangeEventArgs e, ItemDetailsToko item)
        {
            item.Lottable2 = e.Value.ToString();

        }

        private async Task RefreshNoKoli()
        {
            
            if (!string.IsNullOrWhiteSpace(NoKoli))
            {

                var barcodescankoli = new NoKoliDataModel
                {
                    NoKoli = NoKoli

                };

                QueryModel<NoKoliDataModel> acong = new QueryModel<NoKoliDataModel>();
                acong = new QueryModel<NoKoliDataModel>();
                acong.Data = new NoKoliDataModel();
                acong.Data = barcodescankoli;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                var result = await PiditiService.GetDataByNoKoli(acong, token);
                if (result.isSuccess && result.Data != null)
                {
                    
                    var groupedData = result.Data
                        .GroupBy(x => new { x.ItemNo, x.Lottable2 })
                        .Select(g => new NoKoliData
                        {
                            ItemNo = g.Key.ItemNo,
                            Lottable2 = g.Key.Lottable2,
                            Description = g.First().Description, 
                            UOM = g.First().UOM, 
                            Comment = String.Join(", ", g.Select(x => x.Comment).Distinct()), 
                        }).ToList();

                    getDataByNoKoli.AddRange(groupedData);
                   
                    errorMessage = string.Empty;
                }
                else
                {
                    errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                    getDataByNoKoli.Clear();

                }
            }
            else
            {
                errorMessage = "No Koli tidak valid.";
                getDataByNoKoli.Clear();


            }
            StateHasChanged();
        }





        private async Task PrepareAndSubmitData()
        {
            foreach (var item in itemDetailssss)
            {

                if (HasLottabless(item.ItemNo) && item.Lottable2 == "lottablesss")
                {
                    // Jika ada item yang belum memilih lottable yang valid, tampilkan alert dan hentikan proses.
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP ISI LOTTABLE");
                    return;
                }
            }

            var header = new InsertHeaderDataToko
            {
                NoKoli = NoKoli,
                ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                Initial = itemDetailssss.FirstOrDefault()?.Initial


            };



            //var details = itemDetails.Select(item => new DetailDataDC
            //{
            //    ItemNo = item.ItemNo,
            //    Description = item.ItemName,
            //    //Lottable2 = itemLottable2.ContainsKey(item.ItemNo) ? itemLottable2[item.ItemNo] : string.Empty,
            //    //TotalQty = itemQty.ContainsKey(item.ItemNo) ? decimal.Parse(itemQty[item.ItemNo].ToString()) : 0
            //}).ToList();


            List<InsertDetailDataTokoItem> details = new List<InsertDetailDataTokoItem>();

            foreach (var item in itemDetailssss)
            {
                InsertDetailDataTokoItem detailItem = new InsertDetailDataTokoItem
                {
                    ItemNo = item.ItemNo,
                    Description = item.Description,
                    Lottable2 = item.Lottable2,
                    TotalQty = Convert.ToDecimal(item.Qty),
                    TanggalKadaluarsa = item.TanggalPilihan

                };

                details.Add(detailItem);
            }



            var data = new HeaderDetailDataTokoModelInsert
            {
                HeaderToko = header,
                DetailDataToko = details
            };

            await SubmitData(data);
            StateHasChanged();
        }

        private async Task SubmitData(HeaderDetailDataTokoModelInsert data)
        {
            // Mengirim data
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataTokoModelInsert> acong = new QueryModel<HeaderDetailDataTokoModelInsert>();
            acong = new QueryModel<HeaderDetailDataTokoModelInsert>();
            acong.Data = new HeaderDetailDataTokoModelInsert();
            acong.Data = data;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var queryModel = acong;
            var result = await PiditiService.InsertHeaderAndDetailDataToko(token, queryModel);
            string msg = result.Data.message.ToString();


            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetailssss.Where(data => data.ItemNo == itemNo).Any() == true)
                    {
                        if (DataItemErr.Where(val => val == itemNo).Any() == false)
                        {
                            DataItemErr.Add(itemNo);
                        }

                    }

                }
            }

            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                itemDetailssss.Clear();
                getDataByNoKoli.Clear();
                itemQty.Clear();
                //itemLottable2.Clear();

                NoKoli = string.Empty;
                Barcode = string.Empty;
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg + " Melebihi QTY Atau Lottable Tidak Sesuai ");
            }





            // Menampilkan pesan
            //await JSRuntime.InvokeVoidAsync("alert", msg);

            //if (msg.Contains("BERHASIL"))
            //{
            //    // Jika sukses, bersihkan data dan reset variabel
            //    itemDetails.Clear();
            //    itemQty.Clear();
            //    itemLottable2.Clear();
            //    Initial = string.Empty;
            //    Barcode = string.Empty;
            //}


            StateHasChanged();
        }
        private void ToggleAllItems()
        {
            areItemsExpanded = !areItemsExpanded;
            StateHasChanged();
        }



    }
}
