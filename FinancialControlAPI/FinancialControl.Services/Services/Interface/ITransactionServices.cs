using System.Transactions;

namespace FinancialControl.Services.Services.Interface
{
    //a interface é responsável por mostrar para a classe o que precisa ser feito
    //seta como publica
    public interface ITransactionServices
    {
        //metodo de adicionar
        //método transaction adiciona o obj e retorna o mesmo obj na variavel transaction
        Transaction Add(Transaction transaction);
    }
}
