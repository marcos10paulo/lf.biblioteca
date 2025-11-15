using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries;
using Lf.Biblioteca.Contract.CategoriaContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriaController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly ICategoriaSaveCommand _saveCommand;
        private readonly ICategoriaDeleteCommand _deleteCommand;
        private readonly ICategoriaGetQuery _getQuery;
        private readonly ICategoriaListQuery _listQuery;
        private readonly ICategoriaFilterQuery _filterQuery;

		public CategoriaController(
			ITransactionBuilder transactionBuilder,
			ICategoriaSaveCommand saveCommand,
			ICategoriaDeleteCommand deleteCommand,
			ICategoriaGetQuery getQuery,
			ICategoriaFilterQuery filterQuery,
			ICategoriaListQuery listQuery)
		{
			_transactionBuilder = transactionBuilder;
			_saveCommand = saveCommand;
			_deleteCommand = deleteCommand;
			_getQuery = getQuery;
			_filterQuery = filterQuery;
			_listQuery = listQuery;
		}

		[HttpPost]
        public async Task<IActionResult> Create(CategoriaRequest request)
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
        public async Task<IActionResult> Update(CategoriaRequest request)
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

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var result = await _listQuery.Run();
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);

		}

        [HttpGet("filter/{filter}")]
        public async Task<IActionResult> filter(string filter)
        {
            var result = await _filterQuery.Run(filter);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
        }
    }
}
