namespace MyoOrderDispatcher.Data;

/// <summary>
/// One row of the Orders table. Scalar payload attributes map 1:1 to columns;
/// the child collections are stored as JSON text columns and deserialized by the mapper.
/// Property names match column names (Dapper maps case-insensitively).
/// </summary>
public sealed class PendingOrder
{
    public long ID { get; set; }
    public string Status { get; set; } = "";

    public string? MyOID { get; set; }

    // Order options.
    public bool QuickTELRequest { get; set; }
    public bool RetrieveRecords { get; set; }
    public bool OptiCheckPlus { get; set; }
    public bool SocialCanvassExport { get; set; }
    public bool SocialCanvassBundle { get; set; }
    public bool HospitalCheck { get; set; }
    public bool PharmacyCheck { get; set; }
    public bool HealthClinicCheck { get; set; }
    public bool ChiropracticCheck { get; set; }
    public bool DoctorCheck { get; set; }
    public bool XRayMRICheck { get; set; }
    public bool OrthopedicCheck { get; set; }
    public bool DentalCheck { get; set; }
    public bool ClinicalLaboratoriesCheck { get; set; }
    public bool MedicalCheckPlus { get; set; }
    public bool NeurologyCheck { get; set; }
    public bool CardiologyCheck { get; set; }
    public bool OptometryCheck { get; set; }
    public bool PodiatryCheck { get; set; }
    public bool PsychiatricCheck { get; set; }
    public bool PsychologyCheck { get; set; }
    public bool EarNoseThroatCheck { get; set; }
    public bool PhysicalTherapyCheck { get; set; }
    public bool PainManagementCheck { get; set; }
    public bool MailOrderPharmacyCheck { get; set; }
    public bool DialysisCheck { get; set; }
    public bool UrologyCheck { get; set; }
    public bool GymCheck { get; set; }
    public bool Other { get; set; }
    public string? OtherMedicalCanvasses { get; set; }
    public bool Surveillance { get; set; }
    public bool AssetSearch { get; set; }
    public bool PoliceReports { get; set; }
    public bool SkipTrace { get; set; }
    public bool BackgroundCheck { get; set; }
    public bool Criminal { get; set; }
    public bool Civil { get; set; }
    public bool OntellusRequest { get; set; }
    public string? Budget { get; set; }
    public string? SocialCanvassExportURLs { get; set; }

    // Requestor.
    public string? ClientName { get; set; }
    public string? ClientCompany { get; set; }
    public string? Email { get; set; }
    public string? ClientTitle { get; set; }
    public string? ClientAddress { get; set; }
    public string? ClientCity { get; set; }
    public string? ClientState { get; set; }
    public string? ClientZip { get; set; }
    public string? ClientPhone { get; set; }
    public string? ClientClaimNum { get; set; }
    public string? ClientInsured { get; set; }
    public string? ClientBPhone { get; set; }
    public string? ClientBEmail { get; set; }
    public string? ClientOther { get; set; }
    public string? ClientCoverage { get; set; }

    // Claimant.
    public DateTime? DueDate { get; set; }
    public string? ClaimantFirstName { get; set; }
    public string? ClaimantLastName { get; set; }
    public string? ClaimantAlias { get; set; }
    public string? ESSN { get; set; }
    public DateTime? EDOB { get; set; }
    public string? ClaimantAddress { get; set; }
    public string? ClaimantCity { get; set; }
    public string? ClaimantState { get; set; }
    public string? ClaimantZip { get; set; }
    public string? ClaimantEmailAddress { get; set; }
    public string? ClaimantPhone { get; set; }
    public string? ClaimantEmployer { get; set; }
    public string? ClaimantEAddress { get; set; }
    public string? ClaimantECity { get; set; }
    public string? ClaimantEState { get; set; }
    public string? ClaimantEZip { get; set; }
    public string? ClaimantEPhone { get; set; }
    public string? ClaimantContact { get; set; }
    public string? ClaimantPosition { get; set; }
    public DateTime? ClaimantDOI { get; set; }
    public DateTime? ClaimantLast { get; set; }
    public string? ClaimantInjury { get; set; }
    public string? ClaimantComments { get; set; }

    // Child collections, stored as JSON (nvarchar(max)).
    public string? ClaimantAliases { get; set; }
    public string? ClaimantAddresses { get; set; }
    public string? IncludeProviders { get; set; }
    public string? ExcludeProviders { get; set; }
    public string? FileRecords { get; set; }
}
