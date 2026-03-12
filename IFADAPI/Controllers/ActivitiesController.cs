using IFADAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Helpers;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using IFADAPI.logic;

namespace IFADAPI.Controllers
{
    [RoutePrefix("api/Activities")]
    public class ActivitiesController : ApiController
    {
        private readonly ActivitiesService activity_service;
        methods methods = new methods();
        public ActivitiesController()
        {
            activity_service = new ActivitiesService();
        }

        //save appointment endpoint
        [HttpPost]
        [Route("SaveAppointment")]
        public string SaveAppointment()
        {
            string result = "Error";
            try
            {

                int total_records = 0;
                int total_inserted = 0;
                int total_failed = 0;

                var request = HttpContext.Current.Request;
                var data = request.Form["appointments"];

                JArray jsonArray = JArray.Parse(data);
                for (int i = 0; i < jsonArray.Count; i++)
                {
                    JObject jsonObject = (JObject)jsonArray[i];
                    dynamic details = JsonConvert.DeserializeObject(jsonObject.ToString());

                    //appointment details
                    string topic = details.SUBJECT;
                    string start = details.START;
                    string end = details.END;
                    string facilitator = details.USER_ID;
                    string description = details.DESCRIPTION;
                    string activity_id = details.ACTIVITY_ID;
                    string site = details.ACTIVITY_SITE;
                    string status = details.STATUS_ID;
                    string project = details.PROJECT_ID;
                    string org = details.ORG_ID;
                    string dis = details.DISTRICT_ID;
                    string scheme = details.SCHEME;
                    //string date_registered = details.DATE_REGISTERED;

                    //participant details
                    string created_by = details.CREATEDBY;
                    string user_district = details.DISTRICT;
                    string ward = details.WARD;
                    string firstname = details.FIRSTNAME;
                    string surname = details.SURNAME;
                    string national_id = details.NATIONALID;
                    string gender = details.GENDER;
                    string dob = details.YOB;
                    string contact = details.CONTACT;

                    //insert appointment
                    string appointmentID = activity_service.SaveAppointment(topic, start, end, facilitator, description, activity_id, site, status, project, org, dis);
                    //insert beneficiary
                    string beneficiaryID = activity_service.SaveBeneficiary(firstname, surname, gender, dob, national_id, contact, ward, created_by);
                    //insert activity attendant if appointment and beneficiary succesfully inserted
                    if (!appointmentID.Equals("Failed") && !beneficiaryID.Equals("Failed"))
                    {
                        //insert activity attendance
                        string attendance = activity_service.SaveGeneralAttendance(appointmentID, "2", beneficiaryID, created_by);
                    }
                    else
                    {

                    }
                    //insert scheme data if only beneficiary inserted 
                    if (!beneficiaryID.Equals("Failed"))
                    {
                        //insert scheme
                        string irri_scheme = activity_service.SaveSchemeStakeHolder(scheme, "2", beneficiaryID, created_by);
                    }
                    else
                    {

                    }
                }

                result = "Ok";
            }
            catch (Exception e)
            {
                Console.Write(e);
                result = "Error";
            }
            return result;
        }

        //save file for appointment
        [HttpPost]
        [Route("SaveAppointmentFile")]
        public string SaveFileAppointment()
        {
            string result = "Failed";
            try
            {
                //appointment / activity details
                var request = HttpContext.Current.Request;
                var topic = request.Form["act_topic"];
                var start = request.Form["act_start"];
                var end = request.Form["act_end"];
                var facilitator = request.Form["act_facilitator"];
                var description = request.Form["act_des"];
                var activity_id = request.Form["act_act_id"];
                var site = request.Form["act_site"];
                var status = request.Form["act_status"];
                var project_id = request.Form["act_project"];
                var org_id = request.Form["act_org"];
                var dis_id = request.Form["act_dis"];
                var scheme_id = request.Form["act_scheme"];

                // file details
                var file = request.Files["file"];
                var type = request.Form["file_type"];
                var title = request.Form["file_title"];
                var author = request.Form["file_author"];
                var file_des = request.Form["file_des"];
                var file_date = request.Form["file_date"];
                var author_org = request.Form["file_author_org"];
                var created_by = request.Form["file_created_by"];
                var extension = request.Form["file_extension"];
                var the_ext = extension.Split('/');
                var final_ext = "." + the_ext[1];

                string activitySaved = "Failed";
                string binaryFileSaved = "Failed";
                string fileInfoSaved = "Failed";
                string docObjectSaved = "Failed";

                //insert appointment
                string appointmentID = activity_service.SaveAppointment(topic, start, end, facilitator, description, activity_id, site, status, project_id, org_id, dis_id);
                if (!appointmentID.Equals("Failed"))
                {
                    activitySaved = "Success";
                }

                //save the file
                var url = methods.serverAddress() + "File_Uploads/" + file.FileName;
                file.SaveAs(HttpContext.Current.Server.MapPath("~/File_Uploads/" + file.FileName));
                binaryFileSaved = "Success";

                //save file details
                string fileID = activity_service.SaveFileDetails(type, title, author, file_des, file_date, author_org, created_by, final_ext, url);
                if (!fileID.Equals("Failed"))
                {
                    fileInfoSaved = "Success";
                }

                //if appointment insert success and file insert success
                //then insert document objects
                if (!appointmentID.Equals("Failed") && !fileID.Equals("Failed"))
                {
                    //insert doc object
                    string doc_object = activity_service.SaveDocumentObject(fileID, appointmentID, created_by);
                    if (!doc_object.Equals("Failed"))
                    {
                        docObjectSaved = "Success";
                    }
                }

                List<result> list = new List<result>();
                list.Add(new result
                {
                    activityInfo = activitySaved,
                    binaryFile = binaryFileSaved,
                    fileInfo = fileInfoSaved,
                    docObject = docObjectSaved
                });

                //activity then binary file then file info then doc object
                result = activitySaved + ":" + binaryFileSaved + ":" + fileInfoSaved + ":" + docObjectSaved;
                //result = "Success";
            }
            catch (Exception e)
            {
                result = "Error";
                Console.Write(e);
            }
            return result;
        }

    }

    class result
    {
        public string activityInfo { get; set; }
        public string binaryFile { get; set; }
        public string fileInfo { get; set; }
        public string docObject { get; set; }
    }
}
