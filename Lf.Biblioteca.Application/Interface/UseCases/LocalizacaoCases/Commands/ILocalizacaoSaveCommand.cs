using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.LocalizacaoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Commands
{
    public interface ILocalizacaoSaveCommand : IAbstractCommand<LocalizacaoRequest, LocalizacaoResponse>
    {
    }
}
