using System.ComponentModel;

namespace Lf.Biblioteca.Domain.Enums
{
	public enum Situacao
	{		
		[Description("Todos")]
		Todos = 0,
		[Description("Em Dia")]
		EmDia = 1,
		[Description("Atrasado")]
		Atrasado = 2,
		[Description("Devolvido")]
		Devolvido = 3,
	}
}
