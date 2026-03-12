using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Helpers;
using static IFADAPI.Models.Models;

namespace IFADAPI.Services
{
    public class LookUpDataService
    {
        private readonly Database db;
        public LookUpDataService()
        {
            db = new DatabaseProviderFactory().Create("API");
        }

        //get provinces
        public string getProvinces()
        {
            List<Province> lst = new List<Province>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [ProvinceID],[Name],[CountryID] from [tblProvinces]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string pid = rdr[0].ToString();
                        string nme = rdr[1].ToString();
                        string cid = rdr[2].ToString();

                        lst.Add(new Province
                        {
                            pid = pid,
                            name = nme,
                            cid = cid
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get districts
        public string getDistricts()
        {
            List<District> lst = new List<District>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [DistrictID],[Name],[ProvinceID] from [tblDistricts]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string did = rdr[0].ToString();
                        string nme = rdr[1].ToString();
                        string pid = rdr[2].ToString();

                        lst.Add(new District
                        {
                            did = did,
                            name = nme,
                            pid = pid
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get projects
        public string getProjects()
        {
            List<Project> lst = new List<Project>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [Project],[Name],[Acronym] from [tblProjects]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string did = rdr[0].ToString();
                        string nme = rdr[1].ToString();
                        string pid = rdr[2].ToString();

                        lst.Add(new Project
                        {
                            project_id = did,
                            name = nme,
                            acronym = pid
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get organisations
        public string getOrganisations()
        {
            List<Organisation> lst = new List<Organisation>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [OrganizationID],[Name],[Description] from [tblOrganization]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string nme = rdr[1].ToString();
                        string descr = rdr[2].ToString();

                        lst.Add(new Organisation
                        {
                            org_id = id,
                            name = nme,
                            des = descr
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get components
        public string getComponents()
        {
            List<Component> lst = new List<Component>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select SectorID , Sector  from luSectors";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string descr = rdr[1].ToString();

                        lst.Add(new Component
                        {
                            component_id = id,
                            des = descr
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get sub-components
        public string getSubComponents()
        {
            List<SubComponent> lst = new List<SubComponent>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "SELECT SubSectorID, SectorID, SubSector FROM luSubSectors ";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string comp_id = rdr[1].ToString();
                        string desc = rdr[2].ToString();

                        lst.Add(new SubComponent
                        {
                            sub_component_id = id,
                            component_id = comp_id,
                            des = desc
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get activities
        public string getActivities()
        {
            List<Activity> lst = new List<Activity>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [ActivityID],[Description] from [tblActivities]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string desc = rdr[1].ToString();

                        lst.Add(new Activity
                        {
                            activity_id = id,
                            des = desc
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get activities
        public string getActivityStatus()
        {
            List<ActivityStatus> lst = new List<ActivityStatus>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [ActivityStatusID],[Description] from [luActivityStatus]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string desc = rdr[1].ToString();

                        lst.Add(new ActivityStatus
                        {
                            status_id = id,
                            des = desc
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get users
        public string getFacilitators()
        {
            List<Facilitator> lst = new List<Facilitator>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [StaffID],[FirstName],[Surname] from [tblStaffMembers]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string name = rdr[1].ToString();
                        string sur = rdr[2].ToString();

                        lst.Add(new Facilitator
                        {
                            fac_id = id,
                            name = name,
                            surname = sur
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get budget activity list
        public string getBudgetActivityList()
        {
            List<BudgetActivityList> lst = new List<BudgetActivityList>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [ActivityEntryID],[Activity],[ComponentID],[SubComponentID] from [luBudgetActivitiesList]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string act = rdr[1].ToString();
                        string cid = rdr[2].ToString();
                        string scid = rdr[3].ToString();

                        lst.Add(new BudgetActivityList
                        {
                            id = id,
                            activity = act,
                            comp_id = cid,
                            sub_comp_id = scid
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get project districts list
        public string getProjectDistricts()
        {
            List<ProjectDistrict> lst = new List<ProjectDistrict>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [countryProjectId],[DistrictId] from [tblCountryProjectDistricts]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string did = rdr[1].ToString();

                        lst.Add(new ProjectDistrict
                        {
                            project_id = id,
                            district_id = did
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get irrigation schemes list
        public string getIrrigationSchemes()
        {
            List<IrrigationScheme> lst = new List<IrrigationScheme>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [SectorID],[Sector] from [luSectors]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string did = rdr[1].ToString();

                        lst.Add(new IrrigationScheme
                        {
                            scheme_id = id,
                            name = did
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get GetSubComponentActivities
        public string GetSubComponentActivities()
        {
            List<SubComponentActivity> lst = new List<SubComponentActivity>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [SectorID],[Sector] from [luSectors]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string did = rdr[1].ToString();

                        lst.Add(new SubComponentActivity
                        {
                            entry_id = id,
                            activity = did
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }
        //get wards
        public string getWards()
        {
            List<Ward> lst = new List<Ward>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [WardID],[Name],[DistrictID] from [tblWards]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string name = rdr[1].ToString();
                        string disct_id = rdr[2].ToString();

                        lst.Add(new Ward
                        {
                            ward_id = id,
                            name = name,
                            district_id = disct_id
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }
        //get genders
        public string getGender()
        {
            List<Gender> lst = new List<Gender>();
            string conString = ConfigurationManager.ConnectionStrings["API"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string query = "select [id],[Gender] from [luGender]";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string id = rdr[0].ToString();
                        string gen = rdr[1].ToString();

                        lst.Add(new Gender
                        {
                            id = id,
                            gender = gen
                        });
                    }

                }
            }
            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = Json.Encode(lst);
            return output;
        }

        //get file types
        /// <summary>
        /// vvvcsvd
        /// </summary>
        /// <returns></returns>
        public string getFileTypes()
        {


            //string str = new JavaScriptSerializer().Serialize(lst);
            string output = "";
            return output;
        }
    }
}