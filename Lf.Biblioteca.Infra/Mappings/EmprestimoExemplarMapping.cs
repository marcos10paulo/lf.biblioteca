using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class EmprestimoExemplarMapping : IEntityTypeConfiguration<EmprestimoExemplar>
    {
        public void Configure(EntityTypeBuilder<EmprestimoExemplar> builder)
        {
            builder.ToTable("EmprestimoExemplar");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.EmprestimoId).IsRequired();
            builder.Property(o => o.ExemplarId).IsRequired();
            builder.Property(o => o.DataPrevistaDevolucao).IsRequired();
			builder.Property(o => o.DataDevolucaoReal);

            builder.HasOne(o => o.Emprestimo).WithMany(o => o.EmprestimoExemplar).HasForeignKey(o => o.EmprestimoId);
			builder.HasOne(o => o.Exemplar).WithMany(o => o.EmprestimoExemplar).HasForeignKey(o => o.ExemplarId);

		}
    }
}
