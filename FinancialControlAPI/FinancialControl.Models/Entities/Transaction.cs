namespace FinancialControl.Models.Entities
{
    //torna a classe pública
    //cria as propriedades
    public class Transaction
    {
        public int ID { get; set; }
        public required string Description { get; set; }
        //campo obrigatório required
        public required double Amount { get; set; }
        public string? Type { get; set; }
        //tipo seguido de ?, não é obrigatorio
        public DateTime Date { get; set; } = DateTime.Now;
        //sempre que for criado, vai setar a data do instante que criou de forma automática
    }
}
