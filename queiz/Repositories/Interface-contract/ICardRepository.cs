using queiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Interface_contract
{
    public interface ICardRepository:IRepository<Card>
    {
        Card GetByCardNumber(string  cardNumber);
    }
}
