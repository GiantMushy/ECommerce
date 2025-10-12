using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Catalog.API.Models
{
    public class CategoryDTO
    {
        // GET /api/categories - List categories
        // "id": "number",
        // "name": "string",
        // "description": "string"
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}