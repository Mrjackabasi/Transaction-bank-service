using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Entities
{
    public class TransAction
    {
        public Guid TransactionId { get; init; }
        public string SourceCardNumber { get; set; }
        public string DestinationCardNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool IsSuccessful { get; set; }
    }
}
