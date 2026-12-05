using App.DAL.DTO.AdminArea;
using Base.Contracts.DAL;

namespace App.Contracts.DAL.IAppRepositories;

public interface IEhakUnitTypeRepository: IEntityRepository<App.DAL.DTO.AdminArea.EhakUnitTypeDTO>, 
    IEhakUnitTypeCustomRepository<App.DAL.DTO.AdminArea.EhakUnitTypeDTO>
{
}

public interface IEhakUnitTypeCustomRepository<TEntity>
{
   Task<bool>DoesEhakUnitTypeExistByNameAsync(string name, bool noTracking = true);
   Task<Guid?>GetEhakUnitTypeIdAsync(string name, bool noTracking = true);
   Task<bool>DoesEhakUnitTypeExistByEhakCodeAsync(char ehakCode, bool noTracking = true);
   Task<bool> DoesEhakUnitTypeExistByNameAndEhakCodeAsync(string name, char ehakCode, bool noTracking = true);
   Task<IEnumerable<TEntity?>>GetAllEhakUnitTypesAsync(bool noIncludes = true, bool noTracking = true);
}