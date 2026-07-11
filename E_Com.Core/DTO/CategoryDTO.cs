using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.Core.DTO
{
    public record CategoryDTO(string Name,string Description);
    public record UpdateCategoryDTO(string Name,string Description,int Id);
}
