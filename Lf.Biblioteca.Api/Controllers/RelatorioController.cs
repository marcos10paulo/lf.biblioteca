using Lf.Biblioteca.Application.Interface.UseCases.RelatorioCases.Queries;
using Lf.Biblioteca.Contract.RelatorioContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lf.Biblioteca.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class RelatorioController : ControllerBase
	{
		private readonly IRelatorioQuery _relatorioQuery;

		public RelatorioController(IRelatorioQuery relatorioQuery)
		{
			_relatorioQuery = relatorioQuery;
		}

		[HttpPost]
		public async Task<IActionResult> Post(RelatorioRequest request)
		{
			var result = await _relatorioQuery.Run(request);
			return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
		}
	}
}
