using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Dtos
{
    public class TransferRequestDto
    {
        public string SourceCardNumber { get; set; }
        public string DestinationCardNumber { get; set; }
        public decimal Amount { get; set; }
        public string Password { get; set; }
    }
}
