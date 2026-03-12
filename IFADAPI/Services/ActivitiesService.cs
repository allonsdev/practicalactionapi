using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IFADAPI.Services
{
    public class ActivitiesService
    {
        private readonly Database db;
        public ActivitiesService()
        {
            db = new DatabaseProviderFactory().Create("API");
        }

        //insert appointment
        //result = {Failed or AppointmentID}
        public string SaveAppointment(string subject, string start, string end, string facilitator, string comment, string activity, string site, string status, string project, string org, string district)
        {
            try
            {
                //check if record already exists
                var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM Appointments WHERE Subject = @subject AND start = @start AND [End] = @end AND ActivityID = @ActivityID");

                db.AddInParameter(cmd, "@subject", System.Data.DbType.String, subject);
                db.AddInParameter(cmd, "@start", System.Data.DbType.String, start);
                db.AddInParameter(cmd, "@end", System.Data.DbType.String, end);
                db.AddInParameter(cmd, "@ActivityID", System.Data.DbType.String, activity);

                var ds = db.ExecuteDataSet(cmd);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    //appointment exist
                    //get its id
                    var AppointmentID = ds.Tables[0].Rows[0]["ID"].ToString();
                    return AppointmentID;
                }
                else
                {
                    //appointment does not exist
                    //insert into database
                    var insert = db.GetSqlStringCommand("INSERT INTO Appointments(Subject,Start,[End],UserID,Description,ActivityID,ActivitySite,ActivityStatusID,ProjectId,CountryId,OrganizationId,DistrictID)VALUES(@a,@b,@c,@d,@e,@f,@g,@h,@i,@j,@k,@l)");

                    db.AddInParameter(insert, "@a", System.Data.DbType.String, subject);
                    db.AddInParameter(insert, "@b", System.Data.DbType.Date, Convert.ToDateTime(start));
                    db.AddInParameter(insert, "@c", System.Data.DbType.Date, Convert.ToDateTime(end));
                    db.AddInParameter(insert, "@d", System.Data.DbType.Int32, Convert.ToInt32(facilitator));
                    db.AddInParameter(insert, "@e", System.Data.DbType.String, comment);
                    db.AddInParameter(insert, "@f", System.Data.DbType.Int32, Convert.ToInt32(activity));
                    db.AddInParameter(insert, "@g", System.Data.DbType.String, site);
                    db.AddInParameter(insert, "@h", System.Data.DbType.Int32, Convert.ToInt32(status));
                    db.AddInParameter(insert, "@i", System.Data.DbType.Int32, Convert.ToInt32(project));
                    db.AddInParameter(insert, "@j", System.Data.DbType.Int32, "254");
                    db.AddInParameter(insert, "@k", System.Data.DbType.Int32, Convert.ToInt32(org));
                    db.AddInParameter(insert, "@l", System.Data.DbType.Int32, Convert.ToInt32(district));

                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        //get appointment id
                        var get_id = db.GetSqlStringCommand("SELECT TOP 1 * FROM Appointments WHERE Subject = @subject AND start = @start AND [End] = @end AND ActivityID = @ActivityID");

                        db.AddInParameter(get_id, "@subject", System.Data.DbType.String, subject);
                        db.AddInParameter(get_id, "@start", System.Data.DbType.Date, Convert.ToDateTime(start));
                        db.AddInParameter(get_id, "@end", System.Data.DbType.Date, Convert.ToDateTime(end));
                        db.AddInParameter(get_id, "@ActivityID", System.Data.DbType.String, activity);

                        var ds1 = db.ExecuteDataSet(get_id);

                        if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                        {
                            //get its id
                            var ID = ds1.Tables[0].Rows[0]["ID"].ToString();
                            return ID;
                        }
                        else
                        {
                            return "Failed";
                        }
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
                return "Failed";
            }
        }

        //insert participant
        //result = {Failed or BeneficiaryID}
        public string SaveBeneficiary(string firstname, string surname, string sex, string dob, string national_id, string contact, string ward,string created_by)
        {
            try
            {
                //check if user already exists
                var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblBeneficiaries WHERE NationlIDNo = @natid");

                db.AddInParameter(cmd, "@natid", System.Data.DbType.String, national_id);

                var ds = db.ExecuteDataSet(cmd);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    //user exist
                    //return user id
                    //var BenID = ds.Tables[0].Rows[0]["BeneficiaryID"].ToString();

                    var insert = db.GetSqlStringCommand("UPDATE [tblBeneficiaries] SET [UpdatedBy]=@h,[UpdatedDate]=@i WHERE NationlIDNo = @e");

                    db.AddInParameter(insert, "@a", System.Data.DbType.String, firstname);
                    db.AddInParameter(insert, "@b", System.Data.DbType.String, surname);
                    db.AddInParameter(insert, "@c", System.Data.DbType.String, sex);
                    db.AddInParameter(insert, "@d", System.Data.DbType.Date, Convert.ToDateTime(dob));
                    db.AddInParameter(insert, "@e", System.Data.DbType.String, national_id);
                    db.AddInParameter(insert, "@f", System.Data.DbType.Int32, Convert.ToInt32(contact));
                    db.AddInParameter(insert, "@g", System.Data.DbType.Int32, Convert.ToInt32(ward));
                    db.AddInParameter(insert, "@h", System.Data.DbType.Int32, Convert.ToInt32(created_by));
                    db.AddInParameter(insert, "@i", System.Data.DbType.Date, DateTime.Now);//date created
                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        var cmd1 = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblBeneficiaries WHERE NationlIDNo = @natid");

                        db.AddInParameter(cmd1, "@natid", System.Data.DbType.String, national_id);

                        var ds1 = db.ExecuteDataSet(cmd);

                        if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                        {
                            //user exist
                            //return user id
                            var BenID = ds1.Tables[0].Rows[0]["BeneficiaryID"].ToString();
                            return BenID;
                        }
                        else
                        {
                            return "Failed";
                        }
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            
                else
                {
                    //user does not exist
                    //insert into database
                    var insert = db.GetSqlStringCommand("INSERT INTO tblBeneficiaries(FirstName,Surname,Sex,DateOfBirth,NationlIDNo,ContactNo,wardID,CreatedBy,CreatedDate)VALUES(@a,@b,@c,@d,@e,@f,@g,@h,@i)");

                    db.AddInParameter(insert, "@a", System.Data.DbType.String, firstname);
                    db.AddInParameter(insert, "@b", System.Data.DbType.String, surname);
                    db.AddInParameter(insert, "@c", System.Data.DbType.String, sex);
                    db.AddInParameter(insert, "@d", System.Data.DbType.Date, Convert.ToDateTime(dob));
                    db.AddInParameter(insert, "@e", System.Data.DbType.String, national_id);
                    db.AddInParameter(insert, "@f", System.Data.DbType.Int32, Convert.ToInt32(contact));
                    db.AddInParameter(insert, "@g", System.Data.DbType.Int32, Convert.ToInt32(ward));
                    db.AddInParameter(insert, "@h", System.Data.DbType.Int32, Convert.ToInt32(created_by));
                    db.AddInParameter(insert, "@i", System.Data.DbType.Date, DateTime.Now);//date created
                    //db.AddInParameter(insert, "@j", System.Data.DbType.Date, Convert.ToDateTime(date_reg));//date registered

                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        var cmd1 = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblBeneficiaries WHERE NationlIDNo = @natid");

                        db.AddInParameter(cmd1, "@natid", System.Data.DbType.String, national_id);

                        var ds1 = db.ExecuteDataSet(cmd);

                        if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                        {
                            //user exist
                            //return user id
                            var BenID = ds1.Tables[0].Rows[0]["BeneficiaryID"].ToString();
                            return BenID;
                        }
                        else
                        {
                            return "Failed";
                        }
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
                return "Failed";
            }
        }

        //insert activity attendance
        //result = {Failed or Success}
        public string SaveGeneralAttendance(string activity_id, string attendant_type_id, string attendant_id, string created_by)
        {
            try
            {
                //check if user already exists
                var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = @a AND AttendantTypeID=@b AND AttendantTypeID=@c");

                db.AddInParameter(cmd, "@a", System.Data.DbType.Int32, Convert.ToInt32(activity_id));
                db.AddInParameter(cmd, "@b", System.Data.DbType.Int32, Convert.ToInt32(attendant_type_id));
                db.AddInParameter(cmd, "@c", System.Data.DbType.Int32, Convert.ToInt32(attendant_id));

                var ds = db.ExecuteDataSet(cmd);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    //user exist
                    return "Exist";
                }
                else
                {
                    //user does not exist
                    //insert into database
                    var insert = db.GetSqlStringCommand("INSERT INTO tblGeneralActivityAttendants(GeneralActivityID,AttendantTypeID,AttendantID,CreatedBy,CreatedDate)VALUES(@a,@b,@c,@d,@e)");

                    db.AddInParameter(insert, "@a", System.Data.DbType.Int32, Convert.ToInt32(activity_id));
                    db.AddInParameter(insert, "@b", System.Data.DbType.Int32, Convert.ToInt32(attendant_type_id));
                    db.AddInParameter(insert, "@c", System.Data.DbType.Int32, Convert.ToInt32(attendant_id));
                    db.AddInParameter(insert, "@d", System.Data.DbType.Int32, Convert.ToInt32(created_by));
                    db.AddInParameter(insert, "@e", System.Data.DbType.Date, DateTime.Now);

                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        return "Success";
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            }
            catch (Exception e)
            {
                return "Failed";
            }
        }

        //save irrigation scheme stake holder
        //result = {Failed or Success}
        public string SaveSchemeStakeHolder(string scheme_id, string object_type_id, string object_id, string created_by)
        {
            try
            {
                //check if record already exists
                var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblIrrigationSchemeStakeHolders WHERE SchemeID = @a AND ObjectTypeID=@b AND ObjectID=@c");

                db.AddInParameter(cmd, "@a", System.Data.DbType.Int32, Convert.ToInt32(scheme_id));
                db.AddInParameter(cmd, "@b", System.Data.DbType.Int32, Convert.ToInt32(object_type_id));
                db.AddInParameter(cmd, "@c", System.Data.DbType.Int32, Convert.ToInt32(object_id));

                var ds = db.ExecuteDataSet(cmd);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    //user exist
                    return "Exist";
                }
                else
                {
                    //user does not exist
                    //insert into database
                    var insert = db.GetSqlStringCommand("INSERT INTO tblIrrigationSchemeStakeHolders(SchemeID,ObjectTypeID,ObjectID,CreatedBy,CreatedDate)VALUES(@a,@b,@c,@d,@e)");

                    db.AddInParameter(insert, "@a", System.Data.DbType.Int32, Convert.ToInt32(scheme_id));
                    db.AddInParameter(insert, "@b", System.Data.DbType.Int32, Convert.ToInt32(object_type_id));
                    db.AddInParameter(insert, "@c", System.Data.DbType.Int32, Convert.ToInt32(object_id));
                    db.AddInParameter(insert, "@d", System.Data.DbType.Int32, Convert.ToInt32(created_by));
                    db.AddInParameter(insert, "@e", System.Data.DbType.Date, DateTime.Now);

                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        return "Success";
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            }
            catch (Exception e)
            {
                return "Failed";
            }
        }

        //save file details
        //result = {Failed or FileID}
        public string SaveFileDetails(string type,string title,string author,string des,string date,string author_org,string created_by,string ext,string url)
        {
            try
            {
                //check if record already exists
                var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblFiles WHERE FileTypeID = @type AND Author = @author AND Title = @title");

                db.AddInParameter(cmd, "@type", System.Data.DbType.Int32, Convert.ToInt32(type));
                db.AddInParameter(cmd, "@author", System.Data.DbType.String, author);
                db.AddInParameter(cmd, "@title", System.Data.DbType.String, title);

                var ds = db.ExecuteDataSet(cmd);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    //appointment exist
                    //get its id
                    var FileID = ds.Tables[0].Rows[0]["FileID"].ToString();
                    return FileID;
                }
                else
                {
                    //appointment does not exist
                    //insert into database
                    var insert = db.GetSqlStringCommand("INSERT INTO tblFiles([FileTypeID],[Author],[Title],[Description],[Date],[FilePath],[FileExtension],[AuthorOrganization],[CreatedBy],[CreatedDate],[ApplySecurity])VALUES(@a,@b,@c,@d,@e,@f,@g,@h,@i,@j,@k)");

                    db.AddInParameter(insert, "@a", System.Data.DbType.Int32, Convert.ToInt32(type));
                    db.AddInParameter(insert, "@b", System.Data.DbType.String, author);
                    db.AddInParameter(insert, "@c", System.Data.DbType.String, title);
                    db.AddInParameter(insert, "@d", System.Data.DbType.String, des);
                    db.AddInParameter(insert, "@e", System.Data.DbType.Date, Convert.ToDateTime(date));
                    db.AddInParameter(insert, "@f", System.Data.DbType.String, url);
                    db.AddInParameter(insert, "@g", System.Data.DbType.String, ext);
                    db.AddInParameter(insert, "@h", System.Data.DbType.String,author_org);
                    db.AddInParameter(insert, "@i", System.Data.DbType.Int32, Convert.ToInt32(created_by));
                    db.AddInParameter(insert, "@j", System.Data.DbType.Date, DateTime.Now);
                    db.AddInParameter(insert, "@k", System.Data.DbType.Int32, Convert.ToInt32("0"));

                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        //get appointment id
                        var cmd1 = db.GetSqlStringCommand("SELECT TOP 1 * FROM tblFiles WHERE FileTypeID = @type AND Author = @author AND Title = @title");

                        db.AddInParameter(cmd1, "@type", System.Data.DbType.Int32, Convert.ToInt32(type));
                        db.AddInParameter(cmd1, "@author", System.Data.DbType.String, author);
                        db.AddInParameter(cmd1, "@title", System.Data.DbType.String, title);

                        var ds1 = db.ExecuteDataSet(cmd1);

                        if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                        {
                            //appointment exist
                            //get its id
                            var FileID = ds1.Tables[0].Rows[0]["FileID"].ToString();
                            return FileID;
                        }
                        else
                        {
                            return "Failed";
                        }
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            }
            catch(Exception e)
            {
                Console.Write(e);
                return "Failed";
            }
        }

        //save documente object details
        //result = {Failed or Success}
        public string SaveDocumentObject(string file_id, string object_id, string created_by)
        {
            try
            {
                //check if record already exists
                var cmd = db.GetSqlStringCommand("SELECT TOP 1 * FROM [tblDocumentObjects] WHERE [DocumentID] = @a AND [ObjectID]=@b AND [ObjectTypeID]=@c");

                db.AddInParameter(cmd, "@a", System.Data.DbType.Int32, Convert.ToInt32(file_id));
                db.AddInParameter(cmd, "@b", System.Data.DbType.Int32, Convert.ToInt32(object_id));
                db.AddInParameter(cmd, "@c", System.Data.DbType.Int32, Convert.ToInt32("1021"));

                var ds = db.ExecuteDataSet(cmd);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    //user exist
                    return "Exist";
                }
                else
                {
                    //insert into database
                    var insert = db.GetSqlStringCommand("INSERT INTO tblDocumentObjects(DocumentID,ObjectID,ObjectTypeID,CreatedBy,CreatedDate)VALUES(@a,@b,@c,@d,@e)");

                    db.AddInParameter(insert, "@a", System.Data.DbType.Int32, Convert.ToInt32(file_id));//doc or file id
                    db.AddInParameter(insert, "@b", System.Data.DbType.Int32, Convert.ToInt32(object_id));//appointment id
                    db.AddInParameter(insert, "@c", System.Data.DbType.Int32, Convert.ToInt32("1021"));//general activity type id
                    db.AddInParameter(insert, "@d", System.Data.DbType.Int32, Convert.ToInt32(created_by));
                    db.AddInParameter(insert, "@e", System.Data.DbType.Date, DateTime.Now);

                    var insert_ds = db.ExecuteDataSet(insert);
                    if (insert_ds != null)
                    {
                        //insert was successful
                        return "Success";
                    }
                    else
                    {
                        //insert failed
                        return "Failed";
                    }
                }
            }
            catch (Exception e)
            {
                return "Failed";
            }
        }

    }
}