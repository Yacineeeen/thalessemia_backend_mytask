using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;

namespace ThalasemiaBackEnd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SDiagnosticController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
       

        [HttpGet]
        public IActionResult Index()
        {
            var diag = _context.Sddiagnostics.ToList();
            return Ok(diag);
        }
        [HttpGet("sdiagnostics_AFFICHER{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var diag = await _context.Sddiagnostics.FirstOrDefaultAsync(m => m.PatientId== id);
            if (diag == null)
            {
                return NotFound();
                            }
            return Ok(diag);
        }
        [HttpPost("createSdiagnostics")]
        public async Task<ActionResult<Sddiagnostic>> Create(DiagVM model)
        {
            // Map the input model to your entity model
            var diag = new Sddiagnostic
            {
                PatientId = model.PatientId,
                Anemie = model.Anemie,
                Splenomegalie = model.Splenomegalie,
                ComplicationAigue = model.ComplicationAigue,
                SpecificationCa = model.SpecificationCa,
                EnqueteFamiliale = model.EnqueteFamiliale,
                SpecificationEf = model.SpecificationEf,
                Age = model.Age,
                Poids = model.Poids,
                Taille = model.Taille,
                Ictere = model.Ictere,
                SplenomegalieCourant = model.SplenomegalieCourant,
                Hemoglobine = model.Hemoglobine,
                Reticulocyte = model.Reticulocyte,
                NbrGlobulesBlancs = model.NbrGlobulesBlancs,
                TauxPlaquette = model.TauxPlaquette,
                Ferritine = model.Ferritine,
                ElectrophoreseAvantPremiereTransfusion = model.ElectrophoreseAvantPremiereTransfusion,
                HbHbA = model.HbHbA,
                HbA2 = model.HbA2,
                HbF = model.HbF,
                HbS = model.HbS,
                AutreHb = model.AutreHb
                // Add other properties here as needed
            };

            _context.Sddiagnostics.Add(diag);
            await _context.SaveChangesAsync();

            return Ok("TEST");
        }


        [HttpPost("editsdiagnostic/{id}")]
        public async Task<IActionResult> Edit(int id, DiagVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var diag = await _context.Sddiagnostics.FindAsync(id);

            if (diag == null)
            {
                return NotFound("diag not found");
            }

            // Update properties of the existing entity with values from the model
            diag.Anemie = model.Anemie;
            diag.Splenomegalie = model.Splenomegalie;
            diag.ComplicationAigue = model.ComplicationAigue;
            diag.SpecificationCa = model.SpecificationCa;
            diag.EnqueteFamiliale = model.EnqueteFamiliale;
            diag.SpecificationEf = model.SpecificationEf;
            diag.Age = model.Age;
            diag.Poids = model.Poids;
            diag.Taille = model.Taille;
            diag.Ictere = model.Ictere;
            diag.SplenomegalieCourant = model.SplenomegalieCourant;
            diag.Hemoglobine = model.Hemoglobine;
            diag.Reticulocyte = model.Reticulocyte;
                diag.NbrGlobulesBlancs = model.NbrGlobulesBlancs;
            diag.TauxPlaquette = model.TauxPlaquette;
            diag.Ferritine = model.Ferritine;
            diag.ElectrophoreseAvantPremiereTransfusion = model.ElectrophoreseAvantPremiereTransfusion;
            diag.HbHbA = model.HbHbA;
            diag.HbA2 = model.HbA2;
            diag.HbF = model.HbF;
            diag.HbS = model.HbS;
            diag.AutreHb = model.AutreHb;

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Exists(id))
                {
                    return NotFound("Patient not found");
                }
                else
                {
                    throw; // Handle other exceptions as needed
                }
            }

            return Ok(); // Or return appropriate response indicating success
        }

        private bool Exists(int id)
        {
            return _context.Sddiagnostics.Any(e => e.PatientId == id);
        }

    }


}
