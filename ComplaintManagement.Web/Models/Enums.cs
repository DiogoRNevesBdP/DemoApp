using System;

namespace ComplaintManagement.Web.Models
{
    public enum TeamType
    {
        ValidationTeam = 1,
        LegalTeam = 2,
        AdministrativeTeam = 3
    }

    public enum UserRole
    {
        Admin = 1,
        ValidationTeamMember = 2,
        LegalTeamMember = 3,
        LegalManager = 4,
        AdministrativeTeamMember = 5
    }

    public enum ComplaintStatus
    {
        Imported = 1,
        UnderValidation = 2,
        UnderLegalAnalysis = 3,
        AwaitingManagerApproval = 4,
        ManagerApproved = 5,
        ManagerRejected = 6,
        UnderAdministrativeReview = 7,
        ResponseSent = 8,
        Closed = 9
    }
}
