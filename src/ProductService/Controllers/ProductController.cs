using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProductService.Data;


namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private AppDbContext appDbContext;
        public ProductController(AppDbContext _appDbContext)
        {
            appDbContext=_appDbContext;
        }
        [HttpGet]
        [Route("GetProducts")]
        public IActionResult GetProducts()
        {
            return Ok(appDbContext.Products.ToList());
        }
    }
}