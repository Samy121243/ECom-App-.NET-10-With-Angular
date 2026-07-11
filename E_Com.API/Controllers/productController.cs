using AutoMapper;
using E_Com.API.Helper;
using E_Com.Core.DTO;
using E_Com.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace E_Com.API.Controllers
{

    public class productController : BaseController
    {
        public productController(IUnitOfWork unit, IMapper mapper) : base(unit, mapper)
        {

        }

        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
               var product = await unitOfWork.productRepositry
                    .GetAllAsync(p => p.Photos,p =>p.Category);

                var result = mapper.Map<List<ProductDTO>>(product);
                if(product is  null)
                {
                    return BadRequest(new ResponseApi(400));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var product = await unitOfWork.productRepositry.GetByIdAsync(id, x => x.Category, x => x.Photos);
                var result = mapper.Map<ProductDTO>(product);
                if (product is null)
                {
                    return BadRequest(new ResponseApi(400));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Add-Product")]
        public async Task<IActionResult> Add(AddProductDTO ProductDTO)
        {
            try
            {
                await unitOfWork.productRepositry.AddAsync(ProductDTO);
                return Ok();
            }
            catch (Exception ex)
            {

                return BadRequest(new ResponseApi(400, ex.Message));
            }
        }

        [HttpPut("Update-Product")]
        public async Task<IActionResult> UpdateProduct(UpdatePrdDTO updatePrdDTO)
        {
            try
            {
                await unitOfWork.productRepositry.UpdateAsync(updatePrdDTO);
                return Ok(new ResponseApi(200));
            }
            catch (Exception ex)
            {

                return BadRequest(new ResponseApi(400, ex.Message));

            }
        }

        [HttpDelete("Delete-Product/{Id}")]
        public async Task<IActionResult> DeleteProduct(int Id)
        {
            try
            {
                var Product = await unitOfWork.productRepositry
                    .GetByIdAsync(Id,x=>x.Photos,x => x.Category);

                await unitOfWork.productRepositry.DeleteAsync(Product);
                return Ok(new ResponseApi(200));
            }
            catch (Exception ex) 
            {

                return BadRequest(new ResponseApi(200));
            }
        }
    }
}
