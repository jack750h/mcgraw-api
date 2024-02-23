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

        [Route("insertTrans")]
        [HttpPost]
        public IHttpActionResult InsertTrans([FromBody] Trans info)
        {
            try
            {
                if (service.InsertTrans(info))
                    return Ok();
                else
                    return BadRequest();
            } 
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
