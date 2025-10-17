using Employee.Web.EmpServiceReference;
using Employee.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Employee.Web.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(EmployeeModel model)
        {
            if (ModelState.IsValid)
            {
                var client = new EmployeeServiceClient();
                var dto = new EmployeeDto
                {
                    Name = model.Name,
                    Email = model.Email,
                    Gender = model.Gender,
                    DOB = model.DOB,
                    Role = model.Role
                };
                bool result = client.RegisterEmployee(dto);
                if (result)
                {
                    ViewBag.Message = "Registration successful!";
                    ModelState.Clear();
                    return View();
                }
                else
                {
                    ViewBag.Error = "Registration failed!";
                }
            }
            return View(model);
        }
    }
}