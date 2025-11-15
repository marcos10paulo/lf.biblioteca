using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Queries;
using Lf.Biblioteca.Contract.EmprestimoContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmprestimoController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly IEmprestimoSaveCommand _saveCommand;
        private readonly IEmprestimoDeleteCommand _deleteCommand;
        private readonly IEmprestimoGetQuery _getQuery;
        private readonly IEmprestimoFilterQuery _filterQuery;

        public EmprestimoController(
            ITransactionBuilder transactionBuilder,
            IEmprestimoSaveCommand saveCommand,
            IEmprestimoDeleteCommand deleteCommand,
            IEmprestimoGetQuery getQuery,
            IEmprestimoFilterQuery filterQuery)
        {
            _transactionBuilder = transactionBuilder;
            _saveCommand = saveCommand;
            _deleteCommand = deleteCommand;
            _getQuery = getQuery;
            _filterQuery = filterQuery;
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmprestimoRequest request)
        {
            using var transaction = _transactionBuilder.OpenTransaction();
            var result = await _saveCommand.Run(request);

            if (result.IsFailure)
            {
                transaction.Rollback();
                return BadRequest(result.Errors);
            }

            transaction.Commit();
            return Ok(result.Value);
        }        

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var transaction = _transactionBuilder.OpenTransaction();
            var result = await _deleteCommand.Run(id);

            if (result.IsFailure)
            {
                transaction.Rollback();
                return BadRequest(result.Errors);
            }

            transaction.Commit();
            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _getQuery.Run(id);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
        }

        [HttpGet("Filter/{filter}")]
        public async Task<IActionResult> Filter(string filter)
        {
            var result = await _filterQuery.Run(filter);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
        }
    }
}
