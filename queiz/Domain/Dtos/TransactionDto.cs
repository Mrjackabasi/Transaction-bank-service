using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Dtos
{
    public class TransactionDto
    {
        public Guid TransactionId { get; set; }
        public string SourceCardNumber { get; set; }
        public string DestinationCardNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool IsSuccessful { get; set; }
    }
}
