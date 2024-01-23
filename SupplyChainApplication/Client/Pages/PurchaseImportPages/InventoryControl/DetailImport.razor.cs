using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using System.Globalization;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.InventoryControl
{
    public partial class DetailImport : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        [Parameter]
        public string Priv { get; set; }

        public ImportData FileResult = new ImportData();

        public List<ImportDetail> TmpFileResult = new List<ImportDetail>();
        List<ImportDetail> DataEdit = new List<ImportDetail>();
        
        private string ItemNo;
        private string ItemName;
        private decimal CurrQty;
        private decimal EditQty;
        private int EditId;
        private string alertMessage;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool isLoading = false;
        public string Filter { get; set; }
        private int CurrentPage { get; set; } = 1;
        private int PageSize { get; set; } = 5;
        private int TotalPages = 0;
        private bool IsFirstPage => CurrentPage == 1;
        private bool IsLastPage => CurrentPage == TotalPages;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await LoadData();
            isLoading = false;
        }



        private async Task LoadData()
        {

            FileResult.ImportDetail.Clear();
            TmpFileResult.Clear();

            FileResult.ImportHeaders = new ImportHeader();
            var data = await PurchaseImportServices.GetImportDetail(Id, loginService.activeUser.token);
            if (data.Data != null)
            {
                FileResult = data.Data;
                TmpFileResult = data.Data.ImportDetail;
            }
            TotalPages = (int)Math.Ceiling((double)TmpFileResult.Count() / PageSize);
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

        private List<ImportDetail> GetPagedData()
        {
            int startIndex = (CurrentPage - 1) * PageSize;
            return FileResult.ImportDetail.Skip(startIndex).Take(PageSize).ToList();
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

        private  void EditQtyData(string idItem)
        {
            EditQty = 0;

            var index = TmpFileResult.FindIndex(detail => detail.IdItem == idItem);
            if (index >= 0)
            {
                var detail = TmpFileResult[index];
                ItemNo = detail.IdItem;
                ItemName = detail.ItemName;
                CurrQty = detail.QtyPO;
                EditId = detail.Id;

                StateHasChanged();
            }
        }

        private void EditProcess()
        {
            ImportDetail Edit = new ImportDetail();
            try
            {

                if (EditId != 0 && EditQty != 0)
                {
                    Edit.Id = EditId;
                    Edit.IdItem = ItemNo;
                    Edit.ItemName = ItemName;
                    Edit.QtyPO = CurrQty;
                    Edit.QtyRevise = EditQty;

                    DataEdit.Add(Edit);

                    TmpFileResult.ForEach(item =>
                    {
                        if (item.Id == EditId)
                        {
                            item.QtyRevise = Convert.ToInt32(EditQty);
                        }
                    });
                }
            }
            catch (Exception ex) 
            {
                ex.Message.ToString();
                throw;
            }
            StateHasChanged();
        }

        private void Save()
        {
           
            if (DataEdit.Count != 0)
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "No Data..!";
            }
            StateHasChanged();
      
        }

        private async Task SaveRevise(string Remark)
        {
            isLoading = true;
            QueryModel<ImportData> Revise = new QueryModel<ImportData>();
            Revise.Data = new ImportData();

            try
            {
                if (DataEdit.Count != 0)
                {
                    Revise.Data.ImportDetail = DataEdit;
                    Revise.Data.ImportHeaders.Id = Convert.ToInt32(Id);
                    Revise.Data.ImportHeaders.Remark = Remark;
                    Revise.userEmail = loginService.activeUser.userName;
                    var result = await PurchaseImportServices.EditQtyRevise(Revise, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/OutstandingMerchandise");
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage.ToString();
                    }
                   
                    StateHasChanged();

                }
                else
                {
                    alertMessage = "No Data..!";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
            isLoading = false;
        }
        private async Task HandleUserChoiceAsync(bool choice, string Remark)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                await SaveRevise(Remark);
            }

            isModalVisible = false;

            StateHasChanged();

        }


    }
}
