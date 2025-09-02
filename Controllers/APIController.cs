using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using PartsCounterAPI.DataAccess;
using PartsCounterAPI.Model;

namespace PartsCounterAPI.Controllers
{
    [ApiController]
    [Route("api/partscounter")]
    public class APIController : ControllerBase
    {
        private readonly ILogger<APIController> _logger;
        private readonly IDbConnection _connection;
        private readonly APIRepo _repo;


        public APIController(ILogger<APIController> logger, IDbConnection connection, APIRepo repo)
        {
            _logger = logger;
            _connection = connection;
            _repo = repo;
        }

        [HttpGet("ngm")]
        public async Task<IActionResult> Get()
        {
            return Ok(new DefaultAPIResponse<dynamic>
            {
                Success = true
            });
        }


        [HttpGet("ngm/{wos}")]
        [ProducesResponseType(typeof(DefaultAPIResponse<SummaryPartsCounterModel>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> PartsCounter(string wos)
        {
            try
            {
                var result = await _repo.GetPartsCounterDetails(wos);
                //return Ok(result);
                return Ok(new DefaultAPIResponse<SummaryPartsCounterModel> {Success = true, Data = result , Message = null });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new DefaultAPIResponse<SummaryPartsCounterModel> { Message = ex.Message });
            }
        }
    }
}
