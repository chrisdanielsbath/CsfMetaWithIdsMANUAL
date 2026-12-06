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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.EntityIncludePaths
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.EntityIncludePath" /> entity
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
        /// creates a new instance of the IndexModel class for the EntityIncludePath entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.EntityIncludePath> EntityIncludePaths { get; set; }
        private RazorModels.Entity Entity { get; set; }

        /// <summary>
        /// The EntityId which partially defines the context for the EntityIncludePaths that are to be listed
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["entityId"];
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
        public int? Breadcrumb_Entity_EntityId { get; private set; }
        public string Breadcrumb_Entity_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private async Task BuildBreadcrumbAsync()
        {
            Entity = await _context.Entities
                    .Where(entity => entity.EntityId == EntityId)
                    .Include(entity => entity.Model)
                    .FirstOrDefaultAsync();

            Breadcrumb_Model_ModelId = Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Entity?.ValueString;
        }
        public async Task OnGetAsync()
        {
            await BuildBreadcrumbAsync();

            IQueryable<RazorModels.EntityIncludePath> entityIncludePathQuery = _context.EntityIncludePaths.AsQueryable<RazorModels.EntityIncludePath>();

            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                entityIncludePathQuery = entityIncludePathQuery.Where(entityIncludePath => entityIncludePath.EntityId == EntityId);
            }

            EntityIncludePaths = await entityIncludePathQuery
                .Include(entityIncludePath => entityIncludePath.Entity)
                .Include(entityIncludePath => entityIncludePath.Entity.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
