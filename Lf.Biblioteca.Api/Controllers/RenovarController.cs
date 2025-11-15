using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Biblioteca.Contract.RenovacaoContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RenovarController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly IRenovarCommand _renovarCommand;

        public RenovarController(
            ITransactionBuilder transactionBuilder,
            IRenovarCommand renovarCommand)
        {
            _transactionBuilder = transactionBuilder;
            _renovarCommand = renovarCommand;
        }

        [HttpPost]
        public async Task<IActionResult> Save(RenovacaoRequest request)
        {
            using var transaction = _transactionBuilder.OpenTransaction();
            var result = await _renovarCommand.Run(request);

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
