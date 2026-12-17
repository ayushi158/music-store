using ApplicationCore.BusinessObjects;
using MusicStoreNew.Common;
using MusicStoreNew.Models;
using MusicStoreNewCore.BusinessObjects;
using MusicStoreNewCore.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MusicStoreNew.Controllers
{
    public class AlbumController : Controller
    {
        private AlbumService _service = new AlbumService();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult SearchAlbum()
        {
            AlbumSearchCriteria criteria = new AlbumSearchCriteria();

            criteria.AlbumToSearch.GenreName = Utility.GetFormFieldStringValue(Request, "GenreName");
            criteria.AlbumToSearch.Title = Utility.GetFormFieldStringValue(Request, "Title");
            criteria.AlbumToSearch.Price = Utility.GetFormFieldDecimalValue(Request, "Price");

            criteria.PageSize = Utility.PageSize;
            criteria.PageIndex = Utility.GetFormFieldIntValue(Request, "PageIndex");

            int totalRecords = 0;
            List<Album> result = _service.GetAlbumByCriteria(criteria, ref totalRecords);

            AlbumModel model = new AlbumModel
            {
                ListOfAlbums = result
                TotalRecords = totalRecords,
                PageIndex = criteria.PageIndex,
                PageSize = criteria.PageSize

            };

            return PartialView("_AlbumList", model);
        }

        public JsonResult SaveAlbum()
        {
            OperationStatus status = new OperationStatus();
            Album album = new Album
            {
                AlbumId = Utility.GetFormFieldIntValue(Request, "AlbumId"),
                GenreName = Utility.GetFormFieldStringValue(Request, "GenreName"),
                Title = Utility.GetFormFieldStringValue(Request, "Title"),
                Price = Utility.GetFormFieldDecimalValue(Request, "Price"),
                CreatedBy = Utility.AdminId,
                UpdatedBy = Utility.AdminId,
                IsActive = ActiveInactiveStatus.Active,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };
            status = _service.SetAlbumRecord(ref album);
            return Json(new { status = status.OperationResult.ToString() });
        }

        public PartialViewResult AddEditAlbum(int albumId = 0)
        {
            Album album = new Album();
            if (albumId > 0)
            {
                album = _service.GetAlbumDetailsById(albumId);
            }
            AlbumModel albumModel = new AlbumModel();
            albumModel.album = album;
            return PartialView("_AddEditAlbum", albumModel);
        }

        public JsonResult DeleteAlbum(int albumId)
        {
            OperationStatus status = new OperationStatus();
            if (albumId > 0)
            {
                status = _service.SoftDeleteAlbum(albumId,Utility.AdminId);
            }
            return Json(new { status = status.OperationResult.ToString() });
        }
    }
}