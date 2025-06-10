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
    public class TherapieTransfusionnelleController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var therapies = _context.TherapieTransfusionnelles.ToList();
            return Ok(therapies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var therapies = await _context.TherapieTransfusionnelles.FirstOrDefaultAsync(m => m.PatientId == id);
            if (therapies == null)
            {
                return NotFound();
            }
            return Ok(therapies);
        }

        [HttpPost("create2")]
        public Task<ActionResult<TherapieTransfusionnelle>> Create2(TherapieTransfusionnelleVM model)
        {
            // Map the input model to your entity model
            var therapie = new TherapieTransfusionnelle
            {
                PatientId = model.PatientId,
                Transfusion = model.Transfusion,
                Age = model.Age,
                TotalNumbreTransfusion = model.TotalNumbreTransfusion,
                TransfusionOccasionnelle = model.TransfusionOccasionnelle,
                IndicationTransfusionOcca = model.IndicationTransfusionOcca,
                EchangeTransfusionOccasionnelle = model.EchangeTransfusionOccasionnelle,
                IndicationEchangeTransfusionOcca = model.IndicationTransfusionOcca,
                PreciserAutre = model.PreciserAutre,
                TransfusionReguliereSimple = model.TransfusionReguliereSimple,
                IndicationTransfusionReg = model.IndicationEchangeTransfusionReg ,
                DateDebTranssimple = model.DateDebTranssimple,
                TransfusionReguliereArretes = model.TransfusionReguliereArretes,
                DateArretesTransSimple = model.DateArretesTransSimple,
                EchangeTransfusionReguliers = model.EchangeTransfusionReguliers,
                IndicationEchangeTransfusionReg = model.IndicationEchangeTransfusionReg,
                DateDebEchangeTranssimple = model.DateDebEchangeTranssimple,
                EtpregulieresArretes = model.TransfusionReguliereArretes ,
                DateArretesEtp = model.DateArretesEtp ,
                Sang12moisAvantInclusion = model.Sang12moisAvantInclusion,
                TypeTransfusion = model.TypeTransfusion,
                NbreTransfusion = model.NbreTransfusion,
                AverageVolumeTranfusion = model.AverageVolumeTranfusion,
                CrRedScells = model.CrRedScells,
                DernierRai = model.DernierRai,
                TransfusionReaction = model.TransfusionReaction,
                SpecifiertransfusionReaction = model.SpecifiertransfusionReaction,
                VoieTransfusion = model.VoieTransfusion,

            };
            _context.TherapieTransfusionnelles.Add(therapie);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<TherapieTransfusionnelle>>(Ok());
        }


        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, TherapieTransfusionnelleVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var therapie = await _context.TherapieTransfusionnelles.FindAsync(id);

            if (therapie == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            therapie.Transfusion = model.Transfusion;
            therapie.Age = model.Age;
            therapie.TotalNumbreTransfusion = model.TotalNumbreTransfusion;
            therapie.TransfusionOccasionnelle = model.TransfusionOccasionnelle;
            therapie.IndicationTransfusionOcca = model.IndicationTransfusionOcca;
            therapie.EchangeTransfusionOccasionnelle = model.EchangeTransfusionOccasionnelle;
            therapie.IndicationEchangeTransfusionOcca = model.IndicationTransfusionOcca;
            therapie.PreciserAutre = model.PreciserAutre;
            therapie.TransfusionReguliereSimple = model.TransfusionReguliereSimple;
            therapie.IndicationTransfusionReg = model.IndicationEchangeTransfusionReg;
            therapie.DateDebTranssimple = model.DateDebTranssimple;
            therapie.TransfusionReguliereArretes = model.TransfusionReguliereArretes;
            therapie.DateArretesTransSimple = model.DateArretesTransSimple;
            therapie.EchangeTransfusionReguliers = model.EchangeTransfusionReguliers;
            therapie.IndicationEchangeTransfusionReg = model.IndicationEchangeTransfusionReg;
            therapie.DateDebEchangeTranssimple = model.DateDebEchangeTranssimple;
            therapie.EtpregulieresArretes = model.TransfusionReguliereArretes;
            therapie.DateArretesEtp = model.DateArretesEtp;
            therapie.Sang12moisAvantInclusion = model.Sang12moisAvantInclusion;
            therapie.TypeTransfusion = model.TypeTransfusion;
            therapie.NbreTransfusion = model.NbreTransfusion;
            therapie.AverageVolumeTranfusion = model.AverageVolumeTranfusion;
            therapie.CrRedScells = model.CrRedScells;
            therapie.DernierRai = model.DernierRai;
            therapie.TransfusionReaction = model.TransfusionReaction;
            therapie.SpecifiertransfusionReaction = model.SpecifiertransfusionReaction;
            therapie.VoieTransfusion = model.VoieTransfusion;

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
