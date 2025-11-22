using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication20.Models;

namespace WebApplication20.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddEmployee(EmpModel obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    EmpRepository s = new EmpRepository();
                    s.AddEmp(obj);
                    return RedirectToAction("GetAllEmpDetails");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = ex.Message;
                return View();
            }
            return View();
        }

        public ActionResult GetAllEmpDetails()
        {
            EmpRepository obj = new EmpRepository();
            ModelState.Clear();
            return View(obj.GetAllEmployees());
        }

        public ActionResult EditEmpDetails(int? id)
        {
            EmpRepository obj = new EmpRepository();
            return View(obj.GetAllEmployees().Find(emp => emp.EmpId == id));
        }
        [HttpPost]
        public ActionResult EditEmpDetails(int id, EmpModel obj)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj1 = new EmpRepository();
                obj1.UpdateEmployee(obj);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }

        public ActionResult DeleteEmp(int id)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj = new EmpRepository();
                obj.DeleteEmployee(id);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
        public ActionResult LoginCheck()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LoginCheck(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                EmpRepository s = new EmpRepository();
                if (s.CheckUser(obj.UserName, obj.Password))
                {
                    return RedirectToAction("AddEmployee");
                }
                else
                {
                    ViewBag.Message = "Invalid UserName Or Password";
                    return View();
                }
            }
            else
            {
                return View();
            }
        }

        public ActionResult AddUser()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddUser(RegisterModel obj)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj1 = new EmpRepository();
                obj1.AddUser(obj);
                return RedirectToAction("LoginCheck");
            }
            return View();
        }
    }
}