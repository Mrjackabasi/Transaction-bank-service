using queiz.Domain._common;
using queiz.Domain.Dtos;
using queiz.Repositories.Interface_contract;
using queiz.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Services.service
{
    public class CardService:ICardService
    {
        private readonly ICardRepository _cardRepository;
        public CardService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public Result<CardDto> GetCard(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16)
                return Result<CardDto>.Failure("Card Number Invalid.");

            var card = _cardRepository.GetByCardNumber(cardNumber);

            if (card == null)
                return Result<CardDto>.Failure("Card Not Found.");

            var cardDto = new CardDto
            {
                CardNumber = card.CardNumber,
                HolderName = card.HolderName,
                Balance = card.Balance,
                IsActive = card.IsActive
            };

            return Result<CardDto>.Success(
                "Card Information Succeful.",
                cardDto);
        }
    }
    
}
