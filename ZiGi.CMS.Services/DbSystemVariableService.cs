using Microsoft.EntityFrameworkCore;
using ZiGi.CMS.Data;
using ZiGi.CMS.Models;

namespace ZiGi.CMS.Services;

public class DbSystemVariableService(ContentContext ctx) : ISystemVariableService
{
    public void SystemInit()
    {
        throw new NotImplementedException();
    }

    public async Task<int> MaxMarkTimeout()
    {
        SystemVariables var = await ctx.Vars.FirstAsync(x => x.Name == "MAX_MARK_TIMEOUT");
        if (var.VarType != SystemVariableType.Number)
            throw new InvalidCastException("The value for MAX_MARK_TIMEOUT is not set as a number!");
        return int.Parse(var.Value);
    }
}