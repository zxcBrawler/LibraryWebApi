using System.ComponentModel;

namespace LibraryWebAPI.Model.Enum;

public enum TypeRoleEnum
{
    [Description("Администратор")]
    Admin,
    [Description("Сотрудник")]
    Employee,
    [Description("Клиент")]
    Customer
}