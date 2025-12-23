using EnterpriseTaskManagement.Data.Constants;

namespace EnterpriseTaskManagement.Services.Constants;

public static class RoleConstants
{
    public const string Admin = Data.Constants.RoleConstants.Admin;
    public const string Manager = Data.Constants.RoleConstants.Manager;
    public const string User = Data.Constants.RoleConstants.User;

    public static readonly string[] AllRoles = Data.Constants.RoleConstants.AllRoles;
}
