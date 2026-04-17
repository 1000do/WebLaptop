using Application.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IMasterDataService
    {
        Task<List<MasterDataDto>> GetCategoriesAsync();
        Task<List<MasterDataDto>> GetTypesAsync();
        Task<List<MasterDataDto>> GetColorsAsync();
        Task<List<MasterDataDto>> GetCpusAsync();
    }
}
