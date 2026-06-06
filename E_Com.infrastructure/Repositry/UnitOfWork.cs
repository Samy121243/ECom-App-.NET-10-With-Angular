using E_Com.Core.interfaces;
using E_Com.infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure.Repositry
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepositry categoryRepositry { get; }

        public IPhotoRepositry photoRepositry { get; }
        public IProductRepositry productRepositry { get; }
        private readonly AppDbContext _Context;

        public UnitOfWork(AppDbContext context)
        {
            _Context = context;
            categoryRepositry = new CategoryRepositry(context);
            productRepositry = new ProductRepositry(context);
            photoRepositry = new PhotoRepositry(context);
        }
    }
}
