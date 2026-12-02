using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.BLL.Model;
using InventoryManagment.BLL.Services;

namespace InventoryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Products : ControllerBase
    {

        [HttpGet("GetAll", Name = "GetAllProducts")]
        public ActionResult<IEnumerable<Product>> GetAllProducts()
        {

        }


    }
}
