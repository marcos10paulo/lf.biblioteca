using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries;
using Lf.Biblioteca.Contract.AutorContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AutorController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly IAutorSaveCommand _saveCommand;
        private readonly IAutorDeleteCommand _deleteCommand;
        private readonly IAutorGetQuery _getQuery;
        private readonly IAutorFilterQuery _filterQuery;
        private readonly IAutorListQuery _listQuery;

		public AutorController(
			ITransactionBuilder transactionBuilder,
			IAutorSaveCommand saveCommand,
			IAutorDeleteCommand deleteCommand,
			IAutorGetQuery getQuery,
			IAutorFilterQuery filterQuery,
			IAutorListQuery listQuery)
		{
			_transactionBuilder = transactionBuilder;
			_saveCommand = saveCommand;
			_deleteCommand = deleteCommand;
			_getQuery = getQuery;
			_filterQuery = filterQuery;
			_listQuery = listQuery;
		}

		[HttpPost]
        public async Task<IActionResult> Create(AutorRequest request)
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

        [HttpPut]
        public async Task<IActionResult> Update(AutorRequest request)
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

        [HttpGet("List")]
        public async Task<IActionResult> List()
        {
            var result = await _listQuery.Run();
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
