using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DigimonMVC.Models;

namespace DigimonMVC.Controllers
{
    public class DigimonsController : Controller
    {
        private DigimonContext db = new DigimonContext();

        // GET: Digimons
        public ActionResult Index()
        {
            return View(db.Digimons.ToList());
        }

        // GET: Digimons/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Digimon digimon = db.Digimons.Find(id);
            if (digimon == null)
            {
                return HttpNotFound();
            }
            return View(digimon);
        }

        // GET: Digimons/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Digimons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Nombre,Nivel,Tipo,Elemento")] Digimon digimon)
        {
            if (ModelState.IsValid)
            {
                db.Digimons.Add(digimon);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(digimon);
        }

        // GET: Digimons/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Digimon digimon = db.Digimons.Find(id);
            if (digimon == null)
            {
                return HttpNotFound();
            }
            return View(digimon);
        }

        // POST: Digimons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Nivel,Tipo,Elemento")] Digimon digimon)
        {
            if (ModelState.IsValid)
            {
                db.Entry(digimon).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(digimon);
        }

        // GET: Digimons/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Digimon digimon = db.Digimons.Find(id);
            if (digimon == null)
            {
                return HttpNotFound();
            }
            return View(digimon);
        }

        // POST: Digimons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Digimon digimon = db.Digimons.Find(id);
            db.Digimons.Remove(digimon);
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
