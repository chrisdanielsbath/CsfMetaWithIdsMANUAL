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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalRelationshipFields
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.LogicalRelationshipField" /> entity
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
        /// creates a new instance of the EditModel class for the LogicalRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public EditModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.LogicalRelationshipField LogicalRelationshipField { get; set; }
        private RazorModels.Relationship Relationship { get; set; }
        public SelectList RelationshipSL { get; private set; }
        public SelectList ChildFieldSL { get; private set; }
        public SelectList ParentLogicalIndexFieldSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the LogicalRelationshipField that is to be edited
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
        /// The ChildEntityId which partially defines the context for the LogicalRelationshipField that is to be edited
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
        /// The ParentEntityId which partially defines the context for the LogicalRelationshipField that is to be edited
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
        /// The ParentIndexId which partially defines the context for the LogicalRelationshipField that is to be edited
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
        /// The RelationshipId which partially defines the context for the LogicalRelationshipField that is to be edited
        /// </summary>
        public int? RelationshipId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = LogicalRelationshipField?.RelationshipId;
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
            if (LogicalRelationshipField?.Relationship != null)
            {
                Relationship = LogicalRelationshipField?.Relationship;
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
        public async Task<IActionResult> OnGetAsync(int logicalRelationshipFieldId)
        {
            LogicalRelationshipField = await _context.LogicalRelationshipFields
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.Model)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ChildEntity)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ChildEntity.Model)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ParentEntity)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ParentEntity.Model)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ParentIndex)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ParentIndex.Entity)
                .Include(logicalRelationshipField => logicalRelationshipField.Relationship.ParentIndex.Entity.Model)
                .Include(logicalRelationshipField => logicalRelationshipField.ChildField)
                .Include(logicalRelationshipField => logicalRelationshipField.ChildField.Entity)
                .Include(logicalRelationshipField => logicalRelationshipField.ChildField.Entity.Model)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField.Field)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField.Index)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField.Index.Entity)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField.Index.Entity.Model)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField.Field.Entity)
                .Include(logicalRelationshipField => logicalRelationshipField.ParentLogicalIndexField.Field.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(logicalRelationshipField => 
                        (logicalRelationshipField.LogicalRelationshipFieldId == logicalRelationshipFieldId));

            if (LogicalRelationshipField == null)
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
                _context.LogicalRelationshipFields.Update(LogicalRelationshipField);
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

            IQueryable<RazorModels.LogicalIndexField> parentLogicalIndexFieldQuery = _context.LogicalIndexFields
                    .AsQueryable<RazorModels.LogicalIndexField>()
                    .Include(logicalIndexField => logicalIndexField.Field);

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ModelId == ModelId);
                childFieldQuery = childFieldQuery.Where(field => field.Entity.ModelId == ModelId);
                parentLogicalIndexFieldQuery = parentLogicalIndexFieldQuery.Where(logicalIndexField => logicalIndexField.Index.Entity.ModelId == ModelId);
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
                parentLogicalIndexFieldQuery = parentLogicalIndexFieldQuery.Where(logicalIndexField => logicalIndexField.Index.EntityId == ParentEntityId);
            }
            // adjust queries to reflect ParentIndexId
            if (!string.IsNullOrWhiteSpace(ParentIndexId.ToString()))
            {
                relationshipQuery = relationshipQuery.Where(relationship => relationship.ParentIndexId == ParentIndexId);
                parentLogicalIndexFieldQuery = parentLogicalIndexFieldQuery.Where(logicalIndexField => logicalIndexField.IndexId == ParentIndexId);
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
                LogicalRelationshipField.RelationshipKeyString);

            // setup ChildFieldSL
            ChildFieldSL = new SelectList(
                await childFieldQuery.ToListAsync<RazorModels.Field>(),
                "PkString",
                "ValueString",
                LogicalRelationshipField.ChildFieldKeyString);

            // setup ParentLogicalIndexFieldSL
            ParentLogicalIndexFieldSL = new SelectList(
                await parentLogicalIndexFieldQuery.ToListAsync<RazorModels.LogicalIndexField>(),
                "PkString",
                "ValueString",
                LogicalRelationshipField.ParentLogicalIndexFieldKeyString);
        }

        #endregion
    }
}
