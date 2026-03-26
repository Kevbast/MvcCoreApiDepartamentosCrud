using Microsoft.AspNetCore.Mvc;
using MvcCoreApiDepartamentosCrud.Models;
using MvcCoreApiDepartamentosCrud.Services;
using System.Threading.Tasks;

namespace MvcCoreApiDepartamentosCrud.Controllers
{
    public class DepartamentosController : Controller
    {
        private ServiceDepartamentos service;
        public DepartamentosController(ServiceDepartamentos service)
        {
            this.service = service;
        }

        public IActionResult Cliente()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.service.GetDepartamentosAsync();
            return View(departamentos);
        }
        public async Task<IActionResult> Details(int idDepartamento)
        {
            Departamento departamento = await this.service.FindDepartamento(idDepartamento);
            return View(departamento);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Departamento dept)
        {
            await this.service.CreateDepartamentoAsync(dept.IdDepartamento, dept.Nombre, dept.Localidad);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int idDepartamento)
        {
            Departamento departamento = await this.service.FindDepartamento(idDepartamento);
            return View(departamento);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Departamento dept)
        {
            await this.service.UpdateDepartamentoAsync(dept.IdDepartamento, dept.Nombre, dept.Localidad);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            await this.service.DeleteDepartamento(id);
            return RedirectToAction("Index");
        }

    }
}
