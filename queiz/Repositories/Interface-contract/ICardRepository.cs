using queiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Interface_contract
{
    public interface ICardRepository
    {
        void Add(Card card);
        List<Card> GetAll();
        int Update(Card card);
        int Delete(string cardNumber);

        Card GetByCardNumber(string  cardNumber);
    }
}
