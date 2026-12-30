using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.DATA
{
    public class SeedData
    {
        public static void Initialize(ICardRepository cardStorage)
        {
            var cards = cardStorage.GetAll();

            if (cards.Count > 0)
                return;

            var initialCards = new List<Card>
            {
                new Card
                {
                    CardNumber = "6037991212345678",
                    HolderName = "Ali Ahmadi",
                    Balance = 5000000,
                    IsActive = true,
                    Password = "1234",
                    FailedPasswordAttempts = 0
                },

                new Card
                {
                    CardNumber = "6219861098765432",
                    HolderName = "Reza Mohammadi",
                    Balance = 2000000,
                    IsActive = true,
                    Password = "5678",
                    FailedPasswordAttempts = 0
                }
            };

            foreach (var card in initialCards)
            {
                cardStorage.Add(card);
            }
        }
    }
}
