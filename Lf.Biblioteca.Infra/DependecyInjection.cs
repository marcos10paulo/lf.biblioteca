using FluentValidation;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.AlunoEntity;
using Lf.Biblioteca.Domain.Entities.AutorEntity;
using Lf.Biblioteca.Domain.Entities.CategoriaEntity;
using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Biblioteca.Domain.Entities.LivroAutorEntity;
using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;
using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;
using Lf.Biblioteca.Infra.Repositories;
using Lf.Library.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace Lf.Biblioteca.Infra
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddInfra(
            this IServiceCollection services,
            IConfiguration configuration
            )
        {
            services.AddDbContext(configuration);
            services.AddTransactionBuilder();
            services.AddGenericData();
            services.AddAuth(configuration);
            services.AddSecurity();
            services.AddLog();
            services.AddSearchExpressioBuilder();

            services.AddRepository();
            services.AddValidation();

            return services;
        }

        public static IServiceCollection AddRepository(this IServiceCollection services)
        {
            services.AddRepositoryLibrary();

			services.AddScoped<ICategoriaRepository, CategoriaRepository>();
			services.AddScoped<IAutorRepository, AutorRepository>();
            services.AddScoped<ILivroRepository, LivroRepository>();
            services.AddScoped<ILivroAutorRepository, LivroAutorRepository>();
			services.AddScoped<IExemplarRepository, ExemplarRepository>();
			services.AddScoped<ILocalizacaoRepository, LocalizacaoRepository>();
			services.AddScoped<IAlunoRepository, AlunoRepository>();
			services.AddScoped<IEmprestimoRepository, EmprestimoRepository>();
			services.AddScoped<IEmprestimoExemplarRepository, EmprestimoExemplarRepository>();
			services.AddScoped<IRenovacaoRepository, RenovacaoRepository>();

			return services;
        }

        public static IServiceCollection AddValidation(this IServiceCollection services)
        {
            services.AddValidationLibrary();

			services.AddScoped<IValidator<Categoria>, Categoria.Validator>();
			services.AddScoped<IValidator<Autor>, Autor.Validator>();
			services.AddScoped<IValidator<Livro>, Livro.Validator>();
            services.AddScoped<IValidator<LivroAutor>, LivroAutor.Validator>();
			services.AddScoped<IValidator<Exemplar>, Exemplar.Validator>();
			services.AddScoped<IValidator<Localizacao>, Localizacao.Validator>();
			services.AddScoped<IValidator<Aluno>, Aluno.Validator>();
			services.AddScoped<IValidator<Emprestimo>, Emprestimo.Validator>();
			services.AddScoped<IValidator<EmprestimoExemplar>, EmprestimoExemplar.Validator>();
			services.AddScoped<IValidator<Renovacao>, Renovacao.Validator>();

			return services;
        }

        public static IServiceCollection AddDbContext(
           this IServiceCollection services,
           IConfiguration configuration)
        {

            if (configuration.GetConnectionString("DefaultConnection") == null)
				throw new ArgumentNullException("DefaultConnection not informed!");

			services.AddDbContext<Context>(
                options => options
					.UseMySQL(configuration.GetConnectionString("DefaultConnection") ?? "")
                    .UseLazyLoadingProxies()
                    .UseChangeTrackingProxies(false)
                    .EnableSensitiveDataLogging(Debugger.IsAttached)
            );

            services.AddDbContext<ContextTemplate>(
                options => options
                    .UseMySQL(configuration.GetConnectionString("DefaultConnection")?? "")
                    .UseLazyLoadingProxies()
                    .UseChangeTrackingProxies(false)
                    .EnableSensitiveDataLogging(Debugger.IsAttached)
            );

            return services;
        }
    }
}
