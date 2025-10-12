using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Catalog.API.Models
{
    public class ProductsDTO
    {
        //- GET /api/products - List products
        //"id": "number",
        //"name": "string",
        //"description": "string",
        //"price": "number",
        //"categoryId": "number"
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}