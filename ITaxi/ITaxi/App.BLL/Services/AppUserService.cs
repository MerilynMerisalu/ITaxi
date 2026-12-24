
using App.BLL.DTO.Identity;
using App.Contracts.BLL;
using App.Contracts.BLL.Services;
using App.Contracts.DAL.IAppRepositories;
using App.Enum.Enum;
using Base.BLL;
using Base.Contracts.Mappers;

namespace App.BLL.Services;

public class AppUserService : BaseEntityService<App.BLL.DTO.Identity.AppUser, App.DAL.DTO.Identity.AppUser, IAppUserRepository>,
    IAppUserService
{
    public AppUserService(IAppUserRepository repository, IMapper<AppUser, DAL.DTO.Identity.AppUser> mapper) : base(repository, mapper)
    {
    }

   

    public async Task<IEnumerable<AppUser>> GetAllAppUsersOrderedByLastNameAsync(bool noTracking = true)
    {
        return (await Repository.GetAllAppUsersOrderedByLastNameAsync(noTracking)).Select(e => Mapper.Map(e))!;
    }

    public IEnumerable<AppUser> GetAllAppUsersOrderedByLastName(bool noTracking = true)
    {
        return Repository.GetAllAppUsersOrderedByLastName(noTracking).Select(e => Mapper.Map(e))!;
    }

    public async Task<AppUser> GettingAppUserByAppUserIdAsync(Guid appUserId, bool noTracking = true, bool noIncludes = false)
    {
        return Mapper.Map(await Repository.FirstOrDefaultAsync(appUserId, noTracking, noIncludes))!;
    }

    public bool ValidateUsersDateOfBirthIsEarlierThanToday(DateTime dateOfBirth)
    {
        var dateOfToday = DateTime.Today;
        bool result = dateOfBirth <= dateOfToday;
        return result;
    }

   

    public bool ValidateUsersGender(Gender chosenGender, int genderFromPersonalIdentifierCode)
    {
        if (chosenGender == Gender.Female)
        {
            if (genderFromPersonalIdentifierCode % 2 == 0)

                return true;
            else
                return false;

        }

        else if (chosenGender == Gender.Male)
        {
            if (genderFromPersonalIdentifierCode % 2 != 0 )
            {
                return true;
            }
            else
                return false;
        }

        else if (chosenGender == Gender.Custom)
            return true;
        else
            return false;
    }

    public  bool ValidateChosenDateOfBirth(DateOnly personalIdentifierDateOfBirth, DateOnly selectedDateOfBirth)
    {
        var result = _appBLL.AppUsers.ValidateUsersChosenDateOfBirth(
         chosenDateOfBirth: selectedDateOfBirth, dateOfBirthFromPersonalIdentifierCode: personalIdentifierDateOfBirth);
        return result;
    }
    public static bool ValidateChosenGender(int personalIdentifierCodeGender, Gender selectedGender)
    {

        var result = _appBLL.AppUsers.ValidateUsersGender(genderFromPersonalIdentifierCode: personalIdentifierCodeGender, chosenGender: selectedGender);
        return result;
    }

    public bool ValidateUsersChosenDateOfBirth(DateOnly dateOfBirthFromPersonalIdentifierCode, DateOnly chosenDateOfBirth)
    {
        return dateOfBirthFromPersonalIdentifierCode == chosenDateOfBirth;
    }
}