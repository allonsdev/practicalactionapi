using IFADAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace IFADAPI.Controllers
{
    [RoutePrefix("api/UserAuth")]
    public class UserAuthController : ApiController
    {
        private readonly UserAuthService admin;

        public UserAuthController()
        {
            admin = new UserAuthService();
        }

        //admin login endpoint
        [HttpPost]
        [Route("login")]
        public string AuthAdmin()
        {
            var result = "";
            try
            {
                var request = HttpContext.Current.Request;
                var username = request.Form["username"];
                var password = request.Form["password"];

                var infor = admin.Authenticate(username, password);

                if (infor.Equals("No User Found"))
                {
                    result = "Invalid username or password";
                }
                else
                {
                    result = infor;
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
                result = "Error";
            }

            return result;
        }
    }
}
