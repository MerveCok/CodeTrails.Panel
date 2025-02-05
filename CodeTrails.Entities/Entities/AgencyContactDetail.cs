namespace CodeTrails.Entities
{
    public class AgencyContactDetail
    {
        public int AgencyId { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? MobilePhoneNumber { get; set; }
        public string? OtherPublicDetails { get; set; }
        public string? OtherPrivateDetails { get; set; }
        public string? AgencyLogoPath { get; set; }
        public virtual Agency Agency { get; set; }
    }
}
