using System;
using System.Collections.Generic;

namespace Veebipood.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double TotalAmount { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; } // навигационное свойство

        public int PaymentStatusId { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    }

    
}
