using MusicStoreNewCore.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MusicStoreNew.Models
{
    public class AlbumModel
    {
        public List<Album> ListOfAlbums { get; set; }
        public Album album { get; set; }
        public int TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public AlbumModel()
        {
            this.ListOfAlbums = new List<Album>();
            this.album = new Album();
        }
    }
}