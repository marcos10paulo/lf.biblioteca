using Lf.Biblioteca.Contract.LocalizacaoContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries
{
    public interface ILocalizacaoListQuery : IAbstractQuery<List<LocalizacaoResponse>>
    {
    }
}
