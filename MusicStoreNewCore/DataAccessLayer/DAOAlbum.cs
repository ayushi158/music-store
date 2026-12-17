using ApplicationCore.DataAccess;
using MusicStoreNewCore.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using ApplicationCore.BusinessObjects;

namespace MusicStoreNewCore.DataAccessLayer
{
    public class DAOAlbum : DAOApplicationContact
    {
        public DAOAlbum()
        {
        }
        public DAOAlbum(string connectionString)
            :base(connectionString) { }

        public List<Album> GetAlbumByCriteria(AlbumSearchCriteria albumSearchCriteria, ref int totalRecords)
        {
            List<Album> listAlbums = new List<Album>();
            DbCommand dbCommand = base.AppDatabase.GetStoredProcCommand("[dbo].[GetAlbumFiltered]");

            int returnValue = 0;
            try
            {
                Album criteria = albumSearchCriteria.AlbumToSearch;
                base.AddIntParameter(ref dbCommand, "@AlbumId", criteria.AlbumId);
                base.AddStringParameter(ref dbCommand, "@GenreName", criteria.GenreName);
                base.AddStringParameter(ref dbCommand, "@Title", criteria.Title);
                base.AddDecimalParameter(ref dbCommand, "@Price", criteria.Price);
                base.AddIntParameter(ref dbCommand, "@PageIndex", albumSearchCriteria.PageIndex);
                base.AddIntParameter(ref dbCommand, "@PageSize", albumSearchCriteria.PageSize);

                using (IDataReader dataReader= base.AppDatabase.ExecuteReader(dbCommand))
                {
                    object oValue = new object();
                    CreateColumnDictionary(dataReader);
                    while (dataReader.Read())
                    {
                        Album album = new Album
                        {
                            AlbumId = GetColumnValue(dataReader, "AlbumId", ref oValue) ? Convert.ToInt32(oValue.ToString()) : Helper.IntErrorValue,
                            GenreName = GetColumnValue(dataReader, "GenreName", ref oValue) ? Convert.ToString(oValue.ToString()) : string.Empty,
                            Title = GetColumnValue(dataReader, "Title", ref oValue) ? Convert.ToString(oValue.ToString()) : string.Empty,
                            Price = GetColumnValue(dataReader, "Price", ref oValue) ? Convert.ToDecimal(oValue.ToString()) : Helper.DecimalErrorValue,
                            IsActive = GetColumnValue(dataReader, "IsActive", ref oValue) ? (Convert.ToInt32(oValue.ToString()) == 1 ? ActiveInactiveStatus.Active : ActiveInactiveStatus.Inactive) : ActiveInactiveStatus.Unknown,
                            CreatedBy = GetColumnValue(dataReader, "CreatedBy", ref oValue) ? Guid.Parse(oValue.ToString()) : Guid.Empty,
                            CreatedDate = GetColumnValue(dataReader, "CreatedDate", ref oValue) ? Convert.ToDateTime(oValue.ToString()) : DateTime.MinValue,
                            UpdatedBy = GetColumnValue(dataReader, "UpdatedBy", ref oValue) ? Guid.Parse(oValue.ToString()) : Guid.Empty,
                            UpdatedDate = GetColumnValue(dataReader, "UpdatedDate", ref oValue) ? Convert.ToDateTime(oValue.ToString()) : DateTime.MinValue
                        };

                        totalRecords = GetColumnValue(dataReader, "TotalRecords", ref oValue) ? Convert.ToInt32(oValue.ToString()) : 0;

                        listAlbums.Add(album);
                    }
                }


            }
            catch (Exception e)
            {

                base.SetOperationStatus(SQLOperation.Read, dbCommand, returnValue, "SearchAlbums", e);
            }
            return listAlbums;
        }

        public OperationStatus SetAlbumRecord(ref Album album)
        {
            base.operationStatus = new OperationStatus(OperationResult.Failed);

            DbCommand dbCommand = base.AppDatabase.GetStoredProcCommand("[dbo].[AddOrUpdate]");
            int returnValue = (int)Helper.IntErrorValue;
            try
            {
                base.AddIntParameter(ref dbCommand, "@AlbumId", album.AlbumId);
                base.AddStringParameter(ref dbCommand, "@GenreName", album.GenreName);
                base.AddStringParameter(ref dbCommand, "@Title", album.Title);
                base.AddDecimalParameter(ref dbCommand, "@Price", album.Price);

                base.AddGuidParameter(ref dbCommand, "@CreatedById", album.CreatedBy);
                base.AddGuidParameter(ref dbCommand, "@UpdatedById", album.UpdatedBy);

                base.AddDateParameter(ref dbCommand, "@CreatedAt", album.CreatedDate);
                base.AddDateParameter(ref dbCommand, "@UpdatedAt", album.UpdatedDate);


                base.AddIntParameter(ref dbCommand, "@IsActive", Convert.ToInt32(album.IsActive));

                returnValue = base.AppDatabase.ExecuteNonQuery(dbCommand);

                if(returnValue > 0)
                {
                    base.operationStatus.OperationResult = OperationResult.Succeeded;
                }
                else
                {
                    base.SetOperationStatus(SQLOperation.Create, dbCommand, returnValue, "SetAlbumRecord", null);
                }

            }
            catch (Exception e)
            {
                base.SetOperationStatus(SQLOperation.Create, dbCommand, returnValue, "SetAlbumRecord", e);
            }

            return base.operationStatus;
        }

        public OperationStatus SoftDeleteAlbum(int albumId, Guid callerUserId)
        {
            base.operationStatus = new OperationStatus(OperationResult.Failed);

            DbCommand dbCommand = base.AppDatabase.GetStoredProcCommand("[dbo].[DeleteAlbum]");

            int returnValue = (int)Helper.IntErrorValue;
            try
            {
                base.AddIntParameter(ref dbCommand, "@AlbumId", albumId);

                returnValue = base.AppDatabase.ExecuteNonQuery(dbCommand);

                if(returnValue > 0)
                {
                    base.operationStatus.OperationResult = OperationResult.Succeeded;
                }
                else
                {
                    base.SetOperationStatus(SQLOperation.Delete, dbCommand, returnValue, "SoftDeleteAlbum", null);

                }

            }
            catch (Exception e)
            {

                base.SetOperationStatus(SQLOperation.Delete, dbCommand, returnValue, "SoftDeleteAlbum", e);
                
            }
            return base.operationStatus;
        }
    
    }
}
