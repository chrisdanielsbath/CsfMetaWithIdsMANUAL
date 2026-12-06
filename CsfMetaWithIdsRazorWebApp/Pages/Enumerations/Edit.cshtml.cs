/****************************
 * Edit.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Enumerations
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.Enumeration" /> entity
    /// </summary>
    [Authorize]
    public partial class EditModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EditModel class for the Enumeration entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public EditModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Enumeration Enumeration { get; set; }
        private RazorModels.Model Model { get; set; }
        public SelectList ModelSL { get; private set; }
        public SelectList DataTypeSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Enumeration that is to be edited
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Enumeration?.ModelId;
                if (result != null)
                {
                    return result;
                }
                result = result = Model?.ModelId;
                if (result != null)
                {
                    return result;
                }
                // inspect query string
                string paramValue = Request.Query["modelId"];
                result = (string.IsNullOrWhiteSpace(paramValue) ? null : int.Parse(paramValue));
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }
        public int? Breadcrumb_Model_ModelId { get; private set; }
        public string Breadcrumb_Model_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private async Task BuildBreadcrumbAsync()
        {
            if (Enumeration?.Model != null)
            {
                Model = Enumeration?.Model;
            }
            else
            {
                Model = await _context.Models
                        .Where(model => model.ModelId == ModelId)
                        .FirstOrDefaultAsync();
            }

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int enumerationId)
        {
            Enumeration = await _context.Enumerations
                .Include(enumeration => enumeration.Model)
                .Include(enumeration => enumeration.DataType)
                .Include(enumeration => enumeration.DataType.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(enumeration => 
                        (enumeration.EnumerationId == enumerationId));

            if (Enumeration == null)
            {
                return NotFound();
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _context.Enumerations.Update(Enumeration);
                await _context.SaveChangesAsync();
                return RedirectToPage("Details", new { enumerationId = Enumeration.EnumerationId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        private async Task BuildDropdownsAsync()
        {
            // create basic queries
            IQueryable<RazorModels.Model> modelQuery = _context.Models
                    .AsQueryable<RazorModels.Model>();

            IQueryable<RazorModels.DataType> dataTypeQuery = _context.DataTypes
                    .AsQueryable<RazorModels.DataType>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                modelQuery = modelQuery.Where(model => model.ModelId == ModelId);
                dataTypeQuery = dataTypeQuery.Where(dataType => dataType.ModelId == ModelId);
            }

            // setup ModelSL
            ModelSL = new SelectList(
                await modelQuery.ToListAsync<RazorModels.Model>(),
                "PkString",
                "ValueString",
                Enumeration.ModelKeyString);

            // setup DataTypeSL
            DataTypeSL = new SelectList(
                await dataTypeQuery.ToListAsync<RazorModels.DataType>(),
                "PkString",
                "ValueString",
                Enumeration.DataTypeKeyString);
        }

        #endregion
    }
}
