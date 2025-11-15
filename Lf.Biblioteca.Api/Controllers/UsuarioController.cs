using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Library.Application.Interface.UseCases.UserCases.Queries;
using Lf.Library.Application.Interface.UseCases.UsuarioCases.Commands;
using Lf.Library.Contract.UsuarioContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lf.Biblioteca.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class UsuarioController : ControllerBase
	{
		private readonly ITransactionBuilder _transactionBuilder;
		private readonly IUsuarioSaveCommand _saveCommand;
		private readonly IUsuarioDeleteCommand _deleteCommand;
		private readonly IUsuarioGetQuery _getQuery;
		private readonly IUsuarioFilterQuery _filterQuery;
		private readonly IUsuarioListQuery _listQuery;

		public UsuarioController(
			ITransactionBuilder transactionBuilder,
			IUsuarioSaveCommand saveCommand,
			IUsuarioDeleteCommand deleteCommand,
			IUsuarioGetQuery getQuery,
			IUsuarioFilterQuery filterQuery,
			IUsuarioListQuery listQuery)
		{
			_transactionBuilder = transactionBuilder;
			_saveCommand = saveCommand;
			_deleteCommand = deleteCommand;
			_getQuery = getQuery;
			_filterQuery = filterQuery;
			_listQuery = listQuery;
		}

		[HttpPost]
		public async Task<IActionResult> Create(UsuarioRequest request)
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
		public async Task<IActionResult> Update(UsuarioRequest request)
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

		[HttpGet("List")]
		public async Task<IActionResult> List()
		{
			var result = await _listQuery.Run();
			return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
		}
	}
}
