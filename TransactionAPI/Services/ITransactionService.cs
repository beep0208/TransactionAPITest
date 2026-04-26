using TransactionAPI.Model;

namespace TransactionAPI.Services
{
    public interface ITransactionService
    {
        TransactionRes ProcessTransaction(TransactionReq request);
    }
}
