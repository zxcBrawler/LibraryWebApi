using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryWebAPI.Controller;

[Authorize]
public class BasicController : ControllerBase
{
    /// <summary>
    /// 
    /// </summary>
    /// <exception cref="UnauthorizedAccessException"></exception>
    /// <exception cref="FormatException"></exception>
    protected string EmployeeNumber
    {
        get
        {
            var employeeNumber = User.FindFirstValue(ClaimTypes.Authentication);
            if (string.IsNullOrEmpty(employeeNumber))
            {
                throw new UnauthorizedAccessException("You are not allowed to access this method.");
            }
            return employeeNumber;
        }
    }
}