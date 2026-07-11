using E_Com.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure.Repositry.Service
{
    public class ManagementService : IImageManagementService
    {
        private readonly IFileProvider _provider;

        public ManagementService(IFileProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<string>> AddImageAsync(IFormFileCollection Files, string src)
        {
            var SaveImageSrc = new List<string>();
            var ImageDirectory = Path.Combine("wwwroot", "Images", src);
            if (Directory.Exists(ImageDirectory) is not true)
            {
                Directory.CreateDirectory(ImageDirectory);
            }
            foreach (var File in Files)
            {
                if(File.Length > 0)
                {
                    var ImageName = File.FileName;
                    var ImageSrc = $"Images/{src}/{ImageName}";

                    var root = Path.Combine(ImageDirectory, ImageName);

                    using (FileStream stream = new FileStream(root,FileMode.Create))
                    {
                        await File.CopyToAsync(stream);
                    }
                    SaveImageSrc.Add(ImageSrc);
                }
            }
            return SaveImageSrc;
        }

        public void DeleteImageAsync(string src)
        {
            var info = _provider.GetFileInfo(src);
            var root = info.PhysicalPath;

            File.Delete(path:root);
        }
    }
}
