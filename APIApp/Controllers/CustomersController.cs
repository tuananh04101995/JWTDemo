using APIApp.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace APIApp.Controllers
{
    public class CustomersController : ApiController
    {
        // GET api/<controller>
        [AllowAnonymous]
        public IEnumerable<string> Get()
        {
            return new string[] { "Hồng Anh", "Quỳnh Anh", "Diệp Chi", "Khánh Chi", "Hạnh Dung", "Quỳnh Giang" };
        }

        // GET api/<controller>/5
        [AllowAnonymous]
        public string Get(int id)
        {
            return "Diệp Chi";
        }

        // POST api/<controller>
        [JwtAuthentication]
        public IEnumerable<string> Post()
        {
            return new string[] { "Hồng Anh", "Quỳnh Anh", "Diệp Chi", "Khánh Chi", "Hạnh Dung", "Quỳnh Giang" };
        }

        // PUT api/<controller>/5
        [AllowAnonymous]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        [AllowAnonymous]
        public void Delete(int id)
        {
        }
    }
}