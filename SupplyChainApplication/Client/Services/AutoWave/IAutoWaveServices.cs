using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.AutoWave;

namespace SupplyChainApplication.Client.Services.AutoWave
{
    public interface IAutoWaveServices
    {
        #region Get

        Task<ResultModel<List<AutoWaveHeader>>> GetAutoWaveHeaderPage(string token, QueryModel<AutoWaveData> data);
        Task<ResultModel<int?>> GetAutoWaveHeaderPageTotal(string token, QueryModel<AutoWaveData> data);
        Task<ResultModel<AutoWaveData>> GetAutoWaveData(string token, QueryModel<AutoWaveData> data);
        Task<ResultModel<AutoWaveData>> GetAutoWaveTROts(string token, QueryModel<AutoWaveData> data);
        Task<ResultModel<List<AutoWaveStatus>>> GetAutoWaveStatus(string token, QueryModel<string> data);
        Task<ResultModel<byte[]>> GetAutoWaveDownload(string token, QueryModel<AutoWaveHeader> data);

        #endregion

        #region Insert

        Task<ResultModel<QueryModel<AutoWaveData>>> InsertAutoWaveData(string token, QueryModel<AutoWaveData> data);

        #endregion

        #region Update

        Task<ResultModel<QueryModel<AutoWaveHeader>>> UpdateAutoWaveHeaderById(string token, QueryModel<AutoWaveHeader> data);

        Task<ResultModel<QueryModel<AutoWaveData>>> UpdateAutoWaveDetailStatus(string token, QueryModel<AutoWaveData> data);

        Task<ResultModel<QueryModel<AutoWaveDetailSplit>>> UpdateAutoWaveDetailSplitQty(string token, QueryModel<AutoWaveDetailSplit> data);

        #endregion

        #region Scale

        Task<ResultModel<QueryModel<AutoWaveData>>> SentScale(string token, QueryModel<AutoWaveData> data);

        Task<ResultModel<List<AutoWaveMasterWave>>> waveMasters(string token, QueryModel<AutoWaveHeader> data);

        #endregion
    }
}
