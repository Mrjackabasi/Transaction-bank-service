using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Enums
{
    internal enum AuthenticationResult
    {
        Success,
    InvalidCardNumber,
    WrongPassword,
    CardBlocked
    }
}
