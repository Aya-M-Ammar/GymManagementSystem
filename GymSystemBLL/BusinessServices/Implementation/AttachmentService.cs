using GymSystemBLL.BusinessServices.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IO.Enumeration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.BusinessServices.Implementation
{
    public class AttachmentService : IAttachmentService
    {

        private readonly string[] _allowedextention = { ".jpg", ".png", ".jpeg" };
        private readonly long maxlength = 5 * 1024 * 1025;//5M
        //private readonly IWebHostEnvironment _webHostEnvironment;

        //public AttachmentService(IWebHostEnvironment webHostEnvironment)
        //{
        //    _webHostEnvironment = webHostEnvironment;
        //}
        public string? UpLoad(string foldername, IFormFile file)
        {
            try
            {
                if (foldername is null || file is null || file.Length == 0) return null;
                if (file.Length > maxlength) return null;
                var extention = Path.GetExtension(file.FileName).ToLower();
                
                if (!_allowedextention.Contains(extention)) return null;

                //var FolderPath = Path.Combine(_webHostEnvironment.webRootPath, "images", foldername);
                var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", foldername);

                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }
               
                var filename = Guid.NewGuid().ToString() + extention;
                var fullpath = Path.Combine(FolderPath, filename);
                using var filestream = new FileStream(fullpath, FileMode.Create);
                file.CopyTo(filestream);
                return filename;
            }
            catch (Exception ex)
            {
                return ($"Fail {ex}");

            }
        }
        public bool Delete(string filename, string folderName)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(folderName)) return false;
            //var path = Path.Combine(_webHostEnvironment.webRootPath, "images", folderName, filename);
           var path=Path.Combine(Path.GetDirectoryName(filename),"images",filename);
            if (File.Exists(path))
            {
                File.Delete(path);
                return true;
            }
            return false;
        }


    }
}
