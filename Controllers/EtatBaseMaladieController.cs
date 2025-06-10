using System;
using System.Collections.Generic;
using System.Drawing;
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
    public class EtatBaseMaladieController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var sp = _context.EtatBaseMaladies.ToList();
            return Ok(sp);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sp = await _context.EtatBaseMaladies.FirstOrDefaultAsync(m => m.PatientId == id);
            if (sp == null)
            {
                return NotFound();
            }
            return Ok(sp);
        }


        [HttpPost("create2")]
        public Task<ActionResult<EtatBaseMaladie>> Create2(EtatBaseMaladieVM model)
        {
            // Map the input model to your entity model
            var sp = new EtatBaseMaladie
            {
                PatientId = model.PatientId,
                Volume = model.Volume,
                HbF = model.HbF,
                DatehbF = model.DatehbF,
                HbS = model.HbS,
                DatehbS = model.DatehbS,
                HbA = model.HbA,
                DatehbA = model.DatehbA,
                HbBase =model.HbBase,
                Retic = model.Retic,
                Gbbase =  model.Gbbase,
                Pnn = model.Pnn,
                PlaquetteBase = model.PlaquetteBase,

            };
            _context.EtatBaseMaladies.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<EtatBaseMaladie>>(Ok());
        }


        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, EtatBaseMaladieVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.EtatBaseMaladies.FindAsync(id);

            if (sp == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            sp.Volume = model.Volume;
            sp.HbF = model.HbF;
            sp.DatehbF = model.DatehbF;
            sp.HbS = model.HbS;
            sp.DatehbS = model.DatehbS;
            sp.HbA = model.HbA;
            sp.DatehbA = model.DatehbA;
            sp.HbBase = model.HbBase;
            sp.Retic = model.Retic;
            sp.Gbbase = model.Gbbase;
            sp.Pnn = model.Pnn;
            sp.PlaquetteBase = model.PlaquetteBase;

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
