using AutoMapper;
using E_Com.API.Helper;
using E_Com.Core.DTO;
using E_Com.Core.Entities.Product;
using E_Com.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : BaseController
    {
        public CategoryController(IUnitOfWork unit, IMapper mapper) : base(unit, mapper)
        {
        }

        [HttpGet("GetAll")]

        public async Task<IActionResult> get()
        {
            try
            {
                var category = await unitOfWork.categoryRepositry.GetAllAsync();
                if (category == null)
                {
                    return BadRequest(new ResponseApi(400));
                }
                return Ok(category);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            try
            {
                var Category = await unitOfWork.categoryRepositry.GetByIdAsync(id);
                if (Category == null)
                {
                    return BadRequest(new ResponseApi(400));
                }
                return Ok(Category);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("AddCategory")]
        public async Task<IActionResult> AddCategory(CategoryDTO categoryDTO)
        {
            try
            {
                var category = mapper.Map<Category>(categoryDTO);
                await unitOfWork.categoryRepositry.AddAsync(category);
                return Ok(new ResponseApi(200,"The Category has been added successfully"));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }


        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDTO updateCategoryDTO)
        {
            try
            {
                var Category = mapper.Map<Category>(updateCategoryDTO);
                await unitOfWork.categoryRepositry.UpdateAsync(Category);
                return Ok("The Category Updated Successfully");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
          
            
            }
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                await unitOfWork.categoryRepositry.DeleteAsync(id);
                return Ok("The Category Deleted Successfully");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
    }
}
