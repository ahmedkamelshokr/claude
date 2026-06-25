using System.Text.Json.Serialization;

namespace MyoOrderDispatcher.Models;

/// <summary>
/// Mirrors myo-order-payload.jsonc — the body of POST /api/integrations/myo/orders.
/// Property names are C#-idiomatic; JSON keys are pinned with [JsonPropertyName].
/// </summary>
public sealed class MyoOrderPayload
{
    [JsonPropertyName("myOID")] public string? MyOID { get; set; }

    // Order options — at least one must be true (server-enforced).
    [JsonPropertyName("quickTELRequest")] public bool QuickTELRequest { get; set; }
    [JsonPropertyName("retrieveRecords")] public bool RetrieveRecords { get; set; }
    [JsonPropertyName("optiCheckPlus")] public bool OptiCheckPlus { get; set; }
    [JsonPropertyName("socialCanvassExport")] public bool SocialCanvassExport { get; set; }
    [JsonPropertyName("socialCanvassBundle")] public bool SocialCanvassBundle { get; set; }
    [JsonPropertyName("hospitalCheck")] public bool HospitalCheck { get; set; }
    [JsonPropertyName("pharmacyCheck")] public bool PharmacyCheck { get; set; }
    [JsonPropertyName("healthClinicCheck")] public bool HealthClinicCheck { get; set; }
    [JsonPropertyName("chiropracticCheck")] public bool ChiropracticCheck { get; set; }
    [JsonPropertyName("doctorCheck")] public bool DoctorCheck { get; set; }
    [JsonPropertyName("xRayMRICheck")] public bool XRayMRICheck { get; set; }
    [JsonPropertyName("orthopedicCheck")] public bool OrthopedicCheck { get; set; }
    [JsonPropertyName("dentalCheck")] public bool DentalCheck { get; set; }
    [JsonPropertyName("clinicalLaboratoriesCheck")] public bool ClinicalLaboratoriesCheck { get; set; }
    [JsonPropertyName("medicalCheckPlus")] public bool MedicalCheckPlus { get; set; }
    [JsonPropertyName("neurologyCheck")] public bool NeurologyCheck { get; set; }
    [JsonPropertyName("cardiologyCheck")] public bool CardiologyCheck { get; set; }
    [JsonPropertyName("optometryCheck")] public bool OptometryCheck { get; set; }
    [JsonPropertyName("podiatryCheck")] public bool PodiatryCheck { get; set; }
    [JsonPropertyName("psychiatricCheck")] public bool PsychiatricCheck { get; set; }
    [JsonPropertyName("psychologyCheck")] public bool PsychologyCheck { get; set; }
    [JsonPropertyName("earNoseThroatCheck")] public bool EarNoseThroatCheck { get; set; }
    [JsonPropertyName("physicalTherapyCheck")] public bool PhysicalTherapyCheck { get; set; }
    [JsonPropertyName("painManagementCheck")] public bool PainManagementCheck { get; set; }
    [JsonPropertyName("mailOrderPharmacyCheck")] public bool MailOrderPharmacyCheck { get; set; }
    [JsonPropertyName("dialysisCheck")] public bool DialysisCheck { get; set; }
    [JsonPropertyName("urologyCheck")] public bool UrologyCheck { get; set; }
    [JsonPropertyName("gymCheck")] public bool GymCheck { get; set; }
    [JsonPropertyName("other")] public bool Other { get; set; }
    [JsonPropertyName("otherMedicalCanvasses")] public string OtherMedicalCanvasses { get; set; } = "";
    [JsonPropertyName("surveillance")] public bool Surveillance { get; set; }
    [JsonPropertyName("assetSearch")] public bool AssetSearch { get; set; }
    [JsonPropertyName("policeReports")] public bool PoliceReports { get; set; }
    [JsonPropertyName("skipTrace")] public bool SkipTrace { get; set; }
    [JsonPropertyName("backgroundCheck")] public bool BackgroundCheck { get; set; }
    [JsonPropertyName("criminal")] public bool Criminal { get; set; }
    [JsonPropertyName("civil")] public bool Civil { get; set; }
    [JsonPropertyName("ontellusRequest")] public bool OntellusRequest { get; set; }
    [JsonPropertyName("budget")] public string Budget { get; set; } = "";
    [JsonPropertyName("socialCanvassExportURLs")] public string SocialCanvassExportURLs { get; set; } = "";

    // Requestor information.
    [JsonPropertyName("clientName")] public string ClientName { get; set; } = "";
    [JsonPropertyName("clientCompany")] public string ClientCompany { get; set; } = "";
    [JsonPropertyName("email")] public string Email { get; set; } = "";
    [JsonPropertyName("clientTitle")] public string ClientTitle { get; set; } = "";
    [JsonPropertyName("clientAddress")] public string ClientAddress { get; set; } = "";
    [JsonPropertyName("clientCity")] public string ClientCity { get; set; } = "";
    [JsonPropertyName("clientState")] public string ClientState { get; set; } = "";
    [JsonPropertyName("clientZip")] public string ClientZip { get; set; } = "";
    [JsonPropertyName("clientPhone")] public string ClientPhone { get; set; } = "";
    [JsonPropertyName("clientClaimNum")] public string ClientClaimNum { get; set; } = "";
    [JsonPropertyName("clientInsured")] public string ClientInsured { get; set; } = "";
    [JsonPropertyName("clientBPhone")] public string ClientBPhone { get; set; } = "";
    [JsonPropertyName("clientBEmail")] public string ClientBEmail { get; set; } = "";
    [JsonPropertyName("clientOther")] public string ClientOther { get; set; } = "";
    [JsonPropertyName("clientCoverage")] public string ClientCoverage { get; set; } = "";

    // Claimant information.
    [JsonPropertyName("dueDate")] public string? DueDate { get; set; }
    [JsonPropertyName("claimantFirstName")] public string ClaimantFirstName { get; set; } = "";
    [JsonPropertyName("claimantLastName")] public string ClaimantLastName { get; set; } = "";
    [JsonPropertyName("claimantAlias")] public string ClaimantAlias { get; set; } = "";
    [JsonPropertyName("eSSN")] public string ESSN { get; set; } = "";
    [JsonPropertyName("eDOB")] public string? EDOB { get; set; }
    [JsonPropertyName("claimantAddress")] public string ClaimantAddress { get; set; } = "";
    [JsonPropertyName("claimantCity")] public string ClaimantCity { get; set; } = "";
    [JsonPropertyName("claimantState")] public string ClaimantState { get; set; } = "";
    [JsonPropertyName("claimantZip")] public string ClaimantZip { get; set; } = "";
    [JsonPropertyName("claimantEmailAddress")] public string ClaimantEmailAddress { get; set; } = "";
    [JsonPropertyName("claimantPhone")] public string ClaimantPhone { get; set; } = "";
    [JsonPropertyName("claimantEmployer")] public string ClaimantEmployer { get; set; } = "";
    [JsonPropertyName("claimantEAddress")] public string ClaimantEAddress { get; set; } = "";
    [JsonPropertyName("claimantECity")] public string ClaimantECity { get; set; } = "";
    [JsonPropertyName("claimantEState")] public string ClaimantEState { get; set; } = "";
    [JsonPropertyName("claimantEZip")] public string ClaimantEZip { get; set; } = "";
    [JsonPropertyName("claimantEPhone")] public string ClaimantEPhone { get; set; } = "";
    [JsonPropertyName("claimantContact")] public string ClaimantContact { get; set; } = "";
    [JsonPropertyName("claimantPosition")] public string ClaimantPosition { get; set; } = "";
    [JsonPropertyName("claimantDOI")] public string? ClaimantDOI { get; set; }
    [JsonPropertyName("claimantLast")] public string? ClaimantLast { get; set; }
    [JsonPropertyName("claimantInjury")] public string ClaimantInjury { get; set; } = "";
    [JsonPropertyName("claimantComments")] public string ClaimantComments { get; set; } = "";

    // Child collections.
    [JsonPropertyName("claimantAliases")] public List<ClaimantAlias> ClaimantAliases { get; set; } = new();
    [JsonPropertyName("claimantAddresses")] public List<ClaimantAddress> ClaimantAddresses { get; set; } = new();
    [JsonPropertyName("includeProviders")] public List<Provider> IncludeProviders { get; set; } = new();
    [JsonPropertyName("excludeProviders")] public List<Provider> ExcludeProviders { get; set; } = new();
    [JsonPropertyName("fileRecords")] public List<FileRecord> FileRecords { get; set; } = new();
}

public sealed class ClaimantAlias
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("dob")] public string? Dob { get; set; }
    [JsonPropertyName("ssn")] public string? Ssn { get; set; }
}

public sealed class ClaimantAddress
{
    [JsonPropertyName("address")] public string Address { get; set; } = "";
    [JsonPropertyName("city")] public string City { get; set; } = "";
    [JsonPropertyName("state")] public string State { get; set; } = "";
    [JsonPropertyName("zipCode")] public string ZipCode { get; set; } = "";
}

public sealed class Provider
{
    [JsonPropertyName("providerName")] public string ProviderName { get; set; } = "";
    [JsonPropertyName("providerAddress")] public string ProviderAddress { get; set; } = "";
    [JsonPropertyName("city")] public string City { get; set; } = "";
    [JsonPropertyName("state")] public string State { get; set; } = "";
    [JsonPropertyName("phone")] public string Phone { get; set; } = "";
}

public sealed class FileRecord
{
    [JsonPropertyName("fileName")] public string FileName { get; set; } = "";
    [JsonPropertyName("newFileName")] public string NewFileName { get; set; } = "";
    [JsonPropertyName("fileSize")] public long FileSize { get; set; }
    [JsonPropertyName("contentType")] public string ContentType { get; set; } = "";
    [JsonPropertyName("fileDate")] public byte[] FileDate { get; set; } = Array.Empty<byte>();
}
