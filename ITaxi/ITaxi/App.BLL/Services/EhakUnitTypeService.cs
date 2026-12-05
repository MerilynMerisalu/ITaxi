using App.Contracts.BLL;
using App.Contracts.BLL.ImportResults;
using App.Contracts.BLL.Services;
using App.Contracts.DAL.IAppRepositories;
using AutoMapper;
using Base.BLL;
using Base.Contracts.Mappers;
using Base.Domain;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;
using Base.Resources.Base.Domain;
using App.BLL.DTO.AdminArea;
namespace App.BLL.Services
{
    public class EhakUnitTypeService : BaseEntityService<App.BLL.DTO.AdminArea.EhakUnitTypeDTO, DAL.DTO.AdminArea.EhakUnitTypeDTO,
        IEhakUnitTypeRepository>, IEhakUnitTypeService
    {
        public readonly IAppBLL _appBLL;
        public readonly ILogger<EhakUnitTypeService> _logger;
        public readonly IHttpClientFactory _httpClientFactory;

        public EhakUnitTypeService(IEhakUnitTypeRepository repository, IMapper<DTO.AdminArea.EhakUnitTypeDTO, DAL.DTO.AdminArea.EhakUnitTypeDTO> mapper, IAppBLL appBLL, ILogger<EhakUnitTypeService> logger, IHttpClientFactory httpClientFactory) : base(repository, mapper)
        {
            _appBLL = appBLL;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> DoesEhakUnitTypeExistByEhakCodeAsync(char ehakCode, bool noTracking = true)
        {
            return await Repository.DoesEhakUnitTypeExistByEhakCodeAsync(ehakCode: ehakCode);
        }

        public async Task<bool> DoesEhakUnitTypeExistByNameAndEhakCodeAsync(string name, char ehakCode, bool noTracking = true)
        {
            return await Repository.DoesEhakUnitTypeExistByNameAndEhakCodeAsync(name: name, ehakCode: ehakCode);
        }

        public async Task<bool> DoesEhakUnitTypeExistByNameAsync(string name, bool noTracking = true)
        {
            var result = await Repository.DoesEhakUnitTypeExistByNameAsync(name: name, noTracking: noTracking);
            return result;
        }

        public async Task<IEnumerable<EhakUnitTypeDTO?>> GetAllEhakUnitTypesAsync(bool noIncludes = true, bool noTracking = true)
        {
            return (await Repository.GetAllEhakUnitTypesAsync(noIncludes: noIncludes, noTracking: noTracking)).Select(e => Mapper.Map(e));
        }

        public async Task<Guid?> GetEhakUnitTypeIdAsync(string name, bool noTraking = true)
        {
            return await Repository.GetEhakUnitTypeIdAsync(name: name, noTracking: noTraking);
        }

        public async Task ImportingUnitTypeAsync()
        {
            Dictionary<string, char> values = new Dictionary<string, char>();
            values.Add("Vald", '1');
            values.Add("Alev", '3');
            values.Add("Linn", '4');
            values.Add("Omavalitsuse sisene linn", '5');
            values.Add("Linnaosa", '6');
            values.Add("Alevik", '7');
            values.Add("Küla", '8');
            
            foreach (var item in values)
            {
                var typeDto = new EhakUnitTypeDTO()
                {
                    Id = Guid.NewGuid(),
                    DataOrigin = Enum.Enum.DataOrigin.Manual,
                    EhakUnitTypeName = new LangStr(),
                    EhakUnitTypeCode = item.Value,
                    CreatedBy = Common.System,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedBy = Common.System,
                    UpdatedAt = DateTime.UtcNow,

                };

                switch (item.Value)
                {
                    case '1':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("Rural municipality", "en-GB");
                        break;
                    case '3':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("Town", "en-GB");
                        break;
                    case '4':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("City", "en-GB");
                        break;
                    case '5':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("City as a settlement unit");
                        break;

                    case '6':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("City district", "en-GB");
                        break;
                    case '7':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("Small town", "en-GB");
                        break;
                    case '8':
                        typeDto.EhakUnitTypeName.SetTranslation(item.Key, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation("Village", "en-GB");
                        break;
                    default:
                        break;
                }
                _appBLL.EhakUnitTypes.Add(typeDto);
            }
            await _appBLL.SaveChangesAsync();
        }
    }
}
