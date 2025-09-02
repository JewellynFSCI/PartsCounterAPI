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

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new DefaultAPIResponse<dynamic>
            {
                Success = true
            });
        }


        [HttpGet("{wos}")]
        public async Task<IActionResult> PartsCounter([FromRoute] string wos)
        {
            if (string.IsNullOrWhiteSpace(wos))
            {
                return BadRequest(new DefaultAPIResponse<SummaryPartsCounterModel>
                {
                    Success = false,
                    Message = "Parameter 'wos' is required."
                });
            }

            try
            {
                var result = await _repo.GetPartsCounterDetails(wos);
                return Ok(result);
                //return Ok(new DefaultAPIResponse<SummaryPartsCounterModel> {Success = true, Data = result , Message = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving parts counter for WOS: {WOS}", wos);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new DefaultAPIResponse<SummaryPartsCounterModel>
                    {
                        Success = false,
                        Message = "An unexpected error occurred.",
                        Data = null
                    });
            }
        }


        

    }
}
