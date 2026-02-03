using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MyFirstApp.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Products()
        {
            return View("OurCompanyProducts");
        }
        public ActionResult Contacts()
        {
            return View();
        }
        public ActionResult GetEmpName(int EmpID)
        {
            var employees = new[] {
                new{EmpID=1,EmpName="Scott",Salary=8000},
                new{EmpID=2,EmpName="Smith",Salary=10000},
                new{EmpID=3,EmpName="Allen",Salary=11200}

            };
            string matchEmpName = null;
            foreach (var item in employees)
            {
                if(item.EmpID == EmpID)
                {  
                    matchEmpName = item.EmpName;
                }
            }
            //return new ContentResult() { Content=matchEmpName, ContentType="text/plain"};
            return Content(matchEmpName, "text/plain");
        }
    }
}