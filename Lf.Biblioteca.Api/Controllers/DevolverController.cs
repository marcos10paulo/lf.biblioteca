using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Contract.DevolverContracts;
using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DevolverController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly IDevolverCommand _devolverCommand;

        public DevolverController(
            ITransactionBuilder transactionBuilder,
			IDevolverCommand devolverCommand)
        {
            _transactionBuilder = transactionBuilder;
			_devolverCommand = devolverCommand;
        }

        [HttpPost]
        public async Task<IActionResult> Save(DevolverRequest request)
        {
            using var transaction = _transactionBuilder.OpenTransaction();
            var result = await _devolverCommand.Run(request);

            if (result.IsFailure)
            {
                transaction.Rollback();
                return BadRequest(result.Errors);
            }

            transaction.Commit();
            return Ok(result.Value);
        }
    }
}
