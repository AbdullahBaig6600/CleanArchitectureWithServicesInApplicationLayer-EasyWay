using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? EmployeeCode { get; set; }

    public string EmployeeFirstName { get; set; } = null!;

    public string EmployeeLastName { get; set; } = null!;

    public string EmployeeEmail { get; set; } = null!;

    public string? EmployeePhone { get; set; }

    public string? EmployeePhoneCountry { get; set; }

    public DateOnly? EmployeeDateOfBirth { get; set; }

    public string? EmployeeGender { get; set; }

    public string? EmployeeCnicPassport { get; set; }

    public string? EmployeeNationality { get; set; }

    public string? EmployeeMaritalStatus { get; set; }

    public string? EmployeeReligion { get; set; }

    public string? EmployeeCurrentAddress { get; set; }

    public string? EmployeePermanentAddress { get; set; }

    public int? DepartmentId { get; set; }

    public int? DesignationId { get; set; }

    public int? GradeId { get; set; }

    public int? ReportingManagerId { get; set; }

    public DateOnly? EmployeeDateOfJoining { get; set; }

    public string? EmploymentType { get; set; }

    public string? EmployeeStatus { get; set; }

    public string? EmployeeProbationPeriodMonths { get; set; }

    public DateOnly? EmployeeProbationEndDate { get; set; }

    public int? ShiftId { get; set; }

    public string? EmployeeCity { get; set; }

    public decimal? EmployeeSalary { get; set; }

    public decimal? EmployeeBasicSalary { get; set; }

    public decimal? EmployeeGrossSalary { get; set; }

    public string? EmployeeSalaryFrequency { get; set; }

    public string? EmployeeAllowances { get; set; }

    public string? EmployeeBenefits { get; set; }

    public string? EmployeeBankDetails { get; set; }

    public string? EmployeeFamilyMembers { get; set; }

    public string? EmployeeEmergencyContacts { get; set; }

    public string? EmployeeEmergencyContactName { get; set; }

    public string? EmployeeEmergencyContactPhone { get; set; }

    public string? EmployeeAcademicDetails { get; set; }

    public string? EmployeeWorkExperience { get; set; }

    public string? EmployeeDocuments { get; set; }

    public string? EmployeeWorkEmail { get; set; }

    public string? EmployeeUsername { get; set; }

    public string? EmployeeProfilePictureUrl { get; set; }

    public DateOnly? EmployeeResignationDate { get; set; }

    public DateOnly? EmployeeLastWorkingDate { get; set; }

    public bool? EmployeeProfileCompleted { get; set; }

    public DateOnly? EmployeeProfileCompletionDate { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
