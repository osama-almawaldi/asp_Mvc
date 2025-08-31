//using System;
//using System.Collections.Generic;
//using System.Linq;
//using Microsoft.AspNetCore.Mvc;
//using Bootcamp2_AspMVC.Data;
//using Bootcamp2_AspMVC.Models;
//using static Bootcamp2_AspMVC.Repository.@base.IRepository;

//namespace Bootcamp2_AspMVC.Controllers
//{
//    public class EmployeeController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        //public EmployeeController(ApplicationDbContext context)
//        //{
//        //    _context = context;
//        //}
//        public EmployeeController(IRepository<Employee> repository)
//        {
//            _repository = repository;
//        }


//        // GET: /Employee/GetAll
//        [HttpGet]
//        public ActionResult<IEnumerable<Employee>> GetAll()
//        {
//            var employees = _context.Employees.ToList();
//            return Ok(employees);
//        }

//        // GET: /Employee
//        [HttpGet]
//        public IActionResult Index()
//        {
//            IEnumerable<Employee> employees = _context.Employees.ToList();

//            if (employees.Any())
//            {
//                TempData["success"] = "تمام يا فندم";
//            }
//            else
//            {
//                TempData["no_tamam"] = "مش تمام يا فندم";
//            }

//            return View(employees);
//        }

//        // GET: /Employee/Create
//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: /Employee/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Create(Employee employee)
//        {

//            if (ModelState.IsValid)
//            {
//                _context.Employees.Add(employee);
//                _context.SaveChanges();
//                TempData["Add"] = "تمت الإضافة بنجاح";
//                return RedirectToAction("Index");

//            }


//            return View(employee);
//            //try
//            //{
//            //    //if (employee.FirstName == "123")
//            //    //{
//            //    //    ModelState.AddModelError("CoustomError", "Name can be Equal 123");

//            //    //}

//            //    if (ModelState.IsValid)
//            //    {
//            //        _context.Employees.Add(employee);
//            //        _context.SaveChanges();
//            //        TempData["Add"] = "تمت الإضافة بنجاح";
//            //        return RedirectToAction("Index");

//            //    }


//            //}
//            //catch (Exception ex)
//            //{
//            //    ModelState.AddModelError("", "حدث خطا اثناء اضافة البيانات:" + ex.Message);
//            //    return View(employee);
//            //}


//        }

//        // GET: /Employee/Edit/5
//        [HttpGet]
//        public IActionResult Edit(int Id)
//        {
//            var employee = _context.Employees.Find(Id);
//            return View(employee);
//        }

//        // POST: /Employee/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Edit(Employee employee)
//        {
//            _context.Employees.Update(employee);
//            _context.SaveChanges();

//            TempData["Edit"] = "تم التعديل بنجاح";
//            return RedirectToAction("Index");
//        }

//        // GET: /Employee/Delete/5
//        [HttpGet]
//        public IActionResult Delete(int Id)
//        {
//            var employee = _context.Employees.Find(Id);
//            return View(employee);
//        }

//        // POST: /Employee/Delete/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Delete(Employee employee)
//        {
//            _context.Employees.Remove(employee);
//            _context.SaveChanges();

//            TempData["Remove"] = "تم الحذف بنجاح";
//            return RedirectToAction("Index");
//        }
//    }
//}


using Bootcamp2_AspMVC.Data;
using Bootcamp2_AspMVC.Models;
using Bootcamp2_AspMVC.Repository.@base;
using Microsoft.AspNetCore.Mvc;

namespace Bootcamp2_AspMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IRepository<Employee> _repository;


        public EmployeeController(IRepository<Employee> repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var employees = _repository.FindAll();
            if (employees.Any())
            {
                TempData["Sucees"] = "تم جلب البيانات بنجاح";
            }
            else
            {
                TempData["Error"] = "لا توجد بيانات لعرضها";
            }
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Employee employee)
        {

            //_context.Employees.Add(employee);
            //_context.SaveChanges();
            _repository.Add(employee);
            TempData["Add"] = "تم اضافة البيانات بنجاح";
            return RedirectToAction("Index");


        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            //var cate = _context.Employees.Find(Id);
            var cate = _repository.FindById(Id);

            return View(cate);
        }


        [HttpPost]
        public IActionResult Edit(Employee emp)
        {

            //_context.Employees.Update(emp);
            //_context.SaveChanges();

            _repository.Update(emp);

            TempData["Update"] = "تم تعديل البيانات بنجاح";
            return RedirectToAction("Index");


        }

        [HttpGet]
        public IActionResult Delete(int Id)
        {
            //var cate = _context.Employees.Find(Id);
            var cate = _repository.FindById(Id);

            return View(cate);
        }


        [HttpPost]
        public IActionResult Delete(Employee emp)
        {

            //_context.Employees.Remove(emp);
            //_context.SaveChanges();
            _repository.Delete(emp);
            TempData["Remove"] = "تم حذف البيانات بنجاح";
            return RedirectToAction("Index");


        }





    }
}