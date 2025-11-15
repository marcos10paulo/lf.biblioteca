using Lf.Biblioteca.Contract.AlunoContracts;
using Lf.Biblioteca.Contract.AutorContracts;
using Lf.Biblioteca.Contract.CategoriaContracts;
using Lf.Biblioteca.Contract.EmprestimoContracts;
using Lf.Biblioteca.Contract.ExemplarContracts;
using Lf.Biblioteca.Contract.LivroContracts;
using Lf.Biblioteca.Contract.LocalizacaoContracts;
using Lf.Biblioteca.Contract.RenovacaoContracts;
using Lf.Biblioteca.Domain.Entities.AlunoEntity;
using Lf.Biblioteca.Domain.Entities.AutorEntity;
using Lf.Biblioteca.Domain.Entities.CategoriaEntity;
using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;
using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;

namespace Lf.Biblioteca.Application.UseCases
{
    public static partial class DomainToResponse
    {
		public static CategoriaResponse ToResponse(this Categoria entity)
		{
			return new CategoriaResponse{               
				Id = entity.Id,
				Descricao = entity.Descricao,
				Ativo = entity.Ativo
			};
		}

		public static AutorResponse ToResponse(this Autor entity)
		{
			return new AutorResponse
			{
				Id = entity.Id,
				Nome = entity.Nome
			};
		}

		public static LivroResponse ToResponse(this Livro entity)
		{
			return new LivroResponse
			{
				Id = entity.Id,
				Titulo = entity.Titulo,
				ISBN = entity.ISBN,
				Editora = entity.Editora,
				AnoPublicacao = entity.AnoPublicacao,
				QuantidadeTotal = 0,
				QuantidadeDisponivel = 0,
				CategoriaId = entity.CategoriaId,
				CategoriaDescricao = entity.Categoria?.Descricao,
				Autores = entity.LivroAutor != null 
					? entity.LivroAutor.Select(s => new LivroAutorReponse() { Id = s.AutorId, Nome = s.Autor?.Nome }).ToArray()
					: [],
				Exemplares =  entity.Exemplar != null
					? entity.Exemplar.Select(s => s.ToResponse()).ToArray()
					: []
			};
		}

		public static ExemplarResponse ToResponse(this Exemplar entity) 
		{
			return new ExemplarResponse
			{
				Id = entity.Id,
				CodigoPatrimonio = entity.CodigoPatrimonio,
				Disponivel = entity.Disponivel,
				LocalizacaoDescricao = entity.Localizacao?.Descricao,
				LocalizacaoId = entity.LocalizacaoId,
				Titulo = entity.Livro?.Titulo
			};

		}

		public static LocalizacaoResponse ToResponse(this Localizacao entity)
		{
			return new LocalizacaoResponse
			{
				Id = entity.Id,
				Descricao = entity.Descricao,
				Bloco = entity.Bloco,
				Sala = entity.Sala,
				Observacao = entity.Observacao
			};
		}

		public static AlunoResponse ToResponse(this Aluno entity)
		{
			return new AlunoResponse
			{
				Id = entity.Id,
				Nome = entity.Nome,
				Matricula = entity.Matricula,
				Email = entity.Email,
				Telefone = entity.Telefone,
				Curso = entity.Curso,
				DataNascimento = entity.DataNascimento
			};
		}

		public static EmprestimoResponse ToResponse(this Emprestimo entity)
		{
			return new EmprestimoResponse
			{
				Id = entity.Id,
				AlunoId = entity.AlunoId,
				AlunoNome = entity.Aluno?.Nome,
				DataEmprestimo = entity.DataEmprestimo,
				Exemplares = entity.EmprestimoExemplar?.Select(s => new ExemplarResponse()
					{
						Id = s.Id,
						Titulo = s.Exemplar?.Livro?.Titulo,
						CodigoPatrimonio = s.Exemplar?.CodigoPatrimonio
					}).ToArray(),
				Pendente = entity.EmprestimoExemplar != null 
					? entity.EmprestimoExemplar.Any(a => a.DataDevolucaoReal == null)
					: false,
				Vencido = entity.EmprestimoExemplar != null
					? entity.EmprestimoExemplar.Any(a => a.DataPrevistaDevolucao <= DateTime.Today)
					: false,
			};
		}

		public static RenovacaoResponse ToResponse(this Renovacao entity)
		{
			return new RenovacaoResponse
			{
				DataRenovacao = entity.DataRenovacao,
				NovaDataPrevistaDevolucao = entity.NovaDataPrevistaDevolucao
			};
		}
	}
}
