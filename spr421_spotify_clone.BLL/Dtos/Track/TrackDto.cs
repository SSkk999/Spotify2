using spr421_spotify_clone.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spr421_spotify_clone.BLL.Dtos.Track
{
    internal class TrackDto
    {
        public required string Title { get; set; }
        public string? Description { get; set; }

        public DateTime ReleaseDate { get; set; }

       
        public string Genre { get; set; }
        
    }
}
