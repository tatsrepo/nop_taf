using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using Nop.Services.Media;
using Nop.Web.Framework.Security;
using System.Web.Security;
using Nop.Services.Authentication;
using Nop.Services.Security;

namespace Nop.Admin.Controllers
{
	public partial class PictureController : BaseAdminController
    {
        private readonly IPictureService _pictureService;
		private readonly IPermissionService _permissionService;
		private readonly IAuthenticationService _authenticationService;

		public PictureController(IPictureService pictureService, IPermissionService permissionService, IAuthenticationService authenticationService)
		{
			this._pictureService = pictureService;
			this._permissionService = permissionService;
			this._authenticationService = authenticationService;
		}

		[HttpPost]
        //do not validate request token (XSRF)
        [AdminAntiForgery(true)] 
        public ActionResult AsyncUpload()
        {
            //if (!_permissionService.Authorize(StandardPermissionProvider.UploadPictures))
            //    return Json(new { success = false, error = "You do not have required permissions" }, "text/plain");

            //we process it distinct ways based on a browser
            //find more info here http://stackoverflow.com/questions/4884920/mvc3-valums-ajax-file-upload
            Stream stream = null;
            var fileName = "";
            var contentType = "";
            if (String.IsNullOrEmpty(Request["qqfile"]))
            {
                // IE
                HttpPostedFileBase httpPostedFile = Request.Files[0];
                if (httpPostedFile == null)
                    throw new ArgumentException("No file uploaded");
                stream = httpPostedFile.InputStream;
                fileName = Path.GetFileName(httpPostedFile.FileName);
                contentType = httpPostedFile.ContentType;
            }
            else
            {
                //Webkit, Mozilla
                stream = Request.InputStream;
                fileName = Request["qqfile"];
            }

            var fileBinary = new byte[stream.Length];
            stream.Read(fileBinary, 0, fileBinary.Length);

            var fileExtension = Path.GetExtension(fileName);
            if (!String.IsNullOrEmpty(fileExtension))
                fileExtension = fileExtension.ToLowerInvariant();
			//contentType is not always available 
			//that's why we manually update it here
			//http://www.sfsu.edu/training/mimetype.htm
			if (String.IsNullOrEmpty(contentType))
			{
				switch (fileExtension)
				{
					case ".bmp":
						contentType = "image/bmp";
						break;
					case ".gif":
						contentType = "image/gif";
						break;
					case ".jpeg":
					case ".jpg":
					case ".jpe":
					case ".jfif":
					case ".pjpeg":
					case ".pjp":
						contentType = "image/jpeg";
						break;
					case ".png":
						contentType = "image/png";
						break;
					case ".tiff":
					case ".tif":
						contentType = "image/tiff";
						break;
					default:
						break;
				}
			}

            var picture = _pictureService.InsertPicture(fileBinary, contentType, null);
            //when returning JSON the mime-type must be set to text/plain
            //otherwise some browsers will pop-up a "Save As" dialog.
            return Json(new { success = true, pictureId = picture.Id, imageUrl = _pictureService.GetPictureUrl(picture, 100) }, "text/plain");
        }

		private ActionResult BulkInsertPicture(string authToken, HttpPostedFileBase httpPostedFile)
		{
			//Workaround for flash cookie bug
			//http://stackoverflow.com/questions/1729179/uploadify-session-and-authentication-with-asp-net-mvc
			//http://geekswithblogs.net/apopovsky/archive/2009/05/06/working-around-flash-cookie-bug-in-asp.net-mvc.aspx

			var ticket = FormsAuthentication.Decrypt(authToken);
			if (ticket == null)
				return Json(new { success = false, error = "No token provided" });

			var identity = new FormsIdentity(ticket);
			if (!identity.IsAuthenticated)
				return Json(new { success = false, error = "User is not authenticated" });

			var customer = ((FormsAuthenticationService)_authenticationService).GetAuthenticatedCustomerFromTicket(ticket);

			byte[] pictureBinary = httpPostedFile.GetPictureBits();



			//TODO: find a better solution: little hack here
			//'Uploadify' component uploads all files with "application/octet-stream" mime type
			//that's why we manually update it here
			//http://www.sfsu.edu/training/mimetype.htm
			string contentType = httpPostedFile.ContentType;
			string fileExtension = Path.GetExtension(httpPostedFile.FileName);
			if (!String.IsNullOrEmpty(fileExtension))
				fileExtension = fileExtension.ToLowerInvariant();
			switch (fileExtension)
			{
				case ".bmp":
					contentType = "image/bmp";
					break;
				case ".gif":
					contentType = "image/gif";
					break;
				case ".jpeg":
				case ".jpg":
				case ".jpe":
				case ".jfif":
				case ".pjpeg":
				case ".pjp":
					contentType = "image/jpeg";
					break;
				case ".png":
					contentType = "image/png";
					break;
				case ".tiff":
				case ".tif":
					contentType = "image/tiff";
					break;
				default:
					break;
			}

			var picture = _pictureService.InsertPicture(pictureBinary, contentType, null, null, null, true);
			return Json(new { success = true, pictureId = picture.Id, imageUrl = _pictureService.GetPictureUrl(picture, 100) });
		}

		public ActionResult BulkUpload(string authToken)
		{
			return BulkInsertPicture(authToken, Request.Files["Filedata"]);
		}
	}
}
