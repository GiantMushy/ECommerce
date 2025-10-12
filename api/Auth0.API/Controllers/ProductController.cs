using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth0.API.Controllers
{
    [Authorize]
    [Route("products")]
    public class ProductController : ControllerBase
    {
        // TODO: Uncomment once the model has been created.
        // private static List<EmployeeDto> _employees = new()
        // {
        //     new EmployeeDto
        //     {
        //         Id = 1,
        //         FullName = "John Doe",
        //         Title = "CTO"
        //     },
        //     new EmployeeDto
        //     {
        //         Id = 2,
        //         FullName = "Jane Doe",
        //         Title = "CEO"
        //     },
        //     new EmployeeDto
        //     {
        //         Id = 3,
        //         FullName = "Lisa Triangle",
        //         Title = "Clerk"
        //     },
        //     new EmployeeDto
        //     {
        //         Id = 4,
        //         FullName = "Moe Burlow",
        //         Title = "Librarian"
        //     },
        // };

        [Authorize(Policy = "read:products")]
        [HttpGet("")]
        public IActionResult GetAllProducts()
        {
            throw new NotImplementedException();
        }

        [Authorize(Policy = "write:products")]
        [HttpPost("")]
        public IActionResult CreateNewProduct(/* TODO: Uncomment once input model has been created. [FromBody] EmployeeInputModel inputModel */)
        {
            throw new NotImplementedException();
        }
    }
}