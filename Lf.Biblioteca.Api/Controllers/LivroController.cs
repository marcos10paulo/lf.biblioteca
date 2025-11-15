using Lf.Library.Application.Extensions;
using Lf.Library.Application.Interface.Transactions;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries;
using Lf.Biblioteca.Contract.LivroContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lf.Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LivroController : ControllerBase
    {
        private readonly ITransactionBuilder _transactionBuilder;
        private readonly ILivroSaveCommand _saveCommand;
        private readonly ILivroDeleteCommand _deleteCommand;
        private readonly ILivroGetQuery _getQuery;
        private readonly ILivroFilterQuery _filterQuery;

        public LivroController(
            ITransactionBuilder transactionBuilder,
            ILivroSaveCommand saveCommand,
            ILivroDeleteCommand deleteCommand,
            ILivroGetQuery getQuery,
            ILivroFilterQuery filterQuery)
        {
            _transactionBuilder = transactionBuilder;
            _saveCommand = saveCommand;
            _deleteCommand = deleteCommand;
            _getQuery = getQuery;
            _filterQuery = filterQuery;
        }

        [HttpPost()]
        public async Task<IActionResult> Create(LivroRequest request)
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
        public async Task<IActionResult> Update(LivroRequest request)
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
