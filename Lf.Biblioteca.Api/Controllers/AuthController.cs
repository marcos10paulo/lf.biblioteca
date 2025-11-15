using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Library.Application.Interface.UseCases.AuthCases;
using Lf.Library.Contract.AuthContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lf.Biblioteca.Api.Controllers
{

	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly ITransactionBuilder _transactionBuilder;
		private readonly IAuthCommand _authCommand;
		private readonly ILogoutCommand _logoutCommand;
		private readonly IRefreshTokenCommand _refreshTokenCommand;

		public AuthController(IAuthCommand authCommand,
			ITransactionBuilder transactionBuilder,
			ILogoutCommand logoutCommand,
			IRefreshTokenCommand refreshTokenCommand)
		{
			_authCommand = authCommand;
			_transactionBuilder = transactionBuilder;
			_logoutCommand = logoutCommand;
			_refreshTokenCommand = refreshTokenCommand;
		}

		[HttpPost]
		public async Task<IActionResult> Auth(AuthRequest request)
		{
			using var transaction = _transactionBuilder.OpenTransaction();
			var result = await _authCommand.Run(request);

			if (result.IsFailure)
			{
				transaction.Rollback();
				return BadRequest(result.Errors);
			}

			transaction.Commit();
			return Ok(result.Value);
		}

		[HttpPost("refresh")]
		[Authorize]
		public async Task<IActionResult> Refresh()
		{
			using var transaction = _transactionBuilder.OpenTransaction();
			var result = await _refreshTokenCommand.Run();

			if (result.IsFailure)
			{
				transaction.Rollback();
				return BadRequest(result.Errors);
			}

			transaction.Commit();
			return Ok(result.Value);
		}

		[HttpPost("logout")]
		[Authorize]
		public async Task<IActionResult> Logout()
		{
			using var transaction = _transactionBuilder.OpenTransaction();
			var result = await _logoutCommand.Run();

			if (result.IsFailure)
			{
				transaction.Rollback();
				return BadRequest(result.Errors);
			}

			transaction.Commit();
			return Ok();
		}
	}
}
