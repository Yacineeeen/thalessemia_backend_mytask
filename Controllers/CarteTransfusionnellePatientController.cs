using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;

namespace ThalasemiaBackEnd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarteTransfusionnellePatientController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();


        [HttpGet]
        public IActionResult Index()
        {
            var cartes = _context.CarteTransfusionnellePatients.ToList();
            return Ok(cartes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var cartes = await _context.CarteTransfusionnellePatients.FirstOrDefaultAsync(m => m.PatientId == id);
            if (cartes == null)
            {
                return NotFound();
            }
            return Ok(cartes);
        }

        [HttpPost("create2")]
        public Task<ActionResult<CarteTransfusionnellePatient>> Create2(CarteTransfusionnellePatientVM model)
        {
            // Map the input model to your entity model
            var carte = new CarteTransfusionnellePatient
            {
                PatientId = model.PatientId ,
                Abo = model.Abo,
                Rhesus = model.Rhesus,
                PhenotypeC = model.PhenotypeC,
                PhenotypeE = model.PhenotypeE,
                Kell =  model.Kell
                // Add other properties here as needed
            };
            _context.CarteTransfusionnellePatients.Add(carte);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<CarteTransfusionnellePatient>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, CarteTransfusionnellePatientVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var carte = await _context.CarteTransfusionnellePatients.FindAsync(id);

            if (carte == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            
            carte.Abo = model.Abo;
            carte.Rhesus = model.Rhesus;
            carte.PhenotypeC = model.PhenotypeC;
            carte.PhenotypeE = model.PhenotypeE;
            carte.Kell = model.Kell;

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
