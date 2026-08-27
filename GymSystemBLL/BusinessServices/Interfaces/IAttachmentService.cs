using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.BusinessServices.Interfaces
{
    public interface IAttachmentService
    {
        public string? UpLoad(string foldername, IFormFile file);
        public bool Delete(string filename, string folderName); 
           
    }
}
