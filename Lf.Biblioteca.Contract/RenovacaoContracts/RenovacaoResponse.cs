namespace Lf.Biblioteca.Contract.RenovacaoContracts
{
    public record RenovacaoResponse
    {
        public DateTime DataRenovacao { get; set; }
        public DateTime NovaDataPrevistaDevolucao { get; set; }
    }
}
