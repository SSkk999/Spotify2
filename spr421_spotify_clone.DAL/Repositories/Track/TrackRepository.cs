using Microsoft.EntityFrameworkCore;
using spr421_spotify_clone.DAL.Entities;
using System.Xml.Linq;

namespace spr421_spotify_clone.DAL.Repositories.Track
{
    public class TrackRepository 
        : GenericRepository<TrackEntity>, ITrackRepository
    {
        private readonly AppDbContext _context;
 
        public TrackRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<TrackEntity> Tracks => GetAll();

        public IQueryable<TrackEntity> GetByGenre(string genre)
        {
            return _context.Tracks.Where(e => e.Genre.Name.ToLower() == genre.ToLower());
        }

        public IQueryable<TrackEntity> GetByTitle(string title)
        {
            return _context.Tracks.Where(e => e.Title.ToLower() == title.ToLower());
        }
        public TrackEntity GetById(string Id)
        {
            return _context.Tracks.FirstOrDefault(e => e.Id.ToLower() == Id.ToLower())!;
        }
    }
}
