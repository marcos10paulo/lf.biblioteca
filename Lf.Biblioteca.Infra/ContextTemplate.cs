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
using Lf.Library.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Lf.Biblioteca.Infra
{
    public class ContextTemplate : Context
    {
        public ContextTemplate(DbContextOptions<Context> options) : base(options)
        {
            DbContextOptionsBuilder<Context> dbContextOptionsBuilder = new();
            dbContextOptionsBuilder.UseLazyLoadingProxies();
            dbContextOptionsBuilder.UseChangeTrackingProxies(false);

            if (!Database.GetService<IRelationalDatabaseCreator>().Exists())
            {
                Database.EnsureCreated();
                new ContextTemplateInitialize().Seed(this);
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextTemplate).Assembly);            

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var navigation in entityType.GetNavigations())
                {
                    navigation.SetPropertyAccessMode(PropertyAccessMode.Field);
                    navigation.SetIsEagerLoaded(false);
                }
            }

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<LivroAutor> LivroAutores { get; set; }
        public DbSet<Exemplar> Exemplares { get; set; }
        public DbSet<Localizacao> Localizacoes { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
		public DbSet<Emprestimo> Emprestimos { get; set; }
		public DbSet<EmprestimoExemplar> EmprestimoLivros { get; set; }
		public DbSet<Renovacao> Renovacoes { get; set; }

	}
}
