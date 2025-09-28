using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spr421_spotify_clone.BLL.Dtos.Track
{
    public class UpdateTrackDto
    {
        [Required(ErrorMessage = "Поле 'Id' є обов'зяковим")]
        public required string Id { get; set; }
        [Required(ErrorMessage = "Ім'я жанру є обов'язковим")]
        [MinLength(3, ErrorMessage = "Повинно бути мінімум 3 символи")]
        public required string Title { get; set; }
    }
}
