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
    public class PatientController : Controller
        {
            private readonly Thalassemia2Context _context = new Thalassemia2Context();

            [HttpGet]
            public IActionResult Index()
            {
                var patients = _context.Patients.ToList();
                return Ok(patients);
            }
            [HttpGet("{id}")]
            public async Task<IActionResult> Details(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }
                var patient = await _context.Patients.FirstOrDefaultAsync(m => m.PatientId == id);
                if (patient == null)
                {
                    return NotFound();
                }
                return Ok(patient);
            }
            [HttpGet("startsWithAli")]
            public IActionResult GetPatientStartingWithAli()
            {
                var PatientStartingWithAli = _context.Patients.Where(m => m.Prenom.StartsWith("Ali")).ToList();
                return Ok(PatientStartingWithAli);
            }
            [HttpGet("id+numdossier")]
            public IActionResult Infos()
            {
                var patientInfo = _context.Patients.Select(p => new { p.PatientId, p.NumeroDossier }).ToList();
                return Ok(patientInfo);
            }
            [HttpGet("PatientInfo")]
            public IActionResult GetPatientInfo(string sortOrder)
            {
                IQueryable<Patient> patientQuery = _context.Patients;

                switch (sortOrder)
                {
                    case "asc":
                        patientQuery = patientQuery.OrderBy(p => p.NumeroDossier);
                        break;
                    case "desc":
                        patientQuery = patientQuery.OrderByDescending(p => p.NumeroDossier);
                        break;
                    default:
                        // Default to ascending order if sortOrder is not specified or invalid
                        patientQuery = patientQuery.OrderBy(p => p.NumeroDossier);
                        break;
                }

                var patientInfo = patientQuery
                                    .Select(p => new { p.PatientId, p.NumeroDossier })
                                    .ToList();

                return Ok(patientInfo);
            }
        /*
        public IActionResult Create()
        {
            return Ok();
        }*/

        [HttpPost("create2")]
     //   [ValidateAntiForgeryToken]

        public async Task<ActionResult<Patient>> Create2(PatientVM model)
        {
            
                // Map the input model to your entity model
                var patient = new Patient
                {
                    PatientId= model.PatientId,
                    NumeroDossier = model.NumeroDossier,
                    Prenom = model.Prenom,
                    Nom = model.Nom,
                    DateNaissance = model.DateNaissance,
                    Sexe = model.Sexe,
                    Residence = model.Residence,
                    Addresse = model.Addresse,
                    NumTelephone = model.NumTelephone,
                    Cnam = model.Cnam,
                    NiveauEducationId = model.NiveauEducationId,
                    ActivieProfessionnelle = model.ActivieProfessionnelle,
                    ConsanguiniteParents = model.ConsanguiniteParents,
                    SpecificationConsanguiniteParents = model.SpecificationConsanguiniteParents,
                    HemoglobinopathieFamiliale = model.HemoglobinopathieFamiliale,
                    Frere=model.Frere ,
                    Pere=model.Pere ,
                    Mere=model.Mere,
                    Soeur=model.Soeur ,
                    Autre=model.Autre ,
                    NbrSiblings=model.NbrSiblings,
                    NbrSiblingsAvecMaladie=model.NbrSiblingsAvecMaladie ,
                    NotionConseilGenetiquePourParents=model.NotionConseilGenetiquePourParents,
                    MaladieId = model.MaladieId,
                    DateInclusion=model.DateInclusion,
                    InclusionPar=model.InclusionPar,
                    RecycleBin=model.RecycleBin,
                    Archive=model.Archive,
                    RaisonArchive=model.RaisonArchive,
                    Hospitalisation=model.Hospitalisation,
                    NbrHospitalisation= model.NbrHospitalisation
                    // Add other properties here as needed
                };


                _context.Add(patient);
                _context.SaveChanges();

                // Optionally, you can return the inserted patient data
                return Ok();
            

            //return BadRequest(ModelState); // Return BadRequest if model state is not valid
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, PatientVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            // Update properties of the existing entity with values from the model
            patient.NumeroDossier = model.NumeroDossier;
            patient.Prenom = model.Prenom;
            patient.Nom = model.Nom;
            patient.DateNaissance = model.DateNaissance;
            patient.Sexe = model.Sexe;
            patient.Residence = model.Residence;
            patient.Addresse = model.Addresse;
            patient.NumTelephone = model.NumTelephone;
            patient.Cnam = model.Cnam;
            patient.NiveauEducationId = model.NiveauEducationId;
            patient.ActivieProfessionnelle = model.ActivieProfessionnelle;
            patient.ConsanguiniteParents = model.ConsanguiniteParents;
            patient.SpecificationConsanguiniteParents = model.SpecificationConsanguiniteParents;
            patient.HemoglobinopathieFamiliale = model.HemoglobinopathieFamiliale;
            patient.Frere = model.Frere;
            patient.Pere = model.Pere;
            patient.Mere = model.Mere;
            patient.Soeur = model.Soeur;
            patient.Autre = model.Autre;
            patient.NbrSiblings = model.NbrSiblings;
            patient.NbrSiblingsAvecMaladie = model.NbrSiblingsAvecMaladie;
            patient.NotionConseilGenetiquePourParents = model.NotionConseilGenetiquePourParents;
            patient.MaladieId = model.MaladieId;
            patient.DateInclusion = model.DateInclusion;
            patient.InclusionPar = model.InclusionPar;
            patient.RecycleBin = model.RecycleBin;
            patient.Archive = model.Archive;
            patient.RaisonArchive = model.RaisonArchive;
            patient.Hospitalisation = model.Hospitalisation;
            patient.NbrHospitalisation = model.NbrHospitalisation;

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

            return Ok(); // Or return appropriate response indicating success
        }

        // Helper method to check if a patient exists by ID
        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientId == id);
        }





    }
}
