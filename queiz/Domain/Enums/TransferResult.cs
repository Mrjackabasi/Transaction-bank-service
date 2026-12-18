using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Enums
{
    internal enum TransferResult
    {
        Success,
        InvalidSourceCard,
        InvalidDestinationCard,
        InvalidCardNumber,
        InvalidAmount,
        InsufficientBalance,
        CardBlocked,
        AuthenticationFailed
    }
}
