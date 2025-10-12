using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Orders.API.Models
{
    public class OrderDTO
    {
        // - GET /api/orders - List orders
        // "id": "number",
        // "emailAddress": "string",
        // "totalAmount": "number",
        // "status": "string",
        // "createdAt": "string (ISO 8601 date)"
        public int Id { get; set; }
        public string EmailAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}