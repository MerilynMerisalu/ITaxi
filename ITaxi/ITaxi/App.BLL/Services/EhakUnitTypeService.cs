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
using System.Reflection;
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
            var dict = new Dictionary<string, char>();
            var processedTypeCodes = new HashSet<char>();
            string? municipalityNameEn = null;
            string? municipalityNameEst = null;
            string addressUrl = "https://gsavalik.envir.ee/geoserver/ehak/wfs" +
             "?service=WFS&version=1.1.0" +
             "&request=GetFeature" +
             "&typeName=ehak:omavalitsuste_piirid,ehak:asustusyksuste_piirid" +
             "&outputFormat=application/json&propertyName=ehak_kood,tyyp";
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
            if (features is not JArray|| features.HasValues == false)
            {
                _logger.LogError("Invalid EHAK API response: features array is missing, invalid or empty.");
                importResult.Success = false;
                importResult.ApiError = true;
                return importResult;
            }
            addressUrl = "https://teenus.maaamet.ee/ows/ajakohane-haldusjaotus?service=WFS&version=2.0.0&typeNames=ms:omavalitsus_pind,ms:asustus_pind&count=10000&propertyName=(TYYP,OKOOD)(TYYP,AKOOD)&request=GetFeature";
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

            var typeCodes = result.Descendants(resultNamespace + "TYYP");
            if (typeCodes != null)
            {
                foreach (var typeElement in typeCodes)
                {
                    string typeElementValue = typeElement.Value.Trim();
                    if (char.TryParse(typeElementValue, out char parsedTypeCode) == false)
                    {
                        _logger.LogError($"Invalid EHAK API response: invalid TYYP value: {typeElementValue}.");
                        importResult.Success = false;
                        importResult.ApiError = true;
                        return importResult;

                    }
                    var unitElement = typeElement!.Parent!;
                    var ehakCodeElement = unitElement?.Element(resultNamespace + "AKOOD");
                    if (ehakCodeElement == null)
                    {
                        ehakCodeElement = unitElement?.Element(resultNamespace + "OKOOD");
                    }
                    string? unitEhakCode = ehakCodeElement?.Value.Trim();
                    if (string.IsNullOrWhiteSpace(unitEhakCode))
                    {
                        _logger.LogError("Invalid EHAK API response: missing or empty unit EHAK code.");
                        importResult.Success = false;
                        importResult.ApiError= true;
                        return importResult;
                    }
                    var exists = dict.Any(kvp => kvp.Key.Equals(unitEhakCode) && kvp.Value.Equals(parsedTypeCode));
                    if (exists)
                    {
                        continue;
                    }
                    else
                    {
                       bool wasAdded = dict.TryAdd(unitEhakCode, parsedTypeCode);
                        if (wasAdded == false)
                        {
                            _logger.LogError("Invalid EHAK API response: conflicting type codes for the same unit EHAK code.");
                            importResult.Success = false;
                            importResult.ApiError = true;
                            return importResult;
                        }
                    }
                }
            }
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
                    var featureEhakCode = props?["ehak_kood"]?.Value<string>();

                    if (string.IsNullOrWhiteSpace(featureEhakCode))
                    {
                        _logger.LogError("Invalid EHAK API response: missing or empty ehak_kood");
                        importResult.ApiError = true;
                        importResult.Success= false;
                        return importResult;
                    }
                    bool typeCodeFound = dict.TryGetValue(featureEhakCode.Trim(), out char ehakUnitTypeCode);
                    if (typeCodeFound == false)
                    {
                        _logger.LogError($"No EHAK type code found for unit {featureEhakCode}.");
                        importResult.Success = false;
                        importResult.ApiError= true;
                        return importResult;
                    }
                    var type = props["tyyp"]?.Value<string>();
                    if (string.IsNullOrWhiteSpace(type))
                    {
                        _logger.LogError("Invalid EHAK API response: missing or empty tyyp.");
                        importResult.Success = false;
                        importResult.ApiError = true;
                        return importResult;
                    }

                    type = type.Trim();
                   

                    
                  var typeDto = new App.BLL.DTO.AdminArea.EhakUnitTypeDTO();
                  var isNewType = processedTypeCodes.Add(ehakUnitTypeCode);
                    if (!isNewType)
                    {
                        continue;
                    }
                    var exists = await DoesEhakUnitTypeExistByNameAndEhakCodeAsync(name: type, ehakCode: ehakUnitTypeCode);
                    Debug.WriteLine(type);
                    Debug.WriteLine(ehakUnitTypeCode);
                    if (exists == false)
                    {
                        typeDto.Id = Guid.NewGuid();
                        typeDto.EhakUnitTypeName = new LangStr();
                        typeDto.EhakUnitTypeName.SetTranslation(type, "et-EE");
                        typeDto.EhakUnitTypeCode = ehakUnitTypeCode;
                        typeDto.DataOrigin = Enum.Enum.DataOrigin.Api;
                        typeDto.CreatedBy = "System";
                        typeDto.CreatedAt = DateTime.UtcNow;
                        typeDto.UpdatedBy = "System";
                        typeDto.UpdatedAt = DateTime.UtcNow;
                        _appBLL.EhakUnitTypes.Add(typeDto);
                        await _appBLL.SaveChangesAsync();
                    }


                   
                   
                    }
                    
                    
                }
            importResult.Success = true;
            importResult.ApiError = false;
            return importResult;

        }
           
        }
    }

