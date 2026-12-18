using queiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Interface_contract
{
    public interface ITransactionRepository :IRepository<TransAction>
    {
        List<TransAction> GetTransactions(string cardNumber);
    }
}
