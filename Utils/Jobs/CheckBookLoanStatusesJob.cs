using Coravel.Invocable;
using LibraryWebAPI.Domain.Service;

namespace LibraryWebAPI.Utils.Jobs;

public class CheckBookLoanStatusesJob(IBookLoanStatusCheckService bookLoanStatusCheckService ,ILogger<CheckBookLoanStatusesJob> logger) : IInvocable
{
    public async Task Invoke()
    {
        logger.LogInformation("Daily scheduled check on book loans started (runs every day st 00:00 AM)");
        await bookLoanStatusCheckService.CheckStatuses();
        logger.LogInformation("Daily scheduled check on book loans finished (runs every day st 00:00 AM)");
    }
}