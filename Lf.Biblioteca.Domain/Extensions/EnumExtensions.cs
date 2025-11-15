using System.ComponentModel;
using System.Reflection;

namespace Lf.Biblioteca.Domain.Extensions
{
	public static class EnumExtensions
	{
		public static string GetDescription(this Enum value)
		{
			FieldInfo field = value.GetType().GetField(value.ToString());

			if (field != null)
			{
				DescriptionAttribute[] attributes = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);

				if (attributes != null && attributes.Length > 0)
				{
					return attributes[0].Description;
				}
			}
			return value.ToString(); 
		}
	}
}
