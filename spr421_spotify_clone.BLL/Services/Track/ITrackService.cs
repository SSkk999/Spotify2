using spr421_spotify_clone.BLL.Dtos.Track;

namespace spr421_spotify_clone.BLL.Services.Track
{
    public interface ITrackService
    {
        Task<ServiceResponse> CreateAsync(CreateTrackDto dto, string audioFilePath);

        Task<ServiceResponse> UpdateAsync(UpdateTrackDto dto);

        Task<ServiceResponse> DeleteAsync(string id);

        Task<ServiceResponse> GetByTitleAsync(string Title);

        Task<ServiceResponse> GetByGenreAsync(string genre);
    }
}
