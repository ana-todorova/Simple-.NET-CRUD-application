using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KOLOK2_FINAL.Models
{
    public class Artist
    {
        [Key]
        public int ArtistId { get; set; }
        [Required]
        [Display(Name = "Artist Name")]
        public string Name { get; set; }
    }
}