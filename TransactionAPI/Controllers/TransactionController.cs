using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using TransactionAPI.Helper;
using TransactionAPI.Helpers;
using TransactionAPI.Model;
using TransactionAPI.Services;

namespace TransactionAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("submittrxmessage")]
        public IActionResult SubmitTrxMessage([FromBody] TransactionReq request)
        {
            try
            {


                LogHelper.LogRequest("/api/submittrxmessage", request);


                var result = _transactionService.ProcessTransaction(request);
                LogHelper.LogResponse("/api/submittrxmessage", result);


                return Ok(result);
            }
            catch (Exception ex)
            {
                LogHelper.LogError("/api/submittrxmessage", ex.Message);
                return StatusCode(500, new TransactionRes
                {
                    result = 0,
                    resultMessage = "Unexpected exception occured : " + ex.Message
                });
            }
        }

       
    }

}
