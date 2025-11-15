using Lf.Biblioteca.Application.Interface.UseCases.ExemplarCases.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lf.Biblioteca.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class ExemplarController : ControllerBase
	{
		private readonly IExemplarGetQuery _getQuery;

		public ExemplarController(IExemplarGetQuery getQuery)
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
