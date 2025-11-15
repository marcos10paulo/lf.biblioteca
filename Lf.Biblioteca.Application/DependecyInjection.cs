using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoExemplarCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.ExemplarCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Commands;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries;
using Lf.Biblioteca.Application.Interface.UseCases.RelatorioCases.Queries;
using Lf.Biblioteca.Application.UseCases.AlunoCases.Commands;
using Lf.Biblioteca.Application.UseCases.AlunoCases.Queries;
using Lf.Biblioteca.Application.UseCases.AutorCases.Commands;
using Lf.Biblioteca.Application.UseCases.AutorCases.Queries;
using Lf.Biblioteca.Application.UseCases.CategoriaCases.Commands;
using Lf.Biblioteca.Application.UseCases.CategoriaCases.Queries;
using Lf.Biblioteca.Application.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Application.UseCases.EmprestimoCases.Queries;
using Lf.Biblioteca.Application.UseCases.EmprestimoExemplarCases.Queries;
using Lf.Biblioteca.Application.UseCases.ExemplarCases.Queries;
using Lf.Biblioteca.Application.UseCases.LivroCases.Commands;
using Lf.Biblioteca.Application.UseCases.LivroCases.Queries;
using Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Commands;
using Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Queries;
using Lf.Biblioteca.Application.UseCases.RelatorioCases.Queries;
using Lf.Library.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Lf.Biblioteca.Application
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddUseCases();

			// Categoria

			services.AddScoped<ICategoriaSaveCommand, CategoriaSaveCommand>();
			services.AddScoped<ICategoriaDeleteCommand, CategoriaDeleteCommand>();
			services.AddScoped<ICategoriaFilterQuery, CategoriaFilterQuery>();
			services.AddScoped<ICategoriaGetQuery, CategoriaGetQuery>();
			services.AddScoped<ICategoriaListQuery, CategoriaListQuery>();

			// Autor

			services.AddScoped<IAutorSaveCommand, AutorSaveCommand>();
			services.AddScoped<IAutorDeleteCommand, AutorDeleteCommand>();
			services.AddScoped<IAutorFilterQuery, AutorFilterQuery>();
			services.AddScoped<IAutorGetQuery, AutorGetQuery>();
			services.AddScoped<IAutorListQuery, AutorListQuery>();

			// Livro

			services.AddScoped<ILivroSaveCommand, LivroSaveCommand>();
			services.AddScoped<ILivroDeleteCommand, LivroDeleteCommand>();
			services.AddScoped<ILivroFilterQuery, LivroFilterQuery>();
			services.AddScoped<ILivroGetQuery, LivroGetQuery>();

			// Localizacao

			services.AddScoped<ILocalizacaoSaveCommand, LocalizacaoSaveCommand>();
			services.AddScoped<ILocalizacaoDeleteCommand, LocalizacaoDeleteCommand>();
			services.AddScoped<ILocalizacaoFilterQuery, LocalizacaoFilterQuery>();
			services.AddScoped<ILocalizacaoGetQuery, LocalizacaoGetQuery>();
			services.AddScoped<ILocalizacaoListQuery, LocalizacaoListQuery>();

			// Aluno

			services.AddScoped<IAlunoSaveCommand, AlunoSaveCommand>();
			services.AddScoped<IAlunoDeleteCommand, AlunoDeleteCommand>();
			services.AddScoped<IAlunoFilterQuery, AlunoFilterQuery>();
			services.AddScoped<IAlunoGetQuery, AlunoGetQuery>();
			services.AddScoped<IAlunoListQuery, AlunoListQuery>();

			// Emprestimo

			services.AddScoped<IEmprestimoSaveCommand, EmprestimoSaveCommand>();
			services.AddScoped<IEmprestimoDeleteCommand, EmprestimoDeleteCommand>();
			services.AddScoped<IRenovarCommand, RenovarCommand>();
			services.AddScoped<IDevolverCommand, DevolverCommand>();
			services.AddScoped<IEmprestimoFilterQuery, EmprestimoFilterQuery>();
			services.AddScoped<IEmprestimoGetQuery, EmprestimoGetQuery>();

			// Exemplar
			services.AddScoped<IExemplarGetQuery, ExemplarGetQuery>();

			// EmprestimoExemplar
			services.AddScoped<IEmprestimoExemplarGetQuery, EmprestimoExemplarGetQuery>();

			// Relatorio
			services.AddScoped<IRelatorioQuery, RelatorioQuery>();

			return services;
        }
    }
}
