using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QUANLYBANHANG_ONLINE_MVC;

namespace QUANLYBANHANG_ONLINE_MVC.Controllers
{
    public class QuanLySanPhamController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();

        // GET: QuanLySanPham
        // GET: QuanLySanPham
        public ActionResult Index()
        {
            // Không tạo context mới ở đây. 
            // Chúng ta sẽ dùng biến 'db' đã được khai báo ở đầu lớp Controller.

            List<tbSANPHAM> dsSanPham = null;

            if (Request.QueryString.Count == 0)
            {
                // 1. Dùng 'db' (của Entity Framework)
                dsSanPham = db.tbSANPHAMs.ToList();
            }
            else
            {
                // 2. Dùng 'decimal.Parse' cho tiền tệ (DONGIA) sẽ chính xác hơn
                decimal min = decimal.Parse(Request.QueryString["min"]);
                decimal max = decimal.Parse(Request.QueryString["max"]);

                // 3. Sửa lại cú pháp LINQ và dùng 'db'
                dsSanPham = db.tbSANPHAMs
                              .Where(sp => sp.DONGIA >= min && sp.DONGIA <= max)
                              .ToList();
            }
            return View(dsSanPham);
        }

        // GET: QuanLySanPham/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbSANPHAM tbSANPHAM = db.tbSANPHAMs.Find(id);
            if (tbSANPHAM == null)
            {
                return HttpNotFound();
            }
            return View(tbSANPHAM);
        }

        // GET: QuanLySanPham/Create
        public ActionResult Create()
        {
            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUCs, "MADANHMUC", "TENDANHMUC");
            return View();
        }

        // POST: QuanLySanPham/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MASANPHAM,TENSANPHAM,DONGIA,SOLUONG,HINHANH,MOTA,MADANHMUC")] tbSANPHAM tbSANPHAM)
        {
            if (ModelState.IsValid)
            {
                db.tbSANPHAMs.Add(tbSANPHAM);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUCs, "MADANHMUC", "TENDANHMUC", tbSANPHAM.MADANHMUC);
            return View(tbSANPHAM);
        }

        // GET: QuanLySanPham/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbSANPHAM tbSANPHAM = db.tbSANPHAMs.Find(id);
            if (tbSANPHAM == null)
            {
                return HttpNotFound();
            }
            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUCs, "MADANHMUC", "TENDANHMUC", tbSANPHAM.MADANHMUC);
            return View(tbSANPHAM);
        }

        // POST: QuanLySanPham/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MASANPHAM,TENSANPHAM,DONGIA,SOLUONG,HINHANH,MOTA,MADANHMUC")] tbSANPHAM tbSANPHAM)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbSANPHAM).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUCs, "MADANHMUC", "TENDANHMUC", tbSANPHAM.MADANHMUC);
            return View(tbSANPHAM);
        }

        // GET: QuanLySanPham/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbSANPHAM tbSANPHAM = db.tbSANPHAMs.Find(id);
            if (tbSANPHAM == null)
            {
                return HttpNotFound();
            }
            return View(tbSANPHAM);
        }

        // POST: QuanLySanPham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbSANPHAM tbSANPHAM = db.tbSANPHAMs.Find(id);
            db.tbSANPHAMs.Remove(tbSANPHAM);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
