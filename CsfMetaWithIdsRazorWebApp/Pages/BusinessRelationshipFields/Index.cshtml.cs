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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.BusinessRelationshipFields
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.BusinessRelationshipField" /> entity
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
        /// creates a new instance of the IndexModel class for the BusinessRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.BusinessRelationshipField> BusinessRelationshipFields { get; set; }
        private RazorModels.Relationship Relationship { get; set; }

        /// <summary>
        /// The RelationshipId which partially defines the context for the BusinessRelationshipFields that are to be listed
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

            IQueryable<RazorModels.BusinessRelationshipField> businessRelationshipFieldQuery = _context.BusinessRelationshipFields.AsQueryable<RazorModels.BusinessRelationshipField>();

            if (!string.IsNullOrWhiteSpace(RelationshipId.ToString()))
            {
                businessRelationshipFieldQuery = businessRelationshipFieldQuery.Where(businessRelationshipField => businessRelationshipField.RelationshipId == RelationshipId);
            }

            BusinessRelationshipFields = await businessRelationshipFieldQuery
                .Include(businessRelationshipField => businessRelationshipField.Relationship)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.Model)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ChildEntity)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ChildEntity.Model)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ParentEntity)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ParentEntity.Model)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ParentIndex)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ParentIndex.Entity)
                .Include(businessRelationshipField => businessRelationshipField.Relationship.ParentIndex.Entity.Model)
                .Include(businessRelationshipField => businessRelationshipField.ChildField)
                .Include(businessRelationshipField => businessRelationshipField.ChildField.Entity)
                .Include(businessRelationshipField => businessRelationshipField.ChildField.Entity.Model)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField.Field)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField.Index)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField.Index.Entity)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField.Index.Entity.Model)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField.Field.Entity)
                .Include(businessRelationshipField => businessRelationshipField.ParentBusinessIndexField.Field.Entity.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
