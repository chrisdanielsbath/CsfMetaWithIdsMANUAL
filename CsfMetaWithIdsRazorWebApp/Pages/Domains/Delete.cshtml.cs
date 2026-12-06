/****************************
 * Delete.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Domains
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.Domain" /> entity
    /// </summary>
    [Authorize]
    public partial class DeleteModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the DeleteModel class for the Domain entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Domain Domain { get; set; }
        private RazorModels.Model Model { get; set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Domain that is to be deleted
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
        private void BuildBreadcrumb()
        {
            Model = Domain?.Model;

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? domainId)
        {
            if (domainId == null)
            {
               return NotFound();
            }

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

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? domainId)
        {
            if (domainId == null)
            {
               return NotFound();
            }

            Domain = await _context.Domains.FindAsync(domainId);

            if (Domain != null)
            {
                _context.Domains.Remove(Domain);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { modelId = ModelId });
        }

        #endregion
    }
}
