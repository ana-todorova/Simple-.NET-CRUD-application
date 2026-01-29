using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KOLOK2_FINAL.Models
{
    public class AddToStoreModel
    {
        public AddToStoreModel() { 
            albums = new List<Album>();
        }
        public int albumId { get; set; }
        public int storeId { get; set; }
        public string storeName { get; set; }
        public ICollection<Album> albums { get; set; }
    }
}