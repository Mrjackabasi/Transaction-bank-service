using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Domain.Dtos
{
    public class CardDto
    {
        public string CardNumber { get; set; }
        public string HolderName { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
    }
}
