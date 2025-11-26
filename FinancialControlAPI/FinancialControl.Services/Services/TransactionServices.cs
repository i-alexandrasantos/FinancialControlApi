using FinancialControl.Services.Services.Interface;
using System.Transactions;

namespace FinancialControl.Services.Services
{
    //seto a classe como publica
    // herdo da interface e implemento a interface e crio o método
    public class TransactionServices : ITransactionServices
    {
        //variavel que será usada somente nessa classe recebe o private
        //nessa lista será armazenada os dados do tipo Transaction, para que possa armazenar multiplos dados
        private readonly List<Transaction> _transaction = new();

        public Transaction Add(Transaction transaction)
        {
            //método nativo da lista Add
            _transaction.Add(transaction);
            return transaction;
        }
    }
}
