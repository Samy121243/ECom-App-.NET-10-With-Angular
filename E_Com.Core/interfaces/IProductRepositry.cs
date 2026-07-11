using E_Com.Core.DTO;
using E_Com.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.Core.interfaces
{
    public interface IProductRepositry:IGenericRepositry<Product>
    {
        // for futuer
        Task<bool> AddAsync(AddProductDTO product);
        Task<bool> UpdateAsync(UpdatePrdDTO updateprdDTO);

        Task DeleteAsync(Product product);
    }
}
