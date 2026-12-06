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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalBusinessRelationshipFields
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.LogicalBusinessRelationshipField" /> entity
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
        /// creates a new instance of the IndexModel class for the LogicalBusinessRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields { get; set; }
        private RazorModels.Relationship Relationship { get; set; }

        /// <summary>
        /// The RelationshipId which partially defines the context for the LogicalBusinessRelationshipFields that are to be listed
        /// </summary>
        public int? RelationshipId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["relationshipId"];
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
        public int? Breadcrumb_Relationship_RelationshipId { get; private set; }
        public string Breadcrumb_Relationship_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private async Task BuildBreadcrumbAsync()
        {
            Relationship = await _context.Relationships
                    .Where(relationship => relationship.RelationshipId == RelationshipId)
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
                    .FirstOrDefaultAsync();

            Breadcrumb_Model_ModelId = Relationship?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Relationship?.Model?.ValueString;

            Breadcrumb_Relationship_RelationshipId = Relationship?.RelationshipId;
            Breadcrumb_Relationship_ValueString = Relationship?.ValueString;
        }
        public async Task OnGetAsync()
        {
            await BuildBreadcrumbAsync();

            IQueryable<RazorModels.LogicalBusinessRelationshipField> logicalBusinessRelationshipFieldQuery = _context.LogicalBusinessRelationshipFields.AsQueryable<RazorModels.LogicalBusinessRelationshipField>();

            if (!string.IsNullOrWhiteSpace(RelationshipId.ToString()))
            {
                logicalBusinessRelationshipFieldQuery = logicalBusinessRelationshipFieldQuery.Where(logicalBusinessRelationshipField => logicalBusinessRelationshipField.RelationshipId == RelationshipId);
            }

            LogicalBusinessRelationshipFields = await logicalBusinessRelationshipFieldQuery
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.Model)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ChildEntity)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ChildEntity.Model)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentEntity)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentEntity.Model)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentIndex)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentIndex.Entity)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentIndex.Entity.Model)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ChildField)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ChildField.Entity)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ChildField.Entity.Model)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField.Field)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField.Index)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField.Index.Entity)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField.Index.Entity.Model)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField.Field.Entity)
                .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField.Field.Entity.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
