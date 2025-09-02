using PartsCounterAPI.Controllers;
using System.Data.Common;
using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using PartsCounterAPI.Model;

namespace PartsCounterAPI.DataAccess
{
    public class APIRepo
    {
        private readonly ILogger<APIRepo> _logger;
        private readonly IDbConnection _connection;

        public APIRepo(ILogger<APIRepo> logger, IDbConnection connection)
        {
            _logger = logger;
            _connection = connection;
        }

        #region GetPartsCounterDetails
        public async Task<DefaultAPIResponse<SummaryPartsCounterModel>> GetPartsCounterDetails(string wos)
        {
            try
            {
                var query = "sp_getPartsCounterDetails";
                var parameters = new { p_wos = wos };

                var result = await _connection.QueryFirstOrDefaultAsync<SummaryPartsCounterModel>(
                    query,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new DefaultAPIResponse<SummaryPartsCounterModel>
                {
                    Data = result,
                    Message = result != null ? "Data retrieved successfully." : "No data found.",
                    Success = result != null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPartsCounterDetails for WOS: {WOS}", wos);
                throw;
            }
        }
        #endregion
    }
}
