using E_Com.Core.interfaces;
using E_Com.Core.Services;
using E_Com.infrastructure.Data;
using E_Com.infrastructure.Repositry;
using E_Com.infrastructure.Repositry.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure
{
    public static class infrastructureRegisteration
    {
        public static IServiceCollection infrastructureConfigration(this IServiceCollection services,IConfiguration configuration)
        {
            //services.AddTransient   نستخدمها لو مفيش عمليه حفظ زى ارسال رساله
            //services.AddScoped هنا بستخدمها لو فيه عمليه حفظ مؤقته زى فى EF 
            //services.AddSingleton  لو عايزين نشغل حاجه مره واحده وتفضل شغاله طول عمر التطبيق


            services.AddScoped(typeof(IGenericRepositry<>),typeof(GenericRepositry<>));
            //services.AddScoped<ICategoryRepositry, CategoryRepositry>();
            //services.AddScoped<IProductRepositry, ProductRepositry>();
            //services.AddScoped<IPhotoRepositry, PhotoRepositry>();

            services.AddSingleton<IImageManagementService, ManagementService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddDbContext<AppDbContext>(op =>
            {
                op.UseSqlServer(configuration.GetConnectionString("cs"));
            });
            return services;
        }
    }
}
