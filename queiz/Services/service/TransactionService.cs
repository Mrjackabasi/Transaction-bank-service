using queiz.Domain._common;
using queiz.Domain.Dtos;
using queiz.Repositories.Interface_contract;
using queiz.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Services.service
{
    public class TransactionService:ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public Result<List<TransactionDto>> GetTransactions(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16)
                return Result<List<TransactionDto>>.Failure(" Card Number is not valid");

            var transactions = _transactionRepository.GetByCardNumber(cardNumber);
            var transactionDtos = transactions.Select(t => new TransactionDto
            {
                TransactionId = t.TransactionId,
                SourceCardNumber = t.SourceCardNumber,
                DestinationCardNumber = t.DestinationCardNumber,
                Amount = t.Amount,
                TransactionDate = t.TransactionDate,
                IsSuccessful = t.IsSuccessful
            }).ToList();

            return Result<List<TransactionDto>>.Success(
                "TransAction is Succesfully .",
                transactionDtos);

        }
    }
}
