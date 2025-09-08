//using EmployeeModelPackage;

//namespace UserManagement.Models.Abstract
//{
//    public interface UserManagementIL
//    {
//        List<RegisterModel> GetEmployeeList();
//    }
//}


using EmployeeModelPackage;

public interface UserManagementIL
{
    RegisterModel GetRegistrationDetails(string UserName, string Password);

    // Add this if missing:
    bool SaveEmployee(RegisterModel model);
    bool IsUserExists(string UserName);
}

