using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Commands;
using Lf.Biblioteca.Contract.LivroContracts;
using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Biblioteca.Domain.Entities.LivroAutorEntity;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;

namespace Lf.Biblioteca.Application.UseCases.LivroCases.Commands
{
    public class LivroSaveCommand : AbstractCommand<LivroRequest, LivroResponse>, ILivroSaveCommand
    {
        private readonly ILivroRepository _repository;
        private readonly ILivroAutorRepository _livroAutoresRepository;
        private readonly IExemplarRepository _exemplarRepository;

		public LivroSaveCommand(
			ILivroRepository repository,
			ILivroAutorRepository livroAutoresRepository,
			IExemplarRepository exemplarRepository)
		{
			_repository = repository;
			_livroAutoresRepository = livroAutoresRepository;
			_exemplarRepository = exemplarRepository;
		}

		protected override async Task<Result> Validate(LivroRequest request)
        {
            if (!string.IsNullOrEmpty(request.ISBN))
            {
                var getResult = await _repository.GetByISBN(request.ISBN);

                if (getResult.IsFailure)
                    return Result.Failure(getResult.Errors);

                var livro = getResult.Value;

                if (livro != null && livro.Id != request.Id)
                {
                    return Result.Failure(Livro.Errors.ISBNJaCadastradoEmOutroLivro(livro.Titulo));
                }
            }

            var codigoPatrimonioDuplicado = request.Exemplares.GroupBy(l => l.CodigoPatrimonio).Any(g => g.Count() > 1);

            if (codigoPatrimonioDuplicado) 
            {
                return Result.Failure(Exemplar.Errors.CodigoPatrimonioDuplicado);
            }

            foreach (var item in request.Exemplares)
            {
				var getResult = await _exemplarRepository.GetByCodigoPatrimonio(item.CodigoPatrimonio);

				if (getResult.IsFailure)
					return Result.Failure(getResult.Errors);

                var exemplar = getResult.Value;

				if (exemplar != null && exemplar.Id != item.Id)
				{
					return Result.Failure(Exemplar.Errors.CodigoPatrimonioJaCadastrado(exemplar.CodigoPatrimonio));
				}
			}

            return Result.Success();
		}

        protected override async Task<Result<LivroResponse>> Execute(LivroRequest request)
        {
            var instanceCreate = Livro.Create(
                request.Titulo,
                request.ISBN,
                request.Editora,
                request.AnoPublicacao,
                request.CategoriaId,
                request.Id
            );

            if (instanceCreate.IsFailure)
                return Result<LivroResponse>.Failure(instanceCreate.Errors);

            var saveResult = await _repository.Save(instanceCreate.Value);

            if (saveResult.IsFailure)
                return Result<LivroResponse>.Failure(saveResult.Errors);

            var entity = saveResult.Value;

            entity.LivroAutor = new List<LivroAutor>();

            foreach (var autor in request.Autores)
            {
                var livroAutorInstance = LivroAutor.Create(
                    entity.Id,
                    autor.Id);

                if (livroAutorInstance.IsFailure)
                    return Result<LivroResponse>.Failure(livroAutorInstance.Errors);

                entity.LivroAutor.Add(livroAutorInstance.Value);
            }

            var saveAutorLivroResult = await _livroAutoresRepository.Update(entity.LivroAutor, f=>f.LivroId == request.Id, true);

            if (saveAutorLivroResult.IsFailure)
                return Result<LivroResponse>.Failure(saveAutorLivroResult.Errors);

			entity.Exemplar = new List<Exemplar>();

			foreach (var exemplar in request.Exemplares)
			{
				var exemplarInstance = Exemplar.Create(
                    entity.Id,
					exemplar.CodigoPatrimonio,
                    exemplar.LocalizacaoId,
                    exemplar.Disponivel,
                    exemplar.Id < 0 ? 0 : exemplar.Id
					);

				if (exemplarInstance.IsFailure)
					return Result<LivroResponse>.Failure(exemplarInstance.Errors);

				entity.Exemplar.Add(exemplarInstance.Value);
			}

			var saveExemplarResult = await _exemplarRepository.Update(entity.Exemplar, f => f.LivroId == request.Id);

			if (saveExemplarResult.IsFailure)
				return Result<LivroResponse>.Failure(saveExemplarResult.Errors);

			return Result<LivroResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
