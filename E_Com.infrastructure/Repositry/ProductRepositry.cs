using AutoMapper;
using E_Com.Core.DTO;
using E_Com.Core.Entities.Product;
using E_Com.Core.interfaces;
using E_Com.Core.Services;
using E_Com.infrastructure.Data;
using E_Com.infrastructure.Repositry.Service;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure.Repositry
{
    public class ProductRepositry : GenericRepositry<Product>, IProductRepositry
    {
        private readonly AppDbContext context;
        private readonly IMapper _Mapper;
        private readonly IImageManagementService _service;


        public ProductRepositry(AppDbContext context,IMapper mapper,IImageManagementService service) : base(context)
        {
            this.context = context;
            this._Mapper = mapper;
            this._service = service;
        }

        public async Task<bool> AddAsync(AddProductDTO productDto)
        {
            if (productDto == null) return false;
            var product = _Mapper.Map<Product>(productDto);
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();
            var ImagePath = await _service.AddImageAsync(productDto.Photo, productDto.Name);

            var PhotoImagePath = ImagePath.Select(path => new Photo
            {
                ImageName = path
                ,
                ProductId = product.Id,
            }).ToList();

            await context.Photos.AddRangeAsync(PhotoImagePath);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(UpdatePrdDTO updateprdDTO)
        {
            if(updateprdDTO is null)
            {
                return false;
            }
            var FindPrd = await context.Products.Include(m => m.Category)
                .Include(m => m.Photos)
                .FirstOrDefaultAsync(m => m.Id == updateprdDTO.Id);

            if(FindPrd is null)
            {
                return false;
            }
            _Mapper.Map(updateprdDTO, FindPrd);
            var FindPhoto = await context.Photos.Where(m => m.ProductId == updateprdDTO.Id).ToListAsync();

            foreach(var item in FindPhoto)
            {
                _service.DeleteImageAsync(item.ImageName);
            }
            context.Photos.RemoveRange(FindPhoto);

            var ImagePath = await _service.AddImageAsync(updateprdDTO.Photo, updateprdDTO.Name);

            var Photo = ImagePath.Select(path => new Photo
            { ImageName = path,
              ProductId = updateprdDTO.Id,
            }).ToList();

           await context.Photos.AddRangeAsync(Photo);
            await context.SaveChangesAsync();
            return true;
        }


        public async Task DeleteAsync(Product product)
        {
            var Photo = await context.Photos.Where(p => p.ProductId == product.Id).ToListAsync();
            foreach (var item in Photo)
            {
                _service.DeleteImageAsync(item.ImageName);
            }

            context.Products.Remove(product);
            await context.SaveChangesAsync();
        }
    }
}
