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
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Domains
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.Domain" /> entity
    /// </summary>
    [Authorize]
    public partial class EditModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        // the enum context from which enumerations will be retrieved
        private readonly EnumContext _enumContext;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EditModel class for the Domain entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public EditModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
            _enumContext = new EnumContext();
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Domain Domain { get; set; }
        private RazorModels.Model Model { get; set; }
        public SelectList ModelSL { get; private set; }
        public SelectList DataTypeSL { get; private set; }
        public SelectList EnumerationSL { get; private set; }
        public SelectList DomainTypeSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Domain that is to be edited
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Domain?.ModelId;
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
            if (Domain?.Model != null)
            {
                Model = Domain?.Model;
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
        public async Task<IActionResult> OnGetAsync(int domainId)
        {
            Domain = await _context.Domains
                .Include(domain => domain.Model)
                .Include(domain => domain.DataType)
                .Include(domain => domain.DataType.Model)
                .Include(domain => domain.Enumeration)
                .Include(domain => domain.Enumeration.DataType)
                .Include(domain => domain.Enumeration.Model)
                .Include(domain => domain.Enumeration.DataType.Model)
                .Include(domain => domain.BasedOnDomain)
                .Include(domain => domain.BasedOnDomain.DataType)
                .Include(domain => domain.BasedOnDomain.Enumeration)
                .Include(domain => domain.BasedOnDomain.Model)
                .Include(domain => domain.BasedOnDomain.DataType.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(domain => 
                        (domain.DomainId == domainId));

            if (Domain == null)
            {
                return NotFound();
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            await PopulatePropertiesForSearchablesAsync();

            if (ModelState.IsValid)
            {
                _context.Domains.Update(Domain);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { modelId = ModelId });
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

            IQueryable<RazorModels.Enumeration> enumerationQuery = _context.Enumerations
                    .AsQueryable<RazorModels.Enumeration>()
                    .Include(enumeration => enumeration.DataType);

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                modelQuery = modelQuery.Where(model => model.ModelId == ModelId);
                dataTypeQuery = dataTypeQuery.Where(dataType => dataType.ModelId == ModelId);
                enumerationQuery = enumerationQuery.Where(enumeration => enumeration.ModelId == ModelId);
            }

            // setup ModelSL
            ModelSL = new SelectList(
                await modelQuery.ToListAsync<RazorModels.Model>(),
                "PkString",
                "ValueString",
                Domain.ModelKeyString);

            // setup DataTypeSL
            DataTypeSL = new SelectList(
                await dataTypeQuery.ToListAsync<RazorModels.DataType>(),
                "PkString",
                "ValueString",
                Domain.DataTypeKeyString);

            // setup EnumerationSL
            EnumerationSL = new SelectList(
                await enumerationQuery.ToListAsync<RazorModels.Enumeration>(),
                "PkString",
                "ValueString",
                Domain.EnumerationKeyString);

            // setup DomainTypeSL
            DomainTypeSL = new SelectList(
                _enumContext.DomainTypeSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Domain.DomainType);
        }
        private async Task PopulatePropertiesForSearchablesAsync()
        {
            Domain.BasedOnDomain = await _context.Domains.FindAsync(Domain.BasedOnDomainId);
        }

        #endregion
    }
}
