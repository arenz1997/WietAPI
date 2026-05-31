namespace WietAPI.Models.StoredProcedureResults
{
    public class PlayerSpResult
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime DOB { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? DriversLicense { get; set; }
        public string? Passport { get; set; }
        public int PrimaryAddressId { get; set; }
        public string? PrimaryStreetNumber { get; set; }
        public string PrimaryAddressLine1 { get; set; } = "";
        public string? PrimaryAddressLine2 { get; set; }
        public string PrimaryCity { get; set; } = "";
        public string? PrimaryState { get; set; }
        public string? PrimaryPostal { get; set; }
        public string PrimaryCountry { get; set; } = "";
        public int? AlternateAddressId { get; set; }
        public string? AlternateStreetNumber { get; set; }
        public string? AlternateAddressLine1 { get; set; }
        public string? AlternateAddressLine2 { get; set; }
        public string? AlternateCity { get; set; }
        public string? AlternateState { get; set; }
        public string? AlternatePostal { get; set; }
        public string? AlternateCountry { get; set; }
        public int? OfficeAddressId { get; set; }
        public string? OfficeStreetNumber { get; set; }
        public string? OfficeAddressLine1 { get; set; }
        public string? OfficeAddressLine2 { get; set; }
        public string? OfficeCity { get; set; }
        public string? OfficeState { get; set; }
        public string? OfficePostal { get; set; }
        public string? OfficeCountry { get; set; }
    }
}
