using queiz.Domain._common;
using queiz.Domain.Entities;
using queiz.Domain.Enums;
using queiz.Repositories.Interface_contract;
using queiz.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Services.service
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ICardRepository _cardRepository;
        public AuthenticationService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public Result<bool> Authenticate(string cardNumber, string password)
        {
            var card = _cardRepository.GetByCardNumber(cardNumber);

            if (card == null)
                return Result<bool>.Failure("Card was not found.",errorCode: "CARD_NOT_FOUND");

            if (!card.IsActive)
                return Result<bool>.Failure("Card is blocked or inactive.", errorCode: "CARD_BLOCKED");

            if (password != card.Password)
            {
                card.FailedPasswordAttempts++;

                if (card.FailedPasswordAttempts >= 3)
                {
                    card.IsActive = false;
                    _cardRepository.Update(card);

                    return Result<bool>.Failure("Card has been blocked due to three consecutive incorrect password attempts.",
                        errorCode: "CARD_BLOCKED");
                }

                _cardRepository.Update(card);

                return Result<bool>.Failure(
                    $"Incorrect password. Remaining attempts: {3 - card.FailedPasswordAttempts}",
                      errorCode: "INVALID_PASSWORD");
            }

            card.FailedPasswordAttempts = 0;
            _cardRepository.Update(card);

            return Result<bool>.Success("Authentication successful.", true);
        }
    }
}

