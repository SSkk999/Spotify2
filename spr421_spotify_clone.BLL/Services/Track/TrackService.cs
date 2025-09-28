using AutoMapper;
using Microsoft.EntityFrameworkCore;
using spr421_spotify_clone.BLL.Dtos.Track;
using spr421_spotify_clone.BLL.Services.Storage;
using spr421_spotify_clone.DAL.Entities;
using spr421_spotify_clone.DAL.Repositories.Genre;
using spr421_spotify_clone.DAL.Repositories.Track;
using System.Net;

namespace spr421_spotify_clone.BLL.Services.Track
{
    public class TrackService : ITrackService
    {
        private readonly ITrackRepository _trackRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IStorageService _storageService;
        private readonly IMapper _mapper;

        public TrackService(ITrackRepository trackRepository, IMapper mapper, IGenreRepository genreRepository, IStorageService storageService)
        {
            _trackRepository = trackRepository;
            _mapper = mapper;
            _genreRepository = genreRepository;
            _storageService = storageService;
        }

        public async Task<ServiceResponse> CreateAsync(CreateTrackDto dto, string audioFilePath)
        {
            var entity = _mapper.Map<TrackEntity>(dto);

            var genre = await _genreRepository.GetByIdAsync(dto.GenreId);

            if(genre == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Жанр з id '{dto.GenreId}' не знайдено"
                };
            }

            entity.Genre = genre;

            var fileName = await _storageService.SaveAudioFileAsync(dto.AudioFile, audioFilePath);

            if(fileName == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Не вдалося зберегти файл"
                };
            }

            entity.AudioUrl = fileName;
            await _trackRepository.CreateAsync(entity);

            return new ServiceResponse
            {
                Message = $"Трек '{entity.Title}' додано"
            };
        }
        public async Task<ServiceResponse> UpdateAsync(UpdateTrackDto dto)
        {
            var entity = _trackRepository.GetById(dto.Id);

            if(entity == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Не вдалося знайти трек"
                };
            }
            entity = _mapper.Map(dto,entity);

            _trackRepository.UpdateAsync(entity);
            return new ServiceResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Назву оновлено",
               

            };
        }

        public async Task<ServiceResponse> DeleteAsync(string id)
        {
            var entity = _trackRepository.GetById(id);

            if (entity == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Не вдалося знайти трек"
                };
            }
            _trackRepository.DeleteAsync(entity);

            return new ServiceResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Трек під id {id} видалено",
            };
        }

        public async Task<ServiceResponse> GetByTitleAsync(string Title)
        {
            var entity = _trackRepository.GetByTitle(Title).Include(e=>e.Genre);

           

            if (entity == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Не вдалося знайти трек"
                };
            }

            var dto = _mapper.Map<List<TrackDto>>(entity);

            return new ServiceResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Трек знайдено",
                Payload = dto
            };
            

        }

        public async Task<ServiceResponse> GetByGenreAsync(string genre)
        {
            var entity = _trackRepository.GetByGenre(genre).Include(e => e.Genre);
            if (entity == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Не вдалося знайти трек"
                };
            }

            var dto = _mapper.Map<List<TrackDto>>(entity);

            return new ServiceResponse
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Трек знайдено",
                Payload = dto
            };
        }
    }
}
