namespace Lf.Biblioteca.Contract.CategoriaContracts
{
    public record CategoriaRequest
    (
        string Descricao,
        bool Ativo,
        int Id = 0
    );
}
