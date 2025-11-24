using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AntDesign;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class UploadPicklist : ComponentBase
    {
        private decimal waveNumber;
        private List<LoadData> loadedData = new();
        private string message = "";
        private string messageClass = "";
        private bool isLoading = false;
        private string initialDataText;
        private string selectedToSiteId;

        [Inject] private IPiditiService PiditiService { get; set; }
        [Inject] private IJSRuntime JSRuntime { get; set; }

       
       
        public string token;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            await Task.CompletedTask;
        }

        private async Task LoadAndDisplayData()
        {
            isLoading = true;
            message = "";
            messageClass = "";
            loadedData.Clear();

            try
            {
                var locationId = Convert.ToInt32(loginService.activeUser.location);
                var result = await PiditiService.LoadData(token, waveNumber.ToString(), locationId);

                if (result != null && result.Count > 0)
                {
                    // Filter sesuai WaveNumber yang diinput
                    var filtered = result
                        .Where(v => string.Equals(v.WaveNumber?.Trim(), waveNumber.ToString(), StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    // Cek "In Packing" — alert saja, tapi data tetap ditampilkan
                    bool hasInPacking = filtered.Any(v =>
                        string.Equals((v.TRAILING_STS ?? string.Empty).Trim(), "In Packing", StringComparison.OrdinalIgnoreCase));

                    loadedData.AddRange(filtered);

                    if (hasInPacking)
                    {
                        message = "Picking Sedang Berlangsung";
                        messageClass = "alert alert-warning";
                        await JSRuntime.InvokeVoidAsync("alert", "Picking Sedang Berlangsung");
                    }
                }
                else
                {
                    message = "Data tidak ditemukan untuk wave tersebut.";
                    messageClass = "alert alert-info";
                }
            }
            catch (Exception ex)
            {
                message = $"Terjadi kesalahan saat memuat data: {ex.Message}";
                messageClass = "alert alert-danger";
            }
            finally
            {
                isLoading = false;
            }
        }
        private static bool IsAllDigits(string s)
        {
            return !string.IsNullOrWhiteSpace(s) && s.All(char.IsDigit);
        }

        private async Task InsertData()
        {
            isLoading = true;
            message = "";
            messageClass = "alert alert-info";

            try
            {
                if (loadedData == null || !loadedData.Any())
                {
                    message = "No data loaded to process.";
                    messageClass = "alert alert-danger";
                    return;
                }

                if (string.IsNullOrWhiteSpace(selectedToSiteId))
                {
                    message = "Pilih site terlebih dahulu.";
                    messageClass = "alert alert-warning";
                    return;
                }

                // Filter data berdasarkan selectedToSiteId sebelum proses insert
                var filteredData = loadedData.Where(x => x.ToSiteId == selectedToSiteId).ToList();

                if (!filteredData.Any())
                {
                    message = "No data matches the selected site to process.";
                    messageClass = "alert alert-warning";
                    return;
                }


                // Header
                var firstItem = filteredData.First();
                var header = new GetNewHeaderPicklist
                {
                    Initial = "",
                    ToSiteId = IsAllDigits(firstItem.ToSiteId)
                ? Convert.ToInt32(firstItem.ToSiteId)
                : 99
                };


                // Details
                var details = filteredData.Select(item => new DetailPicklist
                {
                    InternalShipmentLineNumber = SafeToInt(item.InternalShipmentLineNumber),
                    InternalShipmentNumber = SafeToInt(item.InternalShipmentNumber),
                    ShipmentId = item.ShipmentId,
                    TypeTr = item.TypeTr,
                    WaveNumber = SafeToInt(item.WaveNumber),
                    ToSiteName = item.ToSiteName,
                    ItemNo = item.Item,
                    Description = (item.Description ?? string.Empty).Replace("\"", ""),
                    TotalQty = SafeToDecimal(item.TotalQty),
                    Lottable2 = item.Lottable2,
                    UOM = item.Uom,
                    Weight = SafeToDecimal(item.Weight),
                    Comment = item.Comment,
                    LineNumber = SafeToLong((item.LineNumber ?? string.Empty).Replace(".00000", ""))
                }).ToList();

                var model = new HeaderDetailPicklistModel
                {
                    Header = header,
                    Details = details
                };

                var acong = new QueryModel<HeaderDetailPicklistModel>
                {
                    Data = model,
                    userEmail = loginService.activeUser.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.InsertHeaderAndDetailPicklist(token, acong);

                // Ambil pesan dari Data.message (bukan result.message)
                var msg = result?.Data?.message ?? "Tidak ada pesan.";

                await JSRuntime.InvokeVoidAsync("alert", msg);

                if (!result.isSuccess)
                {
                    message = msg;
                    messageClass = "alert alert-danger";
                }
                else
                {
                    message = msg;
                    messageClass = "alert alert-success";
                    loadedData.Clear();
                }
            }
            catch (Exception ex)
            {
                message = $"Terjadi kesalahan saat insert: {ex.Message}";
                messageClass = "alert alert-danger";
            }
            finally
            {
                isLoading = false;
            }
        }

        // Helper konversi aman
        private static int SafeToInt(string s)
        {
            if (int.TryParse((s ?? "").Trim(), out var v)) return v;
            return 0;
        }

        private static long SafeToLong(string s)
        {
            if (long.TryParse((s ?? "").Trim(), out var v)) return v;
            return 0L;
        }

        private static decimal SafeToDecimal(string s)
        {
            if (decimal.TryParse((s ?? "").Trim(), out var v)) return v;
            return 0m;
        }
    }
}
