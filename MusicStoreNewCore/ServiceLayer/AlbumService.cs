using ApplicationCore.BusinessObjects;
using MusicStoreNewCore.BusinessObjects;
using MusicStoreNewCore.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStoreNewCore.ServiceLayer
{
    public class AlbumService : MusicStoreNewBaseService
    {
        private DAOAlbum _daoAlbum;

        public AlbumService()
        {
            _daoAlbum = new DAOAlbum(_connectionString);
        }

        public List<Album> GetAlbumByCriteria(AlbumSearchCriteria albumSearchCriteria, ref int totalRecords)
        {
            return _daoAlbum.GetAlbumByCriteria(albumSearchCriteria, ref totalRecords);
        }

        public OperationStatus SetAlbumRecord(ref Album album)
        {
            return _daoAlbum.SetAlbumRecord(ref album);
        }

        public OperationStatus SoftDeleteAlbum( int albumId, Guid callerUserId)
        {
           return _daoAlbum.SoftDeleteAlbum(albumId, callerUserId);
        }

        public Album GetAlbumDetailsById(int albumId)
        {
            AlbumSearchCriteria criteria = new AlbumSearchCriteria();
            criteria.AlbumToSearch.AlbumId = albumId;
            int totalRecords = 0;
            List<Album> listAlbums = GetAlbumByCriteria(criteria, ref totalRecords);
            return listAlbums.Count > 0 ? listAlbums[0] : new Album();
        }

        public Album GetAlbumDetailsByTitle(String Title)
        {
            AlbumSearchCriteria criteria = new AlbumSearchCriteria();
            criteria.AlbumToSearch.Title = Title;
            int totalRecords = 0;
            List<Album> listAlbums = GetAlbumByCriteria(criteria, ref totalRecords);
            return listAlbums.Count > 0 ? listAlbums[0] : new Album();
        }
    }
}
