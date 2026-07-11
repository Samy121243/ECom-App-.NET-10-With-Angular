using AutoMapper;
using E_Com.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected readonly IUnitOfWork unitOfWork;
        protected readonly IMapper mapper;
        public BaseController(IUnitOfWork unit,IMapper mapper)
        {
            this.unitOfWork = unit;
            this.mapper = mapper;
        }
    }
}
