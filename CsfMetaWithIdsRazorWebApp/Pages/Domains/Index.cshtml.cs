/****************************
 * Index.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Domains
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.Domain" /> entity
    /// </summary>
    [Authorize]
    public partial class IndexModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the IndexModel class for the Domain entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.Domain> Domains { get; set; }
        private RazorModels.Model Model { get; set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Domains that are to be listed
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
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
            Model = await _context.Models
                    .Where(model => model.ModelId == ModelId)
                    .FirstOrDefaultAsync();

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task OnGetAsync()
        {
            await BuildBreadcrumbAsync();

            IQueryable<RazorModels.Domain> domainQuery = _context.Domains.AsQueryable<RazorModels.Domain>();

            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                domainQuery = domainQuery.Where(domain => domain.ModelId == ModelId);
            }

            Domains = await domainQuery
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
                .ToListAsync();
        }

        #endregion
    }
}
