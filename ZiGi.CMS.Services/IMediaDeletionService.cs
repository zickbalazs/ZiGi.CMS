using ZiGi.CMS.Models;
using ZiGi.CMS.Models.DTOs;

namespace ZiGi.CMS.Services;

public interface IMediaDeletionService
{
    Task<MediaDeletionResult> MarkDeleteMedia<TKey>(TKey id);
    Task<MediaDeletionResult> RevertDeleteMedia<TKey>(TKey id);
    Task<MediaDeletionResult> EraseMedia<TKey>(TKey id);
    Task<IList<Media>> GetErasableMedia();
}