using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;

namespace ThalasemiaBackEnd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SDTransfusionActuelleController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();

        [HttpGet]
        public IActionResult Index()
        {
            var sp = _context.SdtransfusionActuelles.ToList();
            return Ok(sp);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sp = await _context.SdtransfusionActuelles.FirstOrDefaultAsync(m => m.PatientId == id);
            if (sp == null)
            {
                return NotFound();
            }
            return Ok(sp);
        }

        [HttpPost("create2")]
        public Task<ActionResult<SdtransfusionActuelle>> Create2(SdtransfusionActuelleVM model)
        {
            // Map the input model to your entity model
            var sp = new SdtransfusionActuelle
            {
                PatientId = model.PatientId,
                Type=model.Type,
                DateDerniere = model.DateDerniere,
                Volume = model.Volume,
                Hb =model.Hb,
                HbsAvant = model.HbsAvant,
                HbsApres = model.HbsApres,

            };
            _context.SdtransfusionActuelles.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<SdtransfusionActuelle>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, SdtransfusionActuelleVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.SdtransfusionActuelles.FindAsync(id);

            if (sp == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            sp.Type = model.Type;
            sp.DateDerniere = model.DateDerniere;
            sp.Volume = model.Volume;
            sp.Hb = model.Hb;
            sp.HbsAvant = model.HbsAvant;
            sp.HbsApres = model.HbsApres;

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientExists(id))
                {
                    return NotFound("Patient not found");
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
        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientId == id);
        }
    }
}
