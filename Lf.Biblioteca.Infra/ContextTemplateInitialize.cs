using Lf.Library.Infra;
using Microsoft.EntityFrameworkCore;

namespace Lf.Biblioteca.Infra
{
    public class ContextTemplateInitialize : ContextInitialize
    {
        public override void Seed(DbContext context)
        {
            base.Seed((DbContext)context);
        }
    }
}
