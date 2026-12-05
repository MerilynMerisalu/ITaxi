using App.Contracts.DAL.IAppRepositories;
using App.DAL.DTO.AdminArea;
using App.Domain;
using Base.Contracts.Mappers;
using Base.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class EhakUnitTypeRepository: BaseEntityRepository<App.DAL.DTO.AdminArea.EhakUnitTypeDTO, 
    App.Domain.EhakUnitType, AppDbContext>, IEhakUnitTypeRepository
{
    public EhakUnitTypeRepository(AppDbContext dbContext, 
        IMapper<EhakUnitTypeDTO, EhakUnitType> mapper) : base(dbContext, mapper)
    {
    }

    public async Task<bool> DoesEhakUnitTypeExistByEhakCodeAsync(char ehakCode, bool noTracking = true)
    {
        var res = await RepoDbSet.AnyAsync(e => e.EhakUnitTypeCode.Equals(ehakCode));
        return res;
    }

    public async Task<bool> DoesEhakUnitTypeExistByNameAndEhakCodeAsync(string name, char ehakCode, bool noTracking = true)
    {
        var translations = await RepoDbContext.Translations.ToListAsync();
        var exists = translations.Any(t => t.Value.Equals(name));
        var result = await RepoDbSet.AnyAsync(e => e.EhakUnitTypeCode.Equals(ehakCode) &&
        e.EhakUnitTypeName.Translations!.Any(e => e.Value.Equals(name)));
        return exists && result ? true : false;
    }

    public async Task<bool> DoesEhakUnitTypeExistByNameAsync(string name, bool noTracking = true)
    {
        var translations = await RepoDbContext.Translations.ToListAsync();
        var translation = translations.FirstOrDefault(t => t.Value.Equals(name)) ;
        return translation!= null ? true : false;
    }

    public async Task<IEnumerable<EhakUnitTypeDTO?>> GetAllEhakUnitTypesAsync(bool noIncludes = true, bool noTracking = true)
    {
        var result = await CreateQuery(noIncludes: noIncludes, noTracking: noTracking).ToListAsync();
        return result.Select(e => Mapper.Map(e)).ToList();
    }

    public async Task<Guid?> GetEhakUnitTypeIdAsync(string name, bool noTracking = true)
    {
        var translations = await RepoDbContext.Translations.ToListAsync();
        var translationId = translations.Where(t => t.Value.Equals(name))
            .Select(t => t.Id);
        var ehakUnitTypeId = (await CreateQuery(noTracking: noTracking, noIncludes: false)
            .Where(e => e.EhakUnitTypeName.Translations.Any(t => t.Value.Equals(name))).Select(e => (Guid?)e.Id).FirstOrDefaultAsync());
        return ehakUnitTypeId;
    }

    protected override IQueryable<EhakUnitType> CreateQuery(bool noTracking = true,
        bool noIncludes = false, bool showDeleted = false, bool showIgnored = false)
    {
        var query = base.CreateQuery(noTracking, noIncludes, showDeleted, showIgnored);
        if (!noIncludes)
            query = query.Include(e => e.EhakUnitTypeName)
                         .ThenInclude(t => t.Translations);
        return query;
    }
}