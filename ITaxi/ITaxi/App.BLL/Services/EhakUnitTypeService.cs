using App.BLL.DTO;
using App.BLL.DTO.AdminArea;
using App.Contracts.BLL;
using App.Contracts.BLL.ImportResults;
using App.Contracts.BLL.Services;
using App.Contracts.DAL.IAppRepositories;
using App.DAL.DTO.AdminArea;
using App.DAL.EF.Repositories;
using Base.BLL;
using Base.Contracts.Mappers;
using Base.Domain;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml.Linq;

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

        public async Task<Guid?> GetEhakUnitTypeIdAsync(string name, bool noTraking = true)
        {
            return await Repository.GetEhakUnitTypeIdAsync(name: name, noTracking: noTraking);
        }

        public async Task<EhakImportResult> ImportingUnitTypeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var importResult = new EhakImportResult();
            string? municipalityNameEn = null;
            string? municipalityNameEst = null;
            string addressUrl = "https://gsavalik.envir.ee/geoserver/ehak/wfs" +
             "?service=WFS&version=1.1.0" +
             "&request=GetFeature" +
             "&typeName=ehak:omavalitsuste_piirid" +
             "&outputFormat=application/json";
            var res = await client.GetAsync(addressUrl);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogError($"EHAK unavailable. Status: {res.StatusCode}");
                importResult.Success = false;
                return importResult;
            }
            var jsonResult = await res.Content.ReadAsStringAsync();
            var root = JObject.Parse(jsonResult);
            var features = root["features"];
            if (features != null)
            {
                foreach (var feature in features)
                {
                    var props = feature["properties"] as JObject;
                    if (props == null)
                    {
                        _logger.LogError("Invalid EHAK API response. Feature without properties encountered.");
                        importResult.ApiError = true;
                        importResult.Success = false;
                        return importResult;
                    }

                    var type = props["tyyp"]?.Value<string>();
                    type!.Replace(type[0], Char.ToUpper(type[0])).Trim().ToUpperInvariant();

                    addressUrl = "https://teenus.maaamet.ee/ows/ajakohane-haldusjaotus?service=WFS&version=2.0.0&typeNames=ms:omavalitsus_pind,ms:asustus_pind&count=10000&propertyName=(TYYP)(TYYP)&request=GetFeature";
                    res = await client.GetAsync(addressUrl);
                    if (!res.IsSuccessStatusCode)
                    {
                        importResult.Success = false;
                        _logger.LogError($"EHAK unavailable. Status: {res.StatusCode}");
                        return importResult;
                    }
                    var ehakCodeResult = await res.Content.ReadAsStringAsync();
                    var result = XDocument.Parse(ehakCodeResult);
                    if (result.Root == null)
                    {
                        _logger.LogError("Invalid EHAK API response: root element is missing.");
                        importResult.Success = false;
                        importResult.ApiError = true;
                        return importResult;
                    }
                    var resultNamespace = result.Root.GetNamespaceOfPrefix("ms");
                    if (resultNamespace == null)
                    {
                        _logger.LogError("Invalid EHAK API response: namespace prefix 'ms' was not found.");
                        importResult.Success = false;
                        importResult.ApiError = true;
                        return importResult;
                    }
                    var typeCodes = result.Descendants(resultNamespace + "TYYP")
                        .Select(e => e.Value.Trim()).Distinct().ToList();
                    char ehakUnitTypeCode;
                    switch (type.ToUpperInvariant().Trim())
                    {
                        case "VALD":
                            ehakUnitTypeCode = '1';
                            break;
                        case "LINN":
                            ehakUnitTypeCode = '4';
                            break;

                        default:
                            _logger.LogError("Unsupported EHAK unit type: {Type}", type);
                            importResult.Success = false;
                            importResult.ApiError = false;
                            return importResult;
                    }
                    
                    var typeDto = new App.BLL.DTO.AdminArea.EhakUnitTypeDTO();
                    var exists = await DoesEhakUnitTypeExistByNameAndEhakCodeAsync(name: type, ehakCode: ehakUnitTypeCode);

                    if (!exists)
                    {
                        typeDto.Id = Guid.NewGuid();
                        typeDto.EhakUnitTypeName = new LangStr();
                        typeDto.EhakUnitTypeCode = ehakUnitTypeCode;
                        typeDto.DataOrigin = Enum.Enum.DataOrigin.Api;
                        typeDto.CreatedBy = "System";
                        typeDto.CreatedAt = DateTime.UtcNow;
                        typeDto.UpdatedBy = "System";
                        typeDto.UpdatedAt = DateTime.UtcNow;
                    }

                    const string TRANSLATIONADDRESS = "https://klassifikaatorid.stat.ee/item/stat.ee/079ed389-81f0-4171-8442-d8cf7412cdb7/5/report/se.classification-version-data/json";
                    res = await client.GetAsync(TRANSLATIONADDRESS);
                    if (!res.IsSuccessStatusCode)
                    {
                        importResult.Success = false;
                        _logger.LogError($"EHAK unavailable. Status: {res.StatusCode}");
                        return importResult;
                    }


                    var jsonTranslationResult = await res.Content.ReadAsStringAsync();
                    var rootTranslation = JObject.Parse(jsonTranslationResult);
                    var translationFeatures = rootTranslation["Items"];
                    if (translationFeatures == null)
                    {
                        importResult.Success = false;
                        importResult.ApiError = true;
                        _logger.LogError("Translation features is null");
                        return importResult;
                    }
                        municipalityNameEst = translationFeatures?[0]?["Label"]?["et-EE"]?.Value<string>();
                        municipalityNameEn = translationFeatures?[0]?["Label"]?["en-GB"]?.Value<string>(); 
                        typeDto.EhakUnitTypeName.SetTranslation(municipalityNameEst!, "et-EE");
                        typeDto.EhakUnitTypeName.SetTranslation(municipalityNameEn!, "en-GB");
                        _appBLL.EhakUnitTypes.Add(typeDto);
                        await _appBLL.SaveChangesAsync();
                   
                    }
                    
                    
                }
            importResult.Success = true;
            importResult.ApiError = false;
            return importResult;

        }
           
        }
    }

