using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class Company
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? CompanyShortCode { get; set; }

    public string? CompanyCountry { get; set; }

    public string? CompanyCity { get; set; }

    public string? CompanyAddress { get; set; }

    public string? CompanyWebsite { get; set; }

    public string? CompanyLogoUrl { get; set; }

    public string? CompanyOfficialEmail { get; set; }

    public string? CompanyOfficialPhone { get; set; }

    public string? CompanyIndustry { get; set; }

    public string? CompanyContactPersonName { get; set; }

    public string? CompanyContactPersonPhone { get; set; }

    public string? CompanyContactPersonEmail { get; set; }

    public string? CompanyContactPersonDesignation { get; set; }

    public string? CompanyCurrency { get; set; }

    public string? CompanyTimezone { get; set; }

    public string? CompanyTheme { get; set; }

    public string? CompanyLocations { get; set; }

    public string? CompanyProbationConfig { get; set; }

    public string? CompanyShowCauseConfig { get; set; }

    public string? CompanyAttendanceConfig { get; set; }

    public bool CompanySetupCompleted { get; set; }

    public bool CompanyGradeDecisionMade { get; set; }

    public bool CompanyGradeSystemEnabled { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
