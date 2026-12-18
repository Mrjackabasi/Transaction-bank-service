using queiz.Domain._common;
using queiz.Domain.Dtos;
using queiz.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Services.Interface
{
   public interface ITransferService
    {
        Result<TransactionDto> Transfer(TransferRequestDto request);
    }
}
