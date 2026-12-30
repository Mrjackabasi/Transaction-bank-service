using queiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Interface_contract
{
    public interface ITransactionRepository 
    {
        void Add(TransAction transaction);

        TransAction GetById(Guid transactionId);

        List<TransAction> GetAll();

        List<TransAction> GetByCardNumber(string cardNumber);
        decimal GetDailyTransferredAmount(string cardNumber, DateTime date);
    }
}
