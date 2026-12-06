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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Relationships
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.Relationship" /> entity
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
        /// creates a new instance of the IndexModel class for the Relationship entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.Relationship> Relationships { get; set; }
        private RazorModels.Model Model { get; set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Relationships that are to be listed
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

            IQueryable<RazorModels.Relationship> relationshipQuery = _context.Relationships.AsQueryable<RazorModels.Relationship>();

            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ModelId == ModelId);
            }

            Relationships = await relationshipQuery
                .Include(relationship => relationship.Model)
                .Include(relationship => relationship.ChildEntity)
                .Include(relationship => relationship.ChildEntity.Model)
                .Include(relationship => relationship.ParentEntity)
                .Include(relationship => relationship.ParentEntity.Model)
                .Include(relationship => relationship.ParentIndex)
                .Include(relationship => relationship.ParentIndex.Entity)
                .Include(relationship => relationship.ParentIndex.Entity.Model)
                .Include(relationship => relationship.ChildFieldFamily)
                .Include(relationship => relationship.ChildFieldFamily.Entity)
                .Include(relationship => relationship.ChildFieldFamily.Entity.Model)
                .Include(relationship => relationship.ParentFieldFamily)
                .Include(relationship => relationship.ParentFieldFamily.Entity)
                .Include(relationship => relationship.ParentFieldFamily.Entity.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
