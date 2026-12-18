using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Entities
{
    public class Card
    {

        public string CardNumber { get; set; }
        public string HolderName { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
        public string Password { get; set; }

        public int FailedPasswordAttempts { get; set; }
    }
}

