using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.Core.Entities
{
    public class BaseEntity<T>
    {
        public T Id { get; set; }
    }
}
