using ECommerce.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.BLL.Interfaces.Services
{
    public interface IImageService
    {
        Task<Result<string>> UploadImageAsync(Stream fileStream, string fileName, string folder);
    }
}
