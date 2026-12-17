using ApplicationCore.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStoreNewCore.BusinessObjects
{
    public class Album
    {
        public int AlbumId { get; set; }
        public string GenreName { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public ActiveInactiveStatus IsActive { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }

        public Album()
        {
            AlbumId = Helper.IntErrorValue;
            GenreName = string.Empty;
            Title = string.Empty;
            Price = Helper.DecimalErrorValue;
            IsActive = ActiveInactiveStatus.Unknown;
            CreatedBy = Guid.Empty;
            CreatedDate = DateTime.MinValue;
            UpdatedBy = Guid.Empty;
            UpdatedDate = DateTime.MinValue;
        }
    }


    public class AlbumSearchCriteria
    {
        public Album AlbumToSearch { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public AlbumSearchCriteria()
        {
            this.AlbumToSearch = new Album();
            PageIndex = 1;
            PageSize = 25;
        }
    }
}
