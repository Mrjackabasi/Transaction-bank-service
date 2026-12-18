using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Repositori_Implement
{
    public class CardRepository(IStorage<Card> storage) : GenericRepository<Card>(storage), ICardRepository
    {
        public Card GetByCardNumber(string cardNumber)
        {
            return _entities.FirstOrDefault(c => c.CardNumber == cardNumber);
        }
    }
}
