using System.ComponentModel;

namespace LibraryWebAPI.Model.Enum;

public enum BookLoanStatusEnum
{
    [Description("Выдана")]
    Active, 
    [Description("Возвращена")]
    Returned,  
    [Description("Просрочена")]
    Overdue,  
    [Description("Утеряна")]
    Lost           
}