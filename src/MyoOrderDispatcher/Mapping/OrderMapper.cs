using System.Text.Json;
using MyoOrderDispatcher.Data;
using MyoOrderDispatcher.Models;

namespace MyoOrderDispatcher.Mapping;

/// <summary>
/// Maps a database <see cref="PendingOrder"/> row to the wire <see cref="MyoOrderPayload"/>.
/// Honors the formatting rules documented in myo-order-payload.jsonc:
/// dates as yyyy-MM-dd, eSSN dashes stripped, child arrays deserialized from JSON columns.
/// </summary>
public static class OrderMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static MyoOrderPayload ToPayload(PendingOrder o) => new()
    {
        MyOID = o.MyOID,

        QuickTELRequest = o.QuickTELRequest,
        RetrieveRecords = o.RetrieveRecords,
        OptiCheckPlus = o.OptiCheckPlus,
        SocialCanvassExport = o.SocialCanvassExport,
        SocialCanvassBundle = o.SocialCanvassBundle,
        HospitalCheck = o.HospitalCheck,
        PharmacyCheck = o.PharmacyCheck,
        HealthClinicCheck = o.HealthClinicCheck,
        ChiropracticCheck = o.ChiropracticCheck,
        DoctorCheck = o.DoctorCheck,
        XRayMRICheck = o.XRayMRICheck,
        OrthopedicCheck = o.OrthopedicCheck,
        DentalCheck = o.DentalCheck,
        ClinicalLaboratoriesCheck = o.ClinicalLaboratoriesCheck,
        MedicalCheckPlus = o.MedicalCheckPlus,
        NeurologyCheck = o.NeurologyCheck,
        CardiologyCheck = o.CardiologyCheck,
        OptometryCheck = o.OptometryCheck,
        PodiatryCheck = o.PodiatryCheck,
        PsychiatricCheck = o.PsychiatricCheck,
        PsychologyCheck = o.PsychologyCheck,
        EarNoseThroatCheck = o.EarNoseThroatCheck,
        PhysicalTherapyCheck = o.PhysicalTherapyCheck,
        PainManagementCheck = o.PainManagementCheck,
        MailOrderPharmacyCheck = o.MailOrderPharmacyCheck,
        DialysisCheck = o.DialysisCheck,
        UrologyCheck = o.UrologyCheck,
        GymCheck = o.GymCheck,
        Other = o.Other,
        OtherMedicalCanvasses = o.OtherMedicalCanvasses ?? "",
        Surveillance = o.Surveillance,
        AssetSearch = o.AssetSearch,
        PoliceReports = o.PoliceReports,
        SkipTrace = o.SkipTrace,
        BackgroundCheck = o.BackgroundCheck,
        Criminal = o.Criminal,
        Civil = o.Civil,
        OntellusRequest = o.OntellusRequest,
        Budget = o.Budget ?? "",
        SocialCanvassExportURLs = o.SocialCanvassExportURLs ?? "",

        ClientName = o.ClientName ?? "",
        ClientCompany = o.ClientCompany ?? "",
        Email = o.Email ?? "",
        ClientTitle = o.ClientTitle ?? "",
        ClientAddress = o.ClientAddress ?? "",
        ClientCity = o.ClientCity ?? "",
        ClientState = o.ClientState ?? "",
        ClientZip = o.ClientZip ?? "",
        ClientPhone = o.ClientPhone ?? "",
        ClientClaimNum = o.ClientClaimNum ?? "",
        ClientInsured = o.ClientInsured ?? "",
        ClientBPhone = o.ClientBPhone ?? "",
        ClientBEmail = o.ClientBEmail ?? "",
        ClientOther = o.ClientOther ?? "",
        ClientCoverage = o.ClientCoverage ?? "",

        DueDate = FormatDate(o.DueDate),
        ClaimantFirstName = o.ClaimantFirstName ?? "",
        ClaimantLastName = o.ClaimantLastName ?? "",
        ClaimantAlias = o.ClaimantAlias ?? "",
        ESSN = StripDashes(o.ESSN),
        EDOB = FormatDate(o.EDOB),
        ClaimantAddress = o.ClaimantAddress ?? "",
        ClaimantCity = o.ClaimantCity ?? "",
        ClaimantState = o.ClaimantState ?? "",
        ClaimantZip = o.ClaimantZip ?? "",
        ClaimantEmailAddress = o.ClaimantEmailAddress ?? "",
        ClaimantPhone = o.ClaimantPhone ?? "",
        ClaimantEmployer = o.ClaimantEmployer ?? "",
        ClaimantEAddress = o.ClaimantEAddress ?? "",
        ClaimantECity = o.ClaimantECity ?? "",
        ClaimantEState = o.ClaimantEState ?? "",
        ClaimantEZip = o.ClaimantEZip ?? "",
        ClaimantEPhone = o.ClaimantEPhone ?? "",
        ClaimantContact = o.ClaimantContact ?? "",
        ClaimantPosition = o.ClaimantPosition ?? "",
        ClaimantDOI = FormatDate(o.ClaimantDOI),
        ClaimantLast = FormatDate(o.ClaimantLast),
        ClaimantInjury = o.ClaimantInjury ?? "",
        ClaimantComments = o.ClaimantComments ?? "",

        ClaimantAliases = Deserialize<ClaimantAlias>(o.ClaimantAliases),
        ClaimantAddresses = Deserialize<ClaimantAddress>(o.ClaimantAddresses),
        IncludeProviders = Deserialize<Provider>(o.IncludeProviders),
        ExcludeProviders = Deserialize<Provider>(o.ExcludeProviders),
        FileRecords = Deserialize<FileRecord>(o.FileRecords),
    };

    private static string? FormatDate(DateTime? value)
        => value?.ToString("yyyy-MM-dd");

    private static string StripDashes(string? ssn)
        => string.IsNullOrEmpty(ssn) ? "" : ssn.Replace("-", "");

    private static List<T> Deserialize<T>(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
    }
}
