using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto.Models;
using Projeto.Repositories.Intefaces;
using Projeto.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Projeto.Repositories;

namespace Projeto.Controllers
{
    public class ActiveController : Controller
    {
        private readonly IActiveRepository _activeRepository;

        public ActiveController(IActiveRepository activeRepository)
        {
            _activeRepository = activeRepository;
        }



        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _activeRepository.Categories.ToList();
            return View();
        }

        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Search(string generatorId)
        {
            var results = _activeRepository.Actives
                .Where(a => a.GeneratorId == generatorId)
                .ToList();

            return View(results);
        }


        /*

        [HttpPost]
        public IActionResult Create(Active active)
        {
            if (ModelState.IsValid)
            {
                active.GeneratorId = Guid.NewGuid().ToString();
                _activeRepository.Add(active);
                TempData["GeneratorId"] = active.GeneratorId;
                return RedirectToAction("List");

            }

            return View(active);
        }

        */





        /* [HttpGet]
         public IActionResult List()
         {
             var activeListViewModel = new ActiveListViewModel();

             // Recuperar o GeneratorId da sessão
             string generatorId = HttpContext.Session.GetString("GeneratorId");

             if (!String.IsNullOrEmpty(generatorId))
             {
                 activeListViewModel.Actives = _activeRepository.GetActivesByGeneratorId(generatorId);
                 activeListViewModel.CategoryCurrent = "Categoria Atual";
                 ViewBag.GeneratorId = generatorId;
             }
             else
             {
                 activeListViewModel.Actives = Enumerable.Empty<Active>();
             }

             activeListViewModel.CategoryCurrent = "Categoria Atual";

             return View(activeListViewModel);
         }
         */

        /*
        [HttpPost]
        public IActionResult Create(Active active)
        {
            if (ModelState.IsValid)
            {
                active.GeneratorId = Guid.NewGuid().ToString();
                _activeRepository.Add(active);
                TempData["GeneratorId"] = active.GeneratorId; // Use TempData
                return RedirectToAction("List");
            }
            return View(active);
        }
        */

        /*
       [HttpGet]
       public IActionResult List()
       {
           var activeListViewModel = new ActiveListViewModel();

           if (TempData["GeneratorId"] != null)
           {
               string generatorId = TempData["GeneratorId"].ToString();
               activeListViewModel.Actives = _activeRepository.GetActivesByGeneratorId(generatorId);
               activeListViewModel.CategoryCurrent = "Categoria Atual";
               ViewBag.GeneratorId = generatorId;
           }
           else
           {
               activeListViewModel.Actives = Enumerable.Empty<Active>();
           }

           activeListViewModel.CategoryCurrent = "Categoria Atual";

           return View(activeListViewModel);
       }
        */


        /*
        [HttpPost]
        public IActionResult List(string generatorId)
        {
            var activeListViewModel = new ActiveListViewModel();

            if (!String.IsNullOrEmpty(generatorId))
            {
                activeListViewModel.Actives = _activeRepository.GetActivesByGeneratorId(generatorId);
                activeListViewModel.CategoryCurrent = "Categoria Atual";
                ViewBag.GeneratorId = generatorId;
            }
            else
            {
                activeListViewModel.Actives = Enumerable.Empty<Active>();
            }

            activeListViewModel.CategoryCurrent = "Categoria Atual";

            return View(activeListViewModel);
        }
        */

    }
}
