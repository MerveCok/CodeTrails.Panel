namespace CodeTrails.Core.Business;

public interface ICurrentUserService
{
    public int GetUserId();
    public string GetEmail();
    //public int GetCompanyId();
    //public string GetCompanyType();
    //public bool GetIsB2B();
    //public bool GetIsAgency();
    //int? GetAgencyForBooking();
    //int GetChannelForBooking();
    //int? GetUserIdForBooking();
    //bool GetIsAdmin();
}
