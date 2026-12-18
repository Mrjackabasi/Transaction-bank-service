using queiz.Domain._common;
using queiz.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Services.Interface
{
   public interface IAuthenticationService
    {
        Result<bool> Authenticate(string cardNumber, string password);
    }
}
