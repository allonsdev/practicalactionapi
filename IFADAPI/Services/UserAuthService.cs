using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Helpers;

namespace IFADAPI.Services
{
    public class UserAuthService
    {
        private readonly Database db;

        public UserAuthService()
        {
            db = new DatabaseProviderFactory().Create("API");
        }

        public string PasswordHash(string UserName, string UserPassword)
        {
            return GenerateHashDigest(UserName.ToLower() + UserPassword);
        }

        public string Authenticate(string username, string password)
        {
            //hash the current password
            //insert hash digest logic here!!!

            password = PasswordHash(username, password);

            var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblUsers WHERE Username = @Username and Password = @Password");

            db.AddInParameter(cmd, "@Username", System.Data.DbType.String, username);
            db.AddInParameter(cmd, "@Password", System.Data.DbType.String, password);

            var ds = db.ExecuteDataSet(cmd);
            List<Result> list = new List<Result>();
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                List<Result> lst = new List<Result>();
                string userid = ds.Tables[0].Rows[0]["UserID"].ToString();
                //method.setAdminLoginStatus("True", userid);
                //lst.Add(new Result
                //{
                //    response = "Success",
                //    userid = userid
                //});
                return "Success:" + userid;
            }
            else
            {
                return "No User Found";
            }

        }
        private string GenerateHashDigest(string strSource)
        {
            // Create an Encoding object so that you can use the convenient GetBytes 
            // method to obtain byte arrays.

            try
            {
                byte[] hash;
                string salt = "Spec@#*9"; // salt to be added to the Username and Password combination
                System.Text.UnicodeEncoding uEncode = new System.Text.UnicodeEncoding();
                // Create a byte array from the source text passed as an argument.
                byte[] bytPassword = uEncode.GetBytes(strSource + salt);

                SHA384Managed sha384 = new SHA384Managed();
                hash = sha384.ComputeHash(bytPassword);

                // Base64 is a method of encoding binary data as ASCII text.
                return Convert.ToBase64String(hash);
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                return null;
            }
        }

        class Result
        {
            public string response { get; set; }
            public string userid { get; set; }
        }
    }
}