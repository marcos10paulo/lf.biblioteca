using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries;
using Lf.Biblioteca.Contract.LocalizacaoContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LocalizacaoController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly ILocalizacaoSaveCommand _saveCommand;
        private readonly ILocalizacaoDeleteCommand _deleteCommand;
        private readonly ILocalizacaoGetQuery _getQuery;
        private readonly ILocalizacaoListQuery _listQuery;
        private readonly ILocalizacaoFilterQuery _filterQuery;

		public LocalizacaoController(
			ITransactionBuilder transactionBuilder,
			ILocalizacaoSaveCommand saveCommand,
			ILocalizacaoDeleteCommand deleteCommand,
			ILocalizacaoGetQuery getQuery,
			ILocalizacaoFilterQuery filterQuery,
			ILocalizacaoListQuery listQuery)
		{
			_transactionBuilder = transactionBuilder;
			_saveCommand = saveCommand;
			_deleteCommand = deleteCommand;
			_getQuery = getQuery;
			_filterQuery = filterQuery;
			_listQuery = listQuery;
		}

		[HttpPost]
        public async Task<IActionResult> Save(LocalizacaoRequest request)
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
        public async Task<IActionResult> Update(LocalizacaoRequest request)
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
