using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.Core.interfaces
{
    public interface IUnitOfWork
    {
        public ICategoryRepositry categoryRepositry { get; }
        public IPhotoRepositry photoRepositry { get; }
        public IProductRepositry productRepositry { get; }
    }
}
