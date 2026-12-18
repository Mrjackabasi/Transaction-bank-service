using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Repositori_Implement
{
    public class TransactionRepository(IStorage<TransAction> storage) : GenericRepository<TransAction>(storage), ITransactionRepository
    {
        public List<TransAction> GetTransactions(string cardNumber)
        {
            return _entities.Where(t => t.SourceCardNumber == cardNumber ||
  
            t.DestinationCardNumber==cardNumber
            ).ToList();
        }
    }
}
