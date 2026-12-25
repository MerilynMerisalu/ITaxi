
using App.BLL.DTO.Identity;
using App.Contracts.BLL;
using App.Contracts.BLL.Services;
using App.Contracts.DAL.IAppRepositories;
using App.Enum.Enum;
using Base.BLL;
using Base.Contracts.Mappers;
using PersonalIdentifierCode;

namespace App.BLL.Services;

public class AppUserService : BaseEntityService<App.BLL.DTO.Identity.AppUser,
    App.DAL.DTO.Identity.AppUser, IAppUserRepository>, IAppUserService
{
    private const int MinimumRegistrationAge = 18;

    public AppUserService(
        IAppUserRepository repository,
        IMapper<AppUser, DAL.DTO.Identity.AppUser> mapper)
        : base(repository, mapper)
    {
    }

    public async Task<IEnumerable<AppUser>> GetAllAppUsersOrderedByLastNameAsync(
        bool noTracking = true)
    {
        return (await Repository.GetAllAppUsersOrderedByLastNameAsync(noTracking))
            .Select(e => Mapper.Map(e))!;
    }

    public IEnumerable<AppUser> GetAllAppUsersOrderedByLastName(
        bool noTracking = true)
    {
        return Repository.GetAllAppUsersOrderedByLastName(noTracking)
            .Select(e => Mapper.Map(e))!;
    }

    public async Task<AppUser> GettingAppUserByAppUserIdAsync(
        Guid appUserId,
        bool noTracking = true,
        bool noIncludes = false)
    {
        return Mapper.Map(
            await Repository.FirstOrDefaultAsync(
                appUserId, noTracking, noIncludes))!;
    }

    public bool ValidateUsersDateOfBirthIsEarlierThanToday(DateTime dateOfBirth)
    {
        return BirthDateValidator.ValidateDateOfBirth(dateOfBirth: dateOfBirth);
    }

    public bool ValidateAge(DateTime dateOfBirth)
    {
        return BirthDateValidator.ValidateAge(dateOfBirth: dateOfBirth, minimumAge: MinimumRegistrationAge);
        
    }

    public bool ValidateUsersGender(
        Gender chosenGender,
        int genderFromPersonalIdentifierCode)
    {
        return chosenGender switch
        {
            Gender.Female => genderFromPersonalIdentifierCode % 2 == 0,
            Gender.Male => genderFromPersonalIdentifierCode % 2 != 0,
            Gender.Custom => true,
            _ => false
        };
    }

    public bool ValidateUsersChosenDateOfBirth(
        DateOnly chosenDateOfBirth,
        DateOnly dateOfBirthFromPersonalIdentifierCode)
    {
        return chosenDateOfBirth == dateOfBirthFromPersonalIdentifierCode;
    }
}