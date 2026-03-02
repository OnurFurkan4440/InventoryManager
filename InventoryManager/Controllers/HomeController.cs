using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryManager.Models;

namespace InventoryManager.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        DugyEntities db = new DugyEntities();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Search()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Search(string studentName)
        {
            var student = db.Students.FirstOrDefault(x => x.StudentName.Equals(studentName.ToLower()));
            return Json(student, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult AddStudentAjax()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AddStudentAjax(Student student)
        {

            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return Json(student, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public ActionResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("GetStudents");
            }
            else
            {
                return View();
            }

        }
        public ActionResult DeleteStudent(int id)
        {
            var deleted = db.Students.Where(s => s.StudentId == id).FirstOrDefault();
            db.Students.Remove(deleted);
            db.SaveChanges();
            return RedirectToAction("GetStudents");
        }
        [HttpGet]
        public ActionResult EditStudent(int id)
        {
            var changeStudent = db.Students.Find(id);

            if (ModelState.IsValid)
            {
                return View(changeStudent);
            }
            else
            {
                return View();
            }

        }
        [HttpGet]
        public ActionResult EditStudentAjax(int id)
        {
            var changeStudent = db.Students.Find(id);

            if (ModelState.IsValid)
            {
                return View(changeStudent);
            }
            else
            {
                return View();
            };
        }
        [HttpPost]
        public ActionResult EditStudentAjax(int id, Student student)
        {

            if (ModelState.IsValid)
            {
                var changeStudent = db.Students.Find(id);
                changeStudent.StudentName = student.StudentName;
                changeStudent.StudentGpa = student.StudentGpa;
                changeStudent.StudentAge = student.StudentAge;
                changeStudent.StudentLesson = student.StudentLesson;
                db.SaveChanges();
                return RedirectToAction("GetStudents");
            }
            else
            {
                return View(student);
            }
        }
        [HttpPost]
        public ActionResult EditStudent(int id, Student student)
        {

            if (ModelState.IsValid)
            {
                var changeStudent = db.Students.Find(id);
                changeStudent.StudentName = student.StudentName;
                changeStudent.StudentGpa = student.StudentGpa;
                changeStudent.StudentAge = student.StudentAge;
                changeStudent.StudentLesson = student.StudentLesson;
                db.SaveChanges();
                return RedirectToAction("GetStudents");
            }
            else
            {
                return View(student);
            }
        }
        public ActionResult GetStudents()
        {
            var students = db.Students.ToList();
            return View(students);
        }
        public ActionResult GetLectures()
        {
            var lectures = db.Lectures.ToList();
            return View(lectures);
        }
        public ActionResult Order()
        {
            var orderedStudents = db.Students.OrderByDescending(x => x.StudentGpa).Take(3).ToList();
            return View(orderedStudents);
        }

        public ActionResult Kimya()
        {
            var chemistryStudents = db.Students.Where(x => x.StudentLesson.Equals("Kimya")).OrderByDescending(s => s.StudentGpa).ToList();
            return View(chemistryStudents);
        }
        public ActionResult Math()
        {
            var chemistryStudents = db.Students.Where(x => x.StudentLesson.Equals("Math")).OrderByDescending(s => s.StudentGpa).ToList();
            return View(chemistryStudents);
        }
    }
}