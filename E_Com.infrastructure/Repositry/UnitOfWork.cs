using AutoMapper;
using E_Com.Core.interfaces;
using E_Com.Core.Services;
using E_Com.infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure.Repositry
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepositry categoryRepositry { get; }
        private readonly IMapper _mapper;
        private readonly IImageManagementService _service;
        public IPhotoRepositry photoRepositry { get; }
        public IProductRepositry productRepositry { get; }
        private readonly AppDbContext _Context;


        public UnitOfWork(AppDbContext context, IMapper mapper, IImageManagementService service)
        {
            _Context = context;
            _mapper = mapper;
            _service = service;
            categoryRepositry = new CategoryRepositry(context);
            productRepositry = new ProductRepositry(context, mapper, service);
            photoRepositry = new PhotoRepositry(context);
        }
       
    }
}
