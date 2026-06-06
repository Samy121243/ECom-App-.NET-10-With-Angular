using E_Com.Core.Entities.Product;
using E_Com.Core.interfaces;
using E_Com.infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure.Repositry
{
    public class CategoryRepositry : GenericRepositry<Category>, ICategoryRepositry
    {
        public CategoryRepositry(AppDbContext context) : base(context)
        {

        }
    }
}
