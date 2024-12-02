using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScanDC : ComponentBase
    {
        private string barcodes;
        private string _initial;
        private List<ItemDetails> itemDetails = new List<ItemDetails>();
        private List<string> lotts = new List<string>();
        private string errorMessage;
        private Dictionary<string, int> itemQty = new Dictionary<string, int>();
        private Dictionary<string, string> itemLottable2 = new Dictionary<string, string>();

        List<string> DataItemErr = new List<string>();
        private string noKolis;
        private List<TempLotable> DataLottable = new List<TempLotable>();
        private bool isAlertShown = false;



        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";
        public string token;



        public string Barcode
        {
            get => barcodes;
            set => barcodes = value;
        }

        public string Initial
        {
            get => _initial;
            set => _initial = value;
        }

        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
            StateHasChanged();
        }


        public class TempLotable
        {
            public string itemNo { get; set; } = string.Empty;
            public string Lottable { get; set; } = string.Empty;
        
        }

        private void ClearBarcode()
        {
            Barcode = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");


            var nokolinya = new NokoliModel
            {
                IdSite = Convert.ToInt32(loginService.activeUser.location),
                

            };

            QueryModel<NokoliModel> acong = new QueryModel<NokoliModel>();
            acong = new QueryModel<NokoliModel>();
            acong.Data = new NokoliModel();
            acong.Data = nokolinya;
            


            var result = await PiditiService.GetItemDetailsByBarcodess(acong, token);
            foreach (var item in result.Data)
            {
                noKolis = item.NoKoli.ToString();
            }
        }

		private HashSet<string> processedItemNos = new HashSet<string>();

		

		private async Task RefreshItemDetails()
		{
			processedItemNos.Clear(); 

			if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(Initial))
			{
				if (long.TryParse(Barcode, out long barcodeValue))
				{
                    var barcodescan = new ItemDetailsModel
                    {
                        Barcodes = Barcode,
                        Initial = Initial,

                    };

                    QueryModel<ItemDetailsModel> acong = new QueryModel<ItemDetailsModel>();
                    acong = new QueryModel<ItemDetailsModel>();
                    acong.Data = new ItemDetailsModel();
                    acong.Data = barcodescan;
                    acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                    var result = await PiditiService.GetItemDetailsByBarcode(acong, token);

         
					if (result.isSuccess && result.Data != null && result.Data.Any())
					{
						Barcode = string.Empty;
                        
						foreach (var item in result.Data)
						{

                            TempLotable dataLot = new TempLotable
							{
								itemNo = item.ItemNo,
								Lottable = item.Lottable2
							};


                            if (!DataLottable.Any(dl => dl.itemNo == dataLot.itemNo && dl.Lottable == dataLot.Lottable))
                            {
                                DataLottable.Add(dataLot);
                            }




                            // Kemudian lakukan pengecekan seperti biasa
                            if (!processedItemNos.Contains(item.ItemNo))
                            {
                                if (DataLottable.Any(x => x.itemNo.Equals(item.ItemNo)))
                                {
                                    if (HasLottable(item.ItemNo))
                                    {
                                        itemDetails.Insert(0, new ItemDetails()
                                        {
                                            ItemNo = item.ItemNo,
                                            ItemName = item.ItemName,
                                            Qty = item.Qty,
                                            NoKoli = item.NoKoli,
                                            Lottable2 = "lottablesss" // atau "" tergantung kondisi
                                        });
                                    }
                                    else
                                    {
                                        itemDetails.Insert(0, new ItemDetails()
                                        {
                                            ItemNo = item.ItemNo,
                                            ItemName = item.ItemName,
                                            Qty = item.Qty,
                                            NoKoli = item.NoKoli,
                                            Lottable2 = "" // atau "" tergantung kondisi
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

		private IEnumerable<string> GetUniqueLottables(string itemNo)
        {
            var lottables = itemDetails.Where(item => item.ItemNo == itemNo).Select(item => item.Lottable2 ?? "").ToList();
            if (!lottables.Contains("")) // Gunakan string kosong sebagai representasi untuk 'pilih lottable'
            {
                lottables.Insert(0, ""); // Menambahkan nilai string kosong pada awal daftar
            }
            return lottables.Distinct(); // Pastikan daftar adalah unik
        }

        private List<string> GetdataLotable(string itemNo)
        {
            List<string> val = new List<string>();
            try
            {
                var data = DataLottable.Where(result => result.itemNo == itemNo).ToList();
                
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

       
        private bool HasLottable(string itemNo)
        {

            DataLottable.Any(dl => dl.itemNo == itemNo  && !string.IsNullOrWhiteSpace(dl.Lottable));
            return DataLottable.Any(dl => dl.itemNo == itemNo && dl.Lottable != null && dl.Lottable != "");
        }


        private void SelectData(ChangeEventArgs e, ItemDetails item)
        {
            try
            {
                item.Lottable2 = e.Value.ToString();

                //var value = itemDetails.Where(val => val.ItemNo == item.ItemNo && val.Qty == item.Qty /*&& val.Lottable2 == item.Lottable2*/).FirstOrDefault();
                //if (value != null)
                //{
                //    value.Lottable2 = e.Value.ToString();
                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private void DeleteItem(ItemDetails item)
        {
            if (item != null)
            {
                itemDetails.Remove(item);
            }
        }

        private async Task PrepareAndSubmitData()
        {
            DataItemErr.Clear();

            foreach (var item in itemDetails)
            {
               
                if (HasLottable(item.ItemNo) && item.Lottable2 == "lottablesss")
                {
                    // Jika ada item yang belum memilih lottable yang valid, tampilkan alert dan hentikan proses.
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP ISI LOTTABLE");
                    return; 
                }
            }



            var headerCekData = new CekDataDCChecker
            {
                Initial = Initial
            };

            List<DetailDataDC> detailscheck = new List<DetailDataDC>();

            foreach (var dataval in itemDetails)
            {
                DetailDataDC valitem = new DetailDataDC
                {
                    ItemNo = dataval.ItemNo,
                    Description = dataval.ItemName,
                    Lottable2 = dataval.Lottable2,
                    TotalQty = Convert.ToDecimal(dataval.Qty)
                };

                detailscheck.Add(valitem);
            }

            var datacheck = new CheckHeaderDetailDataDCModel
            {
                HeaderCheck = headerCekData,
                DetailsCheck = detailscheck
            };


            QueryModel<CheckHeaderDetailDataDCModel> acongcheck = new QueryModel<CheckHeaderDetailDataDCModel>();
            acongcheck = new QueryModel<CheckHeaderDetailDataDCModel>();
            acongcheck.Data = new CheckHeaderDetailDataDCModel();
            acongcheck.Data = datacheck;

            acongcheck.locationid = Convert.ToInt32(loginService.activeUser.location);




            var queryModelcheck = acongcheck;
            var result = await PiditiService.CheckItemPicklist(token, queryModelcheck);

            string msg = result.Data.message.ToString();
            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetails.Where(data => data.ItemNo == itemNo).Any() == true)
                    {
                        if (DataItemErr.Where(val => val == itemNo).Any() == false)
                        {
                            DataItemErr.Add(itemNo);
                        }

                    }

                }
            }

            if (msg == "TRUE")
            {

                var header = new HeaderDataDC
                {
                    Initial = Initial,
                    NoKoli = noKolis,
                };

                List<DetailDataDC> details = new List<DetailDataDC>();

                foreach (var dataval in itemDetails)
                {
                    DetailDataDC valitem = new DetailDataDC
                    {
                        ItemNo = dataval.ItemNo,
                        Description = dataval.ItemName,
                        Lottable2 = dataval.Lottable2,
                        TotalQty = Convert.ToDecimal(dataval.Qty)
                    };

                    details.Add(valitem);
                }

                var data = new HeaderDetailDataDCModel
                {
                    Header = header,
                    Details = details
                };

                // Kirim data
                await SubmitData(data);
            StateHasChanged();
        }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", " Gagal, Tedapat Item Yang Tidak Ada di picklist " + msg);
    }

}




        private async Task SubmitData(HeaderDetailDataDCModel data)
        {
            // Mengirim data
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataDCModel> acong = new QueryModel<HeaderDetailDataDCModel>();
            acong = new QueryModel<HeaderDetailDataDCModel>();
            acong.Data = new HeaderDetailDataDCModel();
            acong.Data = data;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);




            var queryModel = acong;
            var result = await PiditiService.InsertHeaderAndDetailDataDC(token, queryModel);



            string msg = result.Data.message.ToString();


            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetails.Where(data => data.ItemNo == itemNo).Any() == true)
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
                await JSRuntime.InvokeVoidAsync("alert", "Berhasil");
                itemDetails.Clear();
                itemQty.Clear();
                itemLottable2.Clear();
                Initial = string.Empty;
                Barcode = string.Empty;




                var nokolinya = new NokoliModel
                {
                    IdSite = Convert.ToInt32(loginService.activeUser.location),


                };

                QueryModel<NokoliModel> kolis = new QueryModel<NokoliModel>();
                kolis = new QueryModel<NokoliModel>();
                kolis.Data = new NokoliModel();
                kolis.Data = nokolinya;



                var noKoliss = await PiditiService.GetItemDetailsByBarcodess(kolis, token);
                foreach (var item in noKoliss.Data)
                {
                    noKolis = item.NoKoli.ToString();
                }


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



    }
}
