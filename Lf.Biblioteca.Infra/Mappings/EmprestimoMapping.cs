using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class EmprestimoMapping : IEntityTypeConfiguration<Emprestimo>
    {
        public void Configure(EntityTypeBuilder<Emprestimo> builder)
        {
            builder.ToTable("Emprestimo");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.AlunoId).IsRequired();
            builder.Property(o => o.DataEmprestimo).IsRequired();

            builder.HasOne(o => o.Aluno).WithMany(o => o.Emprestimo).HasForeignKey(o => o.AlunoId);

        }
    }
}
