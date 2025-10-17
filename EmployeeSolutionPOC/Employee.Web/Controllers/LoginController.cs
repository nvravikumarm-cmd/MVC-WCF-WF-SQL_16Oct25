using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Employee.Web.EmpServiceReference;
using Employee.Web.Models;
namespace Employee.Web.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var client = new EmployeeServiceClient();
                var emp = client.Login(model.Email, model.Password, model.CaptchaCode);
                if (emp != null)
                {
                    Session["Role"] = emp.Role;
                    Session["Email"] = emp.Email;
                    if (emp.Role == "Admin")
                    {
                        var employees = client.GetAllEmployees();
                        var list = new List<EmployeeModel>();
                        foreach (var e in employees)
                        {
                            list.Add(new EmployeeModel
                            {
                                Name = e.Name,
                                Email = e.Email,
                                Gender = e.Gender,
                                DOB = e.DOB,
                                Role = e.Role
                            });
                        }
                        return View("Welcome", list);
                    }
                    else
                    {
                        return View("Welcome", new List<EmployeeModel>());
                    }
                }
                else
                {
                    ViewBag.Error = "Login failed!";
                }
            }
            return View(model);
        }
    }
}