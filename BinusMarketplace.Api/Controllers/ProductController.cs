using BinusMarketplace.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BinusMarketplace.Api.Services;

namespace BinusMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly ProductService productService;

        public ProductController(ProductService productService)
        {
            this.productService = productService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("id")!.Value);
        }

        //ambil semua produk
        [HttpGet]
        public async Task<ActionResult> GetProduct([FromQuery] ProductQuery query)
        {
            var result = await productService.GetProduct(query, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        //ambil produk milik user
        [HttpGet("mine")]
        public async Task<ActionResult> GetMyProduct([FromQuery] ProductQuery query)
        {
            var result = await productService.GetMyProduct(query, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        //ambil detail produk
        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetDetail([FromRoute] int id)
        {
            var result = await productService.GetDetail(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        //create product
        [HttpPost]
        public async Task<ActionResult> Create([FromForm] CreateProductRequest req)
        {
            var result = await productService.Create(req, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        //update product
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update([FromRoute] int id, [FromForm] UpdateProductRequest req)
        {
            var result = await productService.Update(id, req, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        //delete product
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            var result = await productService.Delete(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        //mark product as sold
        [HttpPatch("{id:int}/sold")]
        public async Task<ActionResult> MarkAsSold([FromRoute] int id)
        {
            var result = await productService.MarkAsSold(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:int}/comments")]
        public async Task<ActionResult> GetComments([FromRoute] int id)
        {
            var result = await productService.GetComments(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id:int}/comments")]
        public async Task<ActionResult> AddComment([FromRoute] int id, [FromBody] CreateCommentRequest req)
        {
            var result = await productService.AddComment(id, req, GetUserId());
            return StatusCode(result.StatusCode, result);
        }
    }
}
