using IFADAPI.Services;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace IFADAPI.Controllers
{
    [RoutePrefix("api/GetLookUpData")]
    public class LookUpDataController : ApiController
    {
        private readonly LookUpDataService look;

        public LookUpDataController()
        {
            look = new LookUpDataService();
        }

        [HttpGet]
        [Route("GetProvinces")]
        public string Prov()
        {
            var infor = look.getProvinces();
            return infor;
        }

        [HttpGet]
        [Route("GetDistricts")]
        public string Dis()
        {
            var infor = look.getDistricts();
            return infor;
        }

        [HttpGet]
        [Route("GetProjects")]
        public string Projects()
        {
            var infor = look.getProjects();
            return infor;
        }

        [HttpGet]
        [Route("GetOrganisations")]
        public string Organisations()
        {
            var infor = look.getOrganisations();
            return infor;
        }

        [HttpGet]
        [Route("GetComponents")]
        public string Components()
        {
            var infor = look.getComponents();
            return infor;
        }

        [HttpGet]
        [Route("GetSubComponents")]
        public string SubComponents()
        {
            var infor = look.getSubComponents();
            return infor;
        }

        [HttpGet]
        [Route("GetActivities")]
        public string Activities()
        {
            var infor = look.getActivities();
            return infor;
        }

        [HttpGet]
        [Route("GetActivityStatus")]
        public string ActivityStatus()
        {
            var infor = look.getActivityStatus();
            return infor;
        }

        [HttpGet]
        [Route("GetFacilitators")]
        public string Facilitators()
        {
            var infor = look.getFacilitators();
            return infor;
        }

        [HttpGet]
        [Route("GetBudgetList")]
        public string BudgetList()
        {
            var infor = look.getBudgetActivityList();
            return infor;
        }

        [HttpGet]
        [Route("GetProjectDistricts")]
        public string ProjectDistricts()
        {
            var infor = look.getProjectDistricts();
            return infor;
        }

        [HttpGet]
        [Route("GetSchemes")]
        public string IrrigationSchems()
        {
            var infor = look.getIrrigationSchemes();
            return infor;
        }

        [HttpGet]
        [Route("GetSubComponentActivities")]
        public string GetSubComponentActivities()
        {
            var infor = look.GetSubComponentActivities();
            return infor;
        }

        [HttpGet]
        [Route("GetWards")]
        public string GetWards()
        {
            var infor = look.getWards();
            return infor;
        }

        [HttpGet]
        [Route("GetGender")]
        public string GetGender()
        {
            var infor = look.getGender();
            return infor;
        }
    }
}
