namespace ZiGi.CMS.Services;

public interface ISystemVariableService
{
    void SystemInit();
    Task<int> MaxMarkTimeout();
}