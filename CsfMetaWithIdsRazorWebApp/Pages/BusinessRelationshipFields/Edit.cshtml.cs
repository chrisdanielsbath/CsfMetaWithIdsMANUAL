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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.BusinessRelationshipFields
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.BusinessRelationshipField" /> entity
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
        /// creates a new instance of the EditModel class for the BusinessRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public EditModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.BusinessRelationshipField BusinessRelationshipField { get; set; }
        private RazorModels.Relationship Relationship { get; set; }
        public SelectList RelationshipSL { get; private set; }
        public SelectList ChildFieldSL { get; private set; }
        public SelectList ParentBusinessIndexFieldSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the BusinessRelationshipField that is to be edited
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Relationship?.ModelId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The ChildEntityId which partially defines the context for the BusinessRelationshipField that is to be edited
        /// </summary>
        public int? ChildEntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Relationship?.ChildEntityId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The ParentEntityId which partially defines the context for the BusinessRelationshipField that is to be edited
        /// </summary>
        public int? ParentEntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Relationship?.ParentEntityId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The ParentIndexId which partially defines the context for the BusinessRelationshipField that is to be edited
        /// </summary>
        public int? ParentIndexId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Relationship?.ParentIndexId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The RelationshipId which partially defines the context for the BusinessRelationshipField that is to be edited
        /// </summary>
        public int? RelationshipId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = BusinessRelationshipField?.RelationshipId;
                if (result != null)
                {
                    return result;
                }
                result = result = Relationship?.RelationshipId;
                if (result != null)
                {
                    return result;
                }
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
            if (BusinessRelationshipField?.Relationship != null)
            {
                Relationship = BusinessRelationshipField?.Relationship;
            }
            else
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
            }

            Breadcrumb_Model_ModelId = Relationship?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Relationship?.Model?.ValueString;

            Breadcrumb_Relationship_RelationshipId = Relationship?.RelationshipId;
            Breadcrumb_Relationship_ValueString = Relationship?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int businessRelationshipFieldId)
        {
            BusinessRelationshipField = await _context.BusinessRelationshipFields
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
                .FirstOrDefaultAsync(businessRelationshipField => 
                        (businessRelationshipField.BusinessRelationshipFieldId == businessRelationshipFieldId));

            if (BusinessRelationshipField == null)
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
                _context.BusinessRelationshipFields.Update(BusinessRelationshipField);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { relationshipId = RelationshipId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        private async Task BuildDropdownsAsync()
        {
            // create basic queries
            IQueryable<RazorModels.Relationship> relationshipQuery = _context.Relationships
                    .AsQueryable<RazorModels.Relationship>();

            IQueryable<RazorModels.Field> childFieldQuery = _context.Fields
                    .AsQueryable<RazorModels.Field>();

            IQueryable<RazorModels.BusinessIndexField> parentBusinessIndexFieldQuery = _context.BusinessIndexFields
                    .AsQueryable<RazorModels.BusinessIndexField>()
                    .Include(businessIndexField => businessIndexField.Field);

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ModelId == ModelId);
                childFieldQuery = childFieldQuery.Where(field => field.Entity.ModelId == ModelId);
                parentBusinessIndexFieldQuery = parentBusinessIndexFieldQuery.Where(businessIndexField => businessIndexField.Index.Entity.ModelId == ModelId);
            }
            // adjust queries to reflect ChildEntityId
            if (!string.IsNullOrWhiteSpace(ChildEntityId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ChildEntityId == ChildEntityId);
                childFieldQuery = childFieldQuery.Where(field => field.EntityId == ChildEntityId);
            }
            // adjust queries to reflect ParentEntityId
            if (!string.IsNullOrWhiteSpace(ParentEntityId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ParentEntityId == ParentEntityId);
                parentBusinessIndexFieldQuery = parentBusinessIndexFieldQuery.Where(businessIndexField => businessIndexField.Index.EntityId == ParentEntityId);
            }
            // adjust queries to reflect ParentIndexId
            if (!string.IsNullOrWhiteSpace(ParentIndexId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ParentIndexId == ParentIndexId);
                parentBusinessIndexFieldQuery = parentBusinessIndexFieldQuery.Where(businessIndexField => businessIndexField.IndexId == ParentIndexId);
            }
            // adjust queries to reflect RelationshipId
            if (!string.IsNullOrWhiteSpace(RelationshipId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.RelationshipId == RelationshipId);
            }

            // setup RelationshipSL
            RelationshipSL = new SelectList(
                await relationshipQuery.ToListAsync<RazorModels.Relationship>(),
                "PkString",
                "ValueString",
                BusinessRelationshipField.RelationshipKeyString);

            // setup ChildFieldSL
            ChildFieldSL = new SelectList(
                await childFieldQuery.ToListAsync<RazorModels.Field>(),
                "PkString",
                "ValueString",
                BusinessRelationshipField.ChildFieldKeyString);

            // setup ParentBusinessIndexFieldSL
            ParentBusinessIndexFieldSL = new SelectList(
                await parentBusinessIndexFieldQuery.ToListAsync<RazorModels.BusinessIndexField>(),
                "PkString",
                "ValueString",
                BusinessRelationshipField.ParentBusinessIndexFieldKeyString);
        }

        #endregion
    }
}
