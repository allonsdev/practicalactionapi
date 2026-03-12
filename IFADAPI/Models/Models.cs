using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IFADAPI.Models
{
    public class Models
    {
        //province
        public class Province
        {
            public string pid { get; set; }
            public string name { get; set; }
            public string cid { get; set; }
        }

        //district
        public class District
        {
            public string did { get; set; }
            public string name { get; set; }
            public string pid { get; set; }
        }

        //project
        public class Project
        {
            public string project_id { get; set; }
            public string name { get; set; }
            public string acronym { get; set; }
        }
        //organisation
        public class Organisation
        {
            public string org_id { get; set; }
            public string name { get; set; }
            public string des { get; set; }
        }

        public class Component
        {
            public string component_id { get; set; }
            public string des { get; set; }
        }

        public class SubComponent
        {
            public string sub_component_id { get; set; }
            public string component_id { get; set; }
            public string des { get; set; }
        }

        public class Activity
        {
            public string activity_id { get; set; }
            public string des { get; set; }
        }

        public class ActivityStatus
        {
            public string status_id { get; set; }
            public string des { get; set; }
        }

        public class Facilitator
        {
            public string fac_id { get; set; }
            public string name { get; set; }
            public string surname { get; set; }
        }

        public class ProjectDistrict
        {
            public string project_id { get; set; }
            public string district_id { get; set; }
        }

        public class IrrigationScheme
        {
            public string scheme_id { get; set; }
            public string name { get; set; }
        }

        public class BudgetActivityList
        {
            public string id { get; set; }
            public string activity { get; set; }
            public string comp_id { get; set; }
            public string sub_comp_id { get; set; }
        }

        public class SubComponentActivity
        {
            public string entry_id { get; set; }
            public string activity { get; set; }
        }

        //wards
        public class Ward
        {
            public string ward_id { get; set; }
            public string name { get; set; }
            public string district_id { get; set; }
        }

        public class Gender
        {
            public string id { get; set; }
            public string gender { get; set; }
        }

    }
}