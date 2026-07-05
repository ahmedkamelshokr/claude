-- Assumed Orders table: one column per MyO payload attribute (flat), with child
-- collections stored as JSON. ID is the PK; Status drives the scan.
-- Adjust types/lengths to your real data before deploying.

IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE dbo.Orders;
GO

CREATE TABLE dbo.Orders
(
    ID                        BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    Status                    NVARCHAR(20)  NOT NULL CONSTRAINT DF_Orders_Status DEFAULT N'Pending',

    MyOID                     NVARCHAR(20)  NULL,

    -- Order options
    QuickTELRequest           BIT NOT NULL DEFAULT 0,
    RetrieveRecords           BIT NOT NULL DEFAULT 0,
    OptiCheckPlus             BIT NOT NULL DEFAULT 0,
    SocialCanvassExport       BIT NOT NULL DEFAULT 0,
    SocialCanvassBundle       BIT NOT NULL DEFAULT 0,
    HospitalCheck             BIT NOT NULL DEFAULT 0,
    PharmacyCheck             BIT NOT NULL DEFAULT 0,
    HealthClinicCheck         BIT NOT NULL DEFAULT 0,
    ChiropracticCheck         BIT NOT NULL DEFAULT 0,
    DoctorCheck               BIT NOT NULL DEFAULT 0,
    XRayMRICheck              BIT NOT NULL DEFAULT 0,
    OrthopedicCheck           BIT NOT NULL DEFAULT 0,
    DentalCheck               BIT NOT NULL DEFAULT 0,
    ClinicalLaboratoriesCheck BIT NOT NULL DEFAULT 0,
    MedicalCheckPlus          BIT NOT NULL DEFAULT 0,
    NeurologyCheck            BIT NOT NULL DEFAULT 0,
    CardiologyCheck           BIT NOT NULL DEFAULT 0,
    OptometryCheck            BIT NOT NULL DEFAULT 0,
    PodiatryCheck             BIT NOT NULL DEFAULT 0,
    PsychiatricCheck          BIT NOT NULL DEFAULT 0,
    PsychologyCheck           BIT NOT NULL DEFAULT 0,
    EarNoseThroatCheck        BIT NOT NULL DEFAULT 0,
    PhysicalTherapyCheck      BIT NOT NULL DEFAULT 0,
    PainManagementCheck       BIT NOT NULL DEFAULT 0,
    MailOrderPharmacyCheck    BIT NOT NULL DEFAULT 0,
    DialysisCheck             BIT NOT NULL DEFAULT 0,
    UrologyCheck              BIT NOT NULL DEFAULT 0,
    GymCheck                  BIT NOT NULL DEFAULT 0,
    [Other]                   BIT NOT NULL DEFAULT 0,
    OtherMedicalCanvasses     NVARCHAR(MAX) NULL,
    Surveillance              BIT NOT NULL DEFAULT 0,
    AssetSearch               BIT NOT NULL DEFAULT 0,
    PoliceReports             BIT NOT NULL DEFAULT 0,
    SkipTrace                 BIT NOT NULL DEFAULT 0,
    BackgroundCheck           BIT NOT NULL DEFAULT 0,
    Criminal                  BIT NOT NULL DEFAULT 0,
    Civil                     BIT NOT NULL DEFAULT 0,
    OntellusRequest           BIT NOT NULL DEFAULT 0,
    Budget                    NVARCHAR(100) NULL,
    SocialCanvassExportURLs   NVARCHAR(500) NULL,

    -- Requestor
    ClientName                NVARCHAR(255) NULL,
    ClientCompany             NVARCHAR(255) NULL,
    Email                     NVARCHAR(255) NULL,
    ClientTitle               NVARCHAR(255) NULL,
    ClientAddress             NVARCHAR(255) NULL,
    ClientCity                NVARCHAR(255) NULL,
    ClientState               NVARCHAR(2)   NULL,
    ClientZip                 NVARCHAR(5)   NULL,
    ClientPhone               NVARCHAR(20)  NULL,
    ClientClaimNum            NVARCHAR(100) NULL,
    ClientInsured             NVARCHAR(255) NULL,
    ClientBPhone              NVARCHAR(20)  NULL,
    ClientBEmail              NVARCHAR(255) NULL,
    ClientOther               NVARCHAR(MAX) NULL,
    ClientCoverage            NVARCHAR(255) NULL,

    -- Claimant
    DueDate                   DATE          NULL,
    ClaimantFirstName         NVARCHAR(255) NULL,
    ClaimantLastName          NVARCHAR(255) NULL,
    ClaimantAlias             NVARCHAR(MAX) NULL,
    ESSN                      NVARCHAR(11)  NULL,
    EDOB                      DATE          NULL,
    ClaimantAddress           NVARCHAR(255) NULL,
    ClaimantCity              NVARCHAR(255) NULL,
    ClaimantState             NVARCHAR(2)   NULL,
    ClaimantZip               NVARCHAR(5)   NULL,
    ClaimantEmailAddress      NVARCHAR(255) NULL,
    ClaimantPhone             NVARCHAR(20)  NULL,
    ClaimantEmployer          NVARCHAR(255) NULL,
    ClaimantEAddress          NVARCHAR(255) NULL,
    ClaimantECity             NVARCHAR(255) NULL,
    ClaimantEState            NVARCHAR(2)   NULL,
    ClaimantEZip              NVARCHAR(5)   NULL,
    ClaimantEPhone            NVARCHAR(20)  NULL,
    ClaimantContact           NVARCHAR(255) NULL,
    ClaimantPosition          NVARCHAR(255) NULL,
    ClaimantDOI               DATE          NULL,
    ClaimantLast              DATE          NULL,
    ClaimantInjury            NVARCHAR(MAX) NULL,
    ClaimantComments          NVARCHAR(MAX) NULL,

    -- Child collections, stored as JSON arrays matching the payload shape
    ClaimantAliases           NVARCHAR(MAX) NULL,
    ClaimantAddresses         NVARCHAR(MAX) NULL,
    IncludeProviders          NVARCHAR(MAX) NULL,
    ExcludeProviders          NVARCHAR(MAX) NULL,
    FileRecords               NVARCHAR(MAX) NULL,

    -- Tracking (written by the dispatcher)
    SentAt                    DATETIME2(3)  NULL,
    ResponseId                NVARCHAR(100) NULL,
    ErrorMessage              NVARCHAR(MAX) NULL,
    CreatedAt                 DATETIME2(3)  NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- Speeds up the per-run scan for pending rows.
CREATE INDEX IX_Orders_Status ON dbo.Orders (Status) INCLUDE (ID);
GO
