using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using System.Xml.Linq;
using ClosedXML.Graphics;
using System.IO;
using ClosedXML.Excel.Drawings;
using DocumentFormat.OpenXml;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PurchaseImportServices;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise
{
    public partial class DetailPO : ComponentBase
    {

        [Parameter]
        public string Id { get; set; }

        public ImportDataPO FileResult = new ImportDataPO();
        public ImportDataPI FileResultPI = new ImportDataPI();

        public List<ImportDetailPO> ReconsiledPO = new List<ImportDetailPO>();

        public List<ImportDetailPO> TmpFileResult = new List<ImportDetailPO>();
        public List<ImportDetailPOGL> TmpFileResult2 = new List<ImportDetailPOGL>();

        public bool showModal = false;
        public bool ststusRecon = true;

        private bool isLoading = false;

        public string Filter { get; set; }
        private string filterValue = string.Empty;
        private int CurrentPage { get; set; } = 1;
        private int PageSize { get; set; } = 5;
        private int TotalPages = 0;
        private bool IsFirstPage => CurrentPage == 1;
        private bool IsLastPage => CurrentPage == TotalPages;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await LoadData();
            reconsiled();
            isLoading = false;
        }

        private async Task LoadData()
        {
            FileResult.ImportDetailPO.Clear();
            FileResultPI.ImportDetailPI.Clear();
            TmpFileResult.Clear();

            FileResult.ImportHeadersPO = new ImportHeaderPO();
            var data = await PurchaseImportServices.GetImportPODetail(Id, loginService.activeUser.token);
            if (data.Data != null)
            {
                FileResult = data.Data;
                TmpFileResult = data.Data.ImportDetailPO;
                TmpFileResult2 = data.Data.ImportDetailPOGL;

                var detailImportPI = await PurchaseImportServices.GetImportPIDetail(data.Data.ImportHeadersPO.IdImportPIHeader.ToString(), loginService.activeUser.token);
                if (detailImportPI.Data != null && detailImportPI.Data.ImportHeadersPI.Status == 1)
                {
                    FileResultPI = detailImportPI.Data;
                }

            }
            TotalPages = (int)Math.Ceiling((double)FileResult.ImportDetailPO.Count() / PageSize);
            TmpFileResult = GetPagedData();
        }

        public bool IsVisible(ImportDetail item)
        {
            if (string.IsNullOrEmpty(Filter))
                return true;

            if (item.IdItem.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            if (item.IdItem.ToString().StartsWith(Filter) || item.IdItem.ToString().StartsWith(Filter))
                return true;

            if (item.ItemName.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            if (item.ItemName.ToString().StartsWith(Filter) || item.ItemName.ToString().StartsWith(Filter))
                return true;

            return false;
        }

        private List<ImportDetailPO> GetPagedData()
        {
            int startIndex = (CurrentPage - 1) * PageSize;
            return FileResult.ImportDetailPO.Skip(startIndex).Take(PageSize).ToList();
        }

        private void ChangePage(int pageNumber)
        {
            CurrentPage = pageNumber;
            TmpFileResult = GetPagedData();
            StateHasChanged();
        }

        private void PreviousPage()
        {
            if (!IsFirstPage)
            {
                CurrentPage--;
                TmpFileResult = GetPagedData();
                StateHasChanged();
            }
        }

        private void NextPage()
        {
            if (!IsLastPage)
            {
                CurrentPage++;
                TmpFileResult = GetPagedData();
                StateHasChanged();
            }
        }

        private async Task GoBack()
        {
            await JSRuntime.InvokeVoidAsync("history.go", -1);
        }

        private void HideModal()
        {
            showModal = false;
        }

        private void reconsiled()
        {
            try
            {
                foreach (var item1 in FileResult.ImportDetailPO)
                {
                    ImportDetailPO datatmp = new ImportDetailPO();
                    var matchingItem = FileResultPI.ImportDetailPI.FirstOrDefault(item2 => item2.IdItem == item1.IdItem && item2.ItemName.Replace(" ", "") == item1.ItemName.Replace(" ", ""));

                    if (item1.IdItem != "SAMPLE")
                    {
                        if (matchingItem != null)
                        {
                            datatmp.IdItem = item1.IdItem;
                            datatmp.ItemName = item1.ItemName;
                            datatmp.Qty = item1.Qty;
                            datatmp.QtyPI = matchingItem.Qty;

                            ReconsiledPO.Add(datatmp);
                        }
                        else
                        {
                            datatmp.IdItem = item1.IdItem;
                            datatmp.ItemName = item1.ItemName;
                            datatmp.Qty = item1.Qty;

                            ReconsiledPO.Add(datatmp);
                        }
                    }
                }


                foreach (var item2 in FileResultPI.ImportDetailPI)
                {
                    ImportDetailPO datatmp2 = new ImportDetailPO();
                    if (item2.IdItem != "SAMPLE")
                    {
                        var matchingItem = FileResult.ImportDetailPO.FirstOrDefault(item1 => item1.IdItem == item2.IdItem && item1.ItemName.Replace(" ", "") == item2.ItemName.Replace(" ", ""));
                        if (matchingItem == null)
                        {
                            datatmp2.IdItem = item2.IdItem;
                            datatmp2.ItemName = item2.ItemName;
                            datatmp2.QtyPI = item2.Qty;
                            ReconsiledPO.Add(datatmp2);
                        }
                    }
                }

                foreach (var checkdata in ReconsiledPO)
                {
                    if (checkdata.Qty != checkdata.QtyPI)
                    {
                        ststusRecon = false;
                    }
                }
            }
            catch (Exception ex) 
            {
                ex.ToString();
            }

        }
    }
}
