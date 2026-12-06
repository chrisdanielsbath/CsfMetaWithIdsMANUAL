/****************************
 * EditJson.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.IO;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using DomainModels = CsfMetaWithIds.Domain;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Models
{
    /// <summary>
    /// EditJson Model class for the <see cref="Model" /> domain object
    /// </summary>
    [Authorize]
    public partial class EditJsonModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        // the unit of work from which domain objects will be retrieved
        private readonly ICsfMetaWithIdsDbDomainUnitOfWork _domainUnitOfWork;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EditJsonModel class for the Model entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        /// <param name="domainUnitOfWork">the unit of work from which domain objects will be retrieved</param>
        public EditJsonModel(
            CsfMetaWithIdsDbModelsContext context,
            ICsfMetaWithIdsDbDomainUnitOfWork domainUnitOfWork)
        {
            _context = context;
            _domainUnitOfWork = domainUnitOfWork;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public DomainModels.Model Model { get; set; }
        public int? ModelId { get; private set; }

        [BindProperty]
        public string ModelJson
        {
            get
            {
                string json = JsonConvert.SerializeObject(Model);
                using (var stringReader = new StringReader(json))
                {
                    using (var stringWriter = new StringWriter())
                    {
                        var jsonReader = new JsonTextReader(stringReader);
                        var jsonWriter = new JsonTextWriter(stringWriter) { Formatting = Formatting.Indented };
                        jsonWriter.WriteToken(jsonReader);
                        return stringWriter.ToString();
                    }
                }
            }
            set
            {
                Model = JsonConvert.DeserializeObject<DomainModels.Model>(value);
            }
        }

        #endregion

        #region Instance Methods
        public async Task<IActionResult> OnGetAsync(int modelId)
        {
            ModelId = modelId;

            string modelName = (await _context.Models
                .AsNoTracking()
                .FirstOrDefaultAsync(model =>
                        (model.ModelId == modelId)))
                .ModelName;

            Model = await _domainUnitOfWork.Models
                .GetByModelNameAsync(modelName);

            if (Model == null)
            {
                return NotFound();
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _domainUnitOfWork.Models.Update(Model);
                await _domainUnitOfWork.SaveChangesAsync();

                int? modelId = (await _context.Models
                    .AsNoTracking()
                    .FirstOrDefaultAsync(model =>
                            (model.ModelName == Model.ModelName)))
                    .ModelId;

                return RedirectToPage("Details", new { modelId = modelId });
            }
            return Page();
        }

        #endregion
    }
}
