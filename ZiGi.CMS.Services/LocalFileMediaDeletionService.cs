using ZiGi.CMS.Models;
using ZiGi.CMS.Models.DTOs;

namespace ZiGi.CMS.Services;

public class LocalFileMediaDeletionService(ISystemVariableService sysVarService) : IMediaDeletionService
{
    public Task<MediaDeletionResult> MarkDeleteMedia<TKey>(TKey id)
    {
        throw new NotImplementedException();
    }

    public Task<MediaDeletionResult> RevertDeleteMedia<TKey>(TKey id)
    {
        throw new NotImplementedException();
    }

    public Task<MediaDeletionResult> EraseMedia<TKey>(TKey id)
    {
        throw new NotImplementedException();
    }

    public async Task<IList<Media>> GetErasableMedia()
    {
        int markTime = await sysVarService.MaxMarkTimeout();
        
        throw new NotImplementedException();
    }
}