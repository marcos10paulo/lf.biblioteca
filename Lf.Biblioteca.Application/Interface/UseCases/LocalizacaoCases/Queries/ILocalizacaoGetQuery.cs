using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.LocalizacaoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries
{
    public interface ILocalizacaoGetQuery :IAbstractQuery<int, LocalizacaoResponse>
    {
    }
}
