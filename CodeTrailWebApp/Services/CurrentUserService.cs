using System.Security.Claims;
using CodeTrails.Core.Business;


namespace CodeTrailWebApp.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _contextAccessor;

    public CurrentUserService(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;
    }

    public int GetUserId() => GetClaim(ClaimTypes.NameIdentifier);

    public string GetEmail() => GetStringClaim(ClaimTypes.Email);

    public string Name => GetStringClaimName(ClaimTypes.Name);

    //public int GetCompanyId() => GetClaim(ClaimNames.CompanyId);

    //public bool GetIsAgency()
    //{
    //    if (!CurrentUser().Identity.IsAuthenticated)
    //    {
    //        return false;
    //    }

    //    if (!CurrentUser().IsInRole(RoleNames.Agency))
    //    {
    //        return false;
    //    }

    //    return true;
    //}

    //public string GetCompanyType() => GetStringClaim(ClaimNames.CompanyType);

    //public bool GetIsB2B()
    //{
    //    if (CurrentUser().Identity.IsAuthenticated &&
    //        (CurrentUser().IsInRole(RoleNames.Vendor) || CurrentUser().IsInRole(RoleNames.Agency)))
    //    {
    //        return true;
    //    }

    //    return false;
    //}

    //public int? GetAgencyForBooking()
    //{
    //    return this.GetIsB2B() ? this.GetCompanyId() : null;
    //}

    //public int GetChannelForBooking()
    //{
    //    if (this.GetIsB2B())
    //    {
    //        return 2; //B2B
    //    }
    //    else
    //    {
    //        return 1; //B2C 
    //    }
    //}

    //public int? GetUserIdForBooking()
    //{
    //    if (_contextAccessor.HttpContext.User.Identity.IsAuthenticated)
    //    {
    //        return GetUserId();
    //    }
    //    else
    //    {
    //        return null;
    //    }
    //}

    //public bool GetIsAdmin()
    //{
    //    if (!CurrentUser().Identity.IsAuthenticated)
    //    {
    //        return false;
    //    }

    //    if (!CurrentUser().IsInRole(RoleNames.Admin))
    //    {
    //        return false;
    //    }

    //    return true;
    //}


    private ClaimsPrincipal CurrentUser()
    {
        if (_contextAccessor?.HttpContext?.User == null)
        {
            throw new Exception("Claim not found");
        }

        return _contextAccessor?.HttpContext?.User;
    }

    private int GetClaim(string claimName)
    {
        if (CurrentUser() is null || !_contextAccessor.HttpContext.User.Identity.IsAuthenticated)
        {
            return -1;
        }

        var stringResult = CurrentUser().FindFirst(claimName)?.Value;
        if (int.TryParse(stringResult, out var result))
        {
            return result;
        }

        return -1;
        throw new Exception("Claim not found");
    }

    private string GetStringClaim(string claimName)
    {
        var result = CurrentUser().FindFirst(claimName).Value;
        if (string.IsNullOrEmpty(result))
        {
            throw new Exception("Claim not found");
        }

        return result;
    }


    private string GetStringClaimName(string claimName)
    {
        var result = CurrentUser().FindFirst(claimName).Value;
        if (string.IsNullOrEmpty(result))
        {
            return ""; //TODO:Kurgu düzenlenecek, problem yaratabilir.
            throw new Exception("Claim not found");
        }

        return result;
    }
}
