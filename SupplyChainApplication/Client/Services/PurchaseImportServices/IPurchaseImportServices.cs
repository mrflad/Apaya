using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Services.PurchaseImportServices
{
    public interface IPurchaseImportServices
    {
        Task<ResultModel<List<ImportDetail>>> CheckDataCSV(IBrowserFile File);
        Task<ResultModel<QueryModel<ImportData>>> InsImport(QueryModel<ImportData> File, string Token);
        Task<ResultModel<QueryModel<ImportDataPI>>> InsImportPI(QueryModel<ImportDataPI> File, string Token);
        Task<ResultModel<QueryModel<ImportDownPayment>>> InsertImportDP(QueryModel<ImportDownPayment> File, string Token);
        Task<ResultModel<QueryModel<ImportDataCustomClearance>>> InsertImportCustomClearance(QueryModel<ImportDataCustomClearance> File, string Token);
        Task<ResultModel<QueryModel<ImportBalance>>> InsertImportBalance(QueryModel<ImportBalance> File, string Token);
        Task<ResultModel<QueryModel<ImportDataSupplierSignature>>> InsertSupplierSignature(QueryModel<ImportDataSupplierSignature> File, string Token);
        Task<ResultModel<QueryModel<ImportDataUserSignature>>> InsertUserSignature(QueryModel<ImportDataUserSignature> File, string Token);
        Task<ResultModel<QueryModel<ImportDataPO>>> InsImportPO(QueryModel<ImportDataPO> File, string Token);
        Task<ResultModel<List<ImportHeader>>> GetImportHeader(string status, string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportTotalRow(string status, string Token, string Filter);
        Task<ResultModel<int?>> GetImportPITotalRow(string status, string Token, string Filter);
        Task<ResultModel<int?>> GetImportPOTotalRow(string status, string Token, string Filter);
        Task<ResultModel<List<ImportDataProgress>>> GetImportProgress(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportProgressTotalRow(string Token, string Filter);
        Task<ResultModel<List<ImportMaster>>> GetImportMasterCustomClearance(string Token);
        Task<ResultModel<ImportData>> GetImportDetail(string id, string Token);
        Task<ResultModel<ImportData>> GetImportDetailByIdCode(string id, string Token);
        Task<ResultModel<QueryModel<ImportHeader>>> EditImportHeaderStatus(QueryModel<ImportHeader> data, string Token);
        Task<ResultModel<QueryModel<ImportDownPayment>>> EditImportHeaderStatusDP(QueryModel<ImportDownPayment> data, string Token);
        Task<ResultModel<QueryModel<ImportCustomClearance>>> EditImportHeaderStatusCustomClearance(QueryModel<ImportCustomClearance> data, string Token);
        Task<ResultModel<QueryModel<ImportBalance>>> EditImportHeaderStatusBalanace(QueryModel<ImportBalance> data, string Token);
        Task<ResultModel<QueryModel<ImportHeader>>> EditImportHeaderFinanceDate(QueryModel<ImportHeader> data, string Token);
        Task<ResultModel<QueryModel<ImportHeader>>> EditImportHeaderPayment(QueryModel<ImportHeader> data, string Token);
        Task<ResultModel<QueryModel<ImportHeader>>> EditImportHeaderETDETA(QueryModel<ImportHeader> data, string Token);
        Task<ResultModel<decimal>> GetItemCubage(string id, string Token);
        Task<ResultModel<List<ImportTracking>>> GetImportTracking(string id, string Token);
        Task<ResultModel<ImportDashboard>>GetImportDashboard(string Token);
        Task<ResultModel<byte[]>> QuotationNonCeramic(string id, string Token);
        Task<ResultModel<byte[]>> QuotationCeramic(string id, string Token);
        Task<ResultModel<QueryModel<ImportData>>> EditQtyRevise(QueryModel<ImportData> data, string Token);
        Task<ResultModel<List<ImportHeaderPI>>>GetImportPIHeader(string id, string Token, string PageNumber, string Filter);
        Task<ResultModel<List<ImportHeaderPI>>> GetImportOutstandingBalance(string Token, string Type, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportOutstandingBalanceTotalRow(string Type, string Token, string Filter);
        Task<ResultModel<List<ImportHeaderPI>>> GetImportOutstandingClearance(string Token,string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportOutstandingClearanceTotalRow(string Token, string Filter);
        Task<ResultModel<List<ImportHeaderPI>>> GetImportOutstandingDownPayment(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportOutstandingDownPaymentTotalRow(string Token, string Filter);
        Task<ResultModel<ImportDownPayment>> GetImportTotalDP(string id, string Token);
        Task<ResultModel<ImportDataPI>> GetImportDetailPIByIdCode(string id, string Token);
        Task<ResultModel<List<ImportHeaderPO>>> GetImportPOHeader(string id, string Token, string PageNumber, string Filter);
        Task<ResultModel<ImportDataPI>> GetImportPIDetail(string id, string Token);
        Task<ResultModel<ImportDataPO>> GetImportPODetail(string id, string Token);
        Task<ResultModel<List<ImportTracking>>> GetImportTrackingPI(string id, string Token);
        Task<ResultModel<List<ImportTracking>>> GetImportTrackingPO(string id, string Token);
        Task<ResultModel<List<ImportTracking>>> GetImportTrackingDP(string id, string Token);
        Task<ResultModel<List<ImportTracking>>> GetImportTrackingBalance(string id, string Token);
        Task<ResultModel<List<ImportTracking>>> GetImportTrackingClearance(string id, string Token);
        Task<ResultModel<QueryModel<ImportHeaderPI>>> EditImportHeaderStatusPI(QueryModel<ImportHeaderPI> data, string Token);
        Task<ResultModel<QueryModel<ImportHeaderPO>>> EditImportHeaderStatusPO(QueryModel<ImportHeaderPO> data, string Token);
        Task<ResultModel<List<ImportHeaderPI>>> GetImportPIHeaderStatus(string id, string Token);
        Task<ResultModel<List<ImportHeaderPO>>> GetImportPOHeaderStatus(string id, string Token);
        Task<ResultModel<List<ImportDownPayment>>> GetImportDP(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportDPTotalRow(string Token, string Filter);
        Task<ResultModel<List<ImportCustomClearance>>> GetImportClearanceHeader(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportClearanceHeaderTotalRow(string Token, string Filter);
        Task<ResultModel<ImportDataCustomClearance>> GetImportClearanceDetail(string Token, string id);
        Task<ResultModel<List<ImportBalance>>> GetImportBalance(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetImportBalanceTotalRow(string Token, string Filter);
        Task<ResultModel<List<StreamData>>> GetImportFile(string FileName, string Token);
        Task<ResultModel<List<StreamData>>> GetImportPIFile(string FileName, string Token);
        Task<ResultModel<List<StreamData>>> GetImportPOFile(string FileName, string Token);
        Task<ResultModel<StreamData>> GetImportFileById(string IdFile   , string Token);
        Task<ResultModel<StreamData>> GetImportFilePIById(string IdFile, string Token);
        Task<ResultModel<StreamData>> GetImportFilePOById(string IdFile, string Token);
        Task<ResultModel<StreamData>> GetImportFilePIById(string IdFile, string IdVendor, string IdHeader, string Token);
        Task<ResultModel<List<ImportDataSupplierSignature>>> GetVendorSignature(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetVendorSignatureTotalRow(string Token, string Filter);
        Task<ResultModel<List<ImportDataUserSignature>>> GetUserSignature(string Token, string PageNumber, string Filter);
        Task<ResultModel<int?>> GetUserSignatureTotalRow(string Token, string Filter);
        Task<ResultModel<List<ImportDataSupplierSignature>>> GetVendorSignatureById(string IdVendor, string Token);
        Task<ResultModel<QueryModel<ImportDataSupplierSignature>>> EditMasterVendorSignature(QueryModel<ImportDataSupplierSignature> data, string Token);
        Task<ResultModel<QueryModel<ImportDataUserSignature>>> EditMasterUserSignature(QueryModel<ImportDataUserSignature> data, string Token);
        Task<ResultModel<byte[]>> GetImportUploadPO(string id, string Token);
        Task<ResultModel<byte[]>> GetImportProgressExport(string Token, string idCategory);

    }
}
