using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Olimpiadas_web.Models;

namespace Olimpiadas_web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        // GET: /Home/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Home/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string codigo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Ingrese código y contraseña.";
                return View();
            }

            using (var db = new modeloWeb())
            {
                var user = db.Usuarios.FirstOrDefault(u => u.codigo == codigo && u.contrasena == contrasena);
                if (user == null)
                {
                    ViewBag.Error = "Credenciales inválidas.";
                    return View();
                }

                // store minimal session info
                Session["userId"] = user.id_usuario;
                Session["userCodigo"] = user.codigo;
                Session["userRoleId"] = user.id_rol;
                Session["userRoleName"] = user.Roles != null ? user.Roles.nombre_rol : null;

                // determine redirect based on role name
                var roleName = (user.Roles != null && !string.IsNullOrEmpty(user.Roles.nombre_rol))
                    ? user.Roles.nombre_rol.ToLowerInvariant()
                    : string.Empty;

                if (roleName.Contains("admin") || roleName.Contains("administrador"))
                    return RedirectToAction("Dashboard_Admin");

                if (roleName.Contains("facultad") || roleName.Contains("encargado_facultad") || roleName.Contains("encargado facultad"))
                    return RedirectToAction("Dashboard_EncargadoFacultad");

                if (roleName.Contains("deporte") || roleName.Contains("encargado_deporte") || roleName.Contains("encargado deporte"))
                    return RedirectToAction("Dashboard_EncargadoDeporte");

                // fallback to deportista
                return RedirectToAction("Dashboard_Deportista");
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index");
        }

        // Dashboards (simple views)
        public ActionResult Dashboard_Admin()
        {
            if (Session["userId"] == null) return RedirectToAction("Login");
            return View();
        }

        public ActionResult Dashboard_EncargadoFacultad()
        {
            if (Session["userId"] == null) return RedirectToAction("Login");
            return View();
        }

        public ActionResult Dashboard_EncargadoDeporte()
        {
            if (Session["userId"] == null) return RedirectToAction("Login");
            return View();
        }

        public ActionResult Dashboard_Deportista()
        {
            if (Session["userId"] == null) return RedirectToAction("Login");
            return View();
        }
    }
}