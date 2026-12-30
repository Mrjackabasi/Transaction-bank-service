using queiz.Domain._common;
using queiz.Domain.Dtos;
using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using queiz.Services.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Transactions;

namespace queiz.Services.service
{
    public class TransferService : ITransferService
    {
        //سقف انتقال وجه
        private const decimal MaxTransactionAmount = 3000000;

        //سقف روزانه انتقال وجه
        private const decimal DailyTransferLimit = 5000000;

        //کارمزد
        private const decimal TransferFee = 5000;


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
        private decimal CalculateFee(decimal amount)
        { return TransferFee; }

        public Result<TransactionDto> Transfer(TransferRequestDto request)
        {

            if (request.Amount <= 0)
                return Result<TransactionDto>.Failure("Transfer amount Under Zero.");

            if (request.SourceCardNumber == request.DestinationCardNumber)
                return Result<TransactionDto>.Failure(" Source and destination cards cannot be the same .");

            if (request.SourceCardNumber.Length != 16 ||
                request.DestinationCardNumber.Length != 16)
                return Result<TransactionDto>.Failure("Card numbers must be exactly 16 digits long.");
            if (request.Amount > MaxTransactionAmount)
                return Result<TransactionDto>.Failure($"Transfer amount Cannot Exceed{MaxTransactionAmount:N0}");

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
            decimal dailyTransferredAmount = _transactionRepository.GetDailyTransferredAmount(request.SourceCardNumber, DateTime.Today);

            if (dailyTransferredAmount + request.Amount > DailyTransferLimit)
                return Result<TransactionDto>.Failure($"Daily transfer limit is {DailyTransferLimit:N0}");
         

            if (sourceCard.Balance < request.Amount)
                return Result<TransactionDto>.Failure("Insufficient balance.");

            decimal fee=CalculateFee(request.Amount);
            decimal totalAmount = request.Amount + fee;

            if (sourceCard.Balance < totalAmount)
                return Result<TransactionDto>.Failure("Insufficient balance for transfer amount and fee.");

            sourceCard.Balance -= totalAmount;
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
                $"Money transferred successfully. Transfer fee:{fee:N0}.",
                transactionDto);
        }

    }
}


