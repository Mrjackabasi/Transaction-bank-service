using queiz.Domain._common;
using queiz.Domain.Dtos;
using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using queiz.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace queiz.Services.service
{
    public class TransferService : ITransferService
    {
        private readonly ICardRepository _cardRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAuthenticationService _authenticationService;

        public TransferService(
            ICardRepository cardRepository,
            ITransactionRepository transactionRepository,
            IAuthenticationService authenticationService)
        {
            _cardRepository = cardRepository;
            _transactionRepository = transactionRepository;
            _authenticationService = authenticationService;
        }

        public Result<TransactionDto> Transfer(TransferRequestDto request)
        {

            if (request.Amount <= 0)
                return Result<TransactionDto>.Failure("Transfer amount Under Zero.");

            if (request.SourceCardNumber == request.DestinationCardNumber)
                return Result<TransactionDto>.Failure(" Source and destination cards cannot be the same .");

            if (request.SourceCardNumber.Length != 16 ||
                request.DestinationCardNumber.Length != 16)
                return Result<TransactionDto>.Failure("Card numbers must be exactly 16 digits long.");

            var sourceCard = _cardRepository.GetByCardNumber(request.SourceCardNumber);

            if (sourceCard == null)
                return Result<TransactionDto>.Failure("Source card was not found.");

            var destinationCard = _cardRepository.GetByCardNumber(request.DestinationCardNumber);

            if (destinationCard == null)
                return Result<TransactionDto>.Failure("Destination card was not found.");

            var authentication = _authenticationService.Authenticate(
                request.SourceCardNumber,
                request.Password);

            if (!authentication.IsSuccess)
                return Result<TransactionDto>.Failure(authentication.Message);

            if (!destinationCard.IsActive)
                return Result<TransactionDto>.Failure("Destination card is inactive.");

            if (sourceCard.Balance < request.Amount)
                return Result<TransactionDto>.Failure("Insufficient balance.");

            sourceCard.Balance -= request.Amount;
            destinationCard.Balance += request.Amount;

            _cardRepository.Update(sourceCard);
            _cardRepository.Update(destinationCard);

            var transaction = new TransAction
            {
                TransactionId = Guid.NewGuid(),
                SourceCardNumber = sourceCard.CardNumber,
                DestinationCardNumber = destinationCard.CardNumber,
                Amount = request.Amount,
                TransactionDate = DateTime.Now,
                IsSuccessful = true
            };

            _transactionRepository.Add(transaction);

            var transactionDto = new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                SourceCardNumber = transaction.SourceCardNumber,
                DestinationCardNumber = transaction.DestinationCardNumber,
                Amount = transaction.Amount,
                TransactionDate = transaction.TransactionDate,
                IsSuccessful = transaction.IsSuccessful
            };

            return Result<TransactionDto>.Success(
                "Money transferred successfully.",
                transactionDto);
        }
    }
}


