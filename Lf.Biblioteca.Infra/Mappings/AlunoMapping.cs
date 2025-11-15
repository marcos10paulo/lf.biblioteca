using Lf.Biblioteca.Domain.Entities.AlunoEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class AlunoMapping : IEntityTypeConfiguration<Aluno>
    {
        public void Configure(EntityTypeBuilder<Aluno> builder)
        {
            builder.ToTable("Aluno");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.Nome).IsRequired().HasMaxLength(100);
            builder.Property(o => o.Matricula).IsRequired().HasMaxLength(50);
            builder.Property(o => o.Email).IsRequired().HasMaxLength(150);
            builder.Property(o => o.Telefone).IsRequired().HasMaxLength(20);
            builder.Property(o => o.Curso).IsRequired().HasMaxLength(50);
            builder.Property(o => o.DataNascimento);

        }
    }
}
