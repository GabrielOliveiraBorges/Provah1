namespace Prova2Bim.Dominio.Entidades
{
    public class Crianca
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string CPF { get; set; }
        public bool TemAlergia { get; set; }
        public string DescricaoAlergia { get; set; }
        public string NomeMae { get; set; }
        public string TelefonePais { get; set; }
    }
}