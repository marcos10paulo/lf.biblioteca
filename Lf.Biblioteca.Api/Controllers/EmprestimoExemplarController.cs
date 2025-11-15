using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoExemplarCases.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lf.Biblioteca.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class EmprestimoExemplarController : ControllerBase
	{
		private readonly IEmprestimoExemplarGetQuery _getQuery;

		public EmprestimoExemplarController(IEmprestimoExemplarGetQuery getQuery)
		{
			_getQuery = getQuery;
		}

		[HttpGet("{codigoPatrimonio}")]
		public async Task<IActionResult> Get(string codigoPatrimonio)
		{
			var result = await _getQuery.Run(codigoPatrimonio);
			return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
		}
	}
}
