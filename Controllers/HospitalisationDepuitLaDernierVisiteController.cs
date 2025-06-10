using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ThalasemiaBackEnd.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class HospitalisationDepuitLaDernierVisiteController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var sp = _context.HospitalisationDepuitLaDernierVisites.ToList();
            return Ok(sp);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sp = await _context.HospitalisationDepuitLaDernierVisites.FirstOrDefaultAsync(m => m.IdVisite== id);
            if (sp == null)
            {
                return NotFound();
            }
            return Ok(sp);
        }

        [HttpPost("create2")]
        public Task<ActionResult<HospitalisationDepuitLaDernierVisite>> Create2(HospitalisationDepuitLaDernierVisiteVM model)
        {
            // Map the input model to your entity model
            var sp = new HospitalisationDepuitLaDernierVisite
            {
               HospitalisationId = model.HospitalisationId,
               IdVisite = model.IdVisite,
               Hospitalisation = model.Hospitalisation,
               Date = model.Date,
               DureeHospitalisation = model.DureeHospitalisation ,
               LieuHospitalisation = model.LieuHospitalisation ,
               Diagnostic = model.Diagnostic ,
               TraitementReçu = model.TraitementReçu,
               Evolution = model.Evolution ,
            };
            _context.HospitalisationDepuitLaDernierVisites.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<HospitalisationDepuitLaDernierVisite>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, HospitalisationDepuitLaDernierVisite model)
        {
            if (id != model.IdVisite)
            {
                return BadRequest("Invalid visite ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.HospitalisationDepuitLaDernierVisites.FindAsync(id);

            if (sp == null)
            {
                return NotFound("visite not found");
            }

            // Update the patient entity properties
            sp.HospitalisationId = model.HospitalisationId;
            sp.Hospitalisation = model.Hospitalisation;
            sp.Date = model.Date;
            sp.DureeHospitalisation = model.DureeHospitalisation;
            sp.LieuHospitalisation = model.LieuHospitalisation;
            sp.Diagnostic = model.Diagnostic;
            sp.TraitementReçu = model.TraitementReçu;
            sp.Evolution = model.Evolution;

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VisitesExists(id))
                {
                    return NotFound("viste not found");
                }
                else
                {
                    throw; // Handle other exceptions as needed
                }
            }

            return Ok(); // Or return an appropriate response indicating success   
        }

        IActionResult NotFound(string v)
        {
            throw new NotImplementedException();
        }

        // Helper method to check if a patient exists by ID
        private bool VisitesExists(int id)
        {
            return _context.Visites.Any(e => e.VisiteId == id);
        }

    }
}
