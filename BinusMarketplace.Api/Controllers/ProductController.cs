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
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("id")!.Value);
        }

        [HttpGet]
        public async Task<ActionResult> GetProduct([FromQuery] ProductQuery query)
        {
            var result = await _productService.GetProduct(query, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("mine")]
        public async Task<ActionResult> GetMyProduct([FromQuery] ProductQuery query)
        {
            var result = await _productService.GetMyProduct(query, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetDetail([FromRoute] int id)
        {
            var result = await _productService.GetDetail(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromForm] CreateProductRequest req)
        {
            var result = await _productService.Create(req, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update([FromRoute] int id, [FromForm] UpdateProductRequest req)
        {
            var result = await _productService.Update(id, req, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            var result = await _productService.Delete(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{id:int}/sold")]
        public async Task<ActionResult> MarkAsSold([FromRoute] int id)
        {
            var result = await _productService.MarkAsSold(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }
    }
}
