using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class DataController : ApiController
    {
        private readonly DataService service = new DataService();

        [Route("getEmployees")]
        [HttpGet]
        public IHttpActionResult GetEmployees()
        {
            return Ok(service.GetEmployees());
        }

        [Route("getFunctions")]
        [HttpGet]
        public IHttpActionResult GetFunctions()
        {
            return Ok(service.GetFunctions());
        }

        [Route("initializeUpload")]
        [HttpPost]
        public IHttpActionResult InitializeUpload([FromBody] UploadInitRequest request)
        {
            try
            {
                int uploadId = dataService.InitializeUpload(request.RecordCount, request.DeviceId);
                return Ok(uploadId);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertTrans/{uploadId}")]
        [HttpPost]
        public IHttpActionResult InsertTrans([FromBody] Trans info)
        {
            try
            {
                var result = dataService.InsertTrans(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("validateUpload")]
        [HttpPost]
        public IHttpActionResult ValidateUpload(int uploadId, int uploadedCount)
        {
            try
            {
                bool isValid = dataService.ValidateUpload(uploadId, uploadedCount);
                if (isValid)
                    return Ok();
                else
                    return BadRequest();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("markUploadIncomplete")]
        [HttpPost]
        public IHttpActionResult MarkUploadIncomplete(int uploadId)
        {
            try
            {
                dataService.MarkUploadIncomplete(uploadId);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("markUploadComplete")]
        [HttpPost]
        public IHttpActionResult MarkUploadComplete(int uploadId)
        {
            try
            {
                dataService.MarkUploadComplete(uploadId);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
