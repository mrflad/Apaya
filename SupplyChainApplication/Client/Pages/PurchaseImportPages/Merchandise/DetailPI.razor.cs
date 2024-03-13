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


namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise
{
    public partial class DetailPI : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        public ImportDataPI FileResult = new ImportDataPI();
        public ImportData ImportDetailResult = new ImportData();

        public List<ImportDetailPI> DataReconsiled = new List<ImportDetailPI>();

        public List<ImportDetailPI> TmpFileResult = new List<ImportDetailPI>();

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
            FileResult.ImportDetailPI.Clear();
            ImportDetailResult.ImportDetail.Clear();
            TmpFileResult.Clear();

            FileResult.ImportHeadersPI = new ImportHeaderPI();
            var data = await PurchaseImportServices.GetImportPIDetail(Id, loginService.activeUser.token);
            if (data.Data != null)
            {
                FileResult = data.Data;
                TmpFileResult = data.Data.ImportDetailPI;

                var detailImport = await PurchaseImportServices.GetImportDetail(data.Data.ImportHeadersPI.IdImportHeader.ToString(), loginService.activeUser.token);
                if (detailImport.Data != null)
                {
                    ImportDetailResult = detailImport.Data;
                }
            }
            TotalPages = (int)Math.Ceiling((double)FileResult.ImportDetailPI.Count() / PageSize);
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

        private List<ImportDetailPI> GetPagedData()
        {
            int startIndex = (CurrentPage - 1) * PageSize;
            return FileResult.ImportDetailPI.Skip(startIndex).Take(PageSize).ToList();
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
            foreach (var item1 in FileResult.ImportDetailPI)
            {
                ImportDetailPI datatmp = new ImportDetailPI();
                var matchingItem = ImportDetailResult.ImportDetail.FirstOrDefault(item2 => item2.IdItem == item1.IdItem && item2.ItemName.Replace(" ", "") == item1.ItemName.Replace(" ", ""));
                if (item1.IdItem != "SAMPLE")
                {
                    if (matchingItem != null)
                    {
                        datatmp.IdItem = item1.IdItem;
                        datatmp.ItemName = item1.ItemName;

                        if (matchingItem.QtyRevise == 0)
                        {
                            datatmp.Qty = item1.Qty;
                            datatmp.QtyIC = matchingItem.QtyPO;
                        }
                        else if (matchingItem.QtyRevise != 0 && ImportDetailResult.ImportHeaders.Status == 6)
                        {
                            datatmp.Qty = item1.Qty;
                            datatmp.QtyIC = matchingItem.QtyPO;
                        }
                        else if (matchingItem.QtyRevise != 0 && ImportDetailResult.ImportHeaders.Status == 12)
                        {
                            datatmp.Qty = item1.Qty;
                            datatmp.QtyIC = matchingItem.QtyRevise;
                        }

                        DataReconsiled.Add(datatmp);
                    }
                    else
                    {
                        datatmp.IdItem = item1.IdItem;
                        datatmp.ItemName = item1.ItemName;
                        datatmp.Qty = item1.Qty;

                        DataReconsiled.Add(datatmp);
                    }
                }


            }
           
            foreach (var item2 in ImportDetailResult.ImportDetail)
            {
                if (item2.IdItem != "SAMPLE")
                {
                    ImportDetailPI datatmp2 = new ImportDetailPI();
                    var matchingItem = FileResult.ImportDetailPI.FirstOrDefault(item1 => item1.IdItem == item2.IdItem && item1.ItemName.Replace(" ","") == item2.ItemName.Replace(" ", ""));
                    if (matchingItem == null)
                    {
                        datatmp2.IdItem = item2.IdItem;
                        datatmp2.ItemName = item2.ItemName;
                        datatmp2.QtyIC = item2.QtyPO;
                        DataReconsiled.Add(datatmp2);
                    }
                }
            }

            foreach (var checkdata in DataReconsiled)
            {
                if (checkdata.Qty != checkdata.QtyIC)
                {
                    ststusRecon = false;
                }
            }

        }

    }
}
