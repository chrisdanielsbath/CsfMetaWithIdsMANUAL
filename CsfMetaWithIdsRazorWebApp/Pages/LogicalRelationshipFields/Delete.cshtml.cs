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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalRelationshipFields
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.LogicalRelationshipField" /> entity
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
        /// creates a new instance of the DeleteModel class for the LogicalRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.LogicalRelationshipField LogicalRelationshipField { get; set; }
        private RazorModels.Relationship Relationship { get; set; }

        /// <summary>
        /// The RelationshipId which partially defines the context for the LogicalRelationshipField that is to be deleted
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
        private void BuildBreadcrumb()
        {
            Relationship = LogicalRelationshipField?.Relationship;

            Breadcrumb_Model_ModelId = Relationship?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Relationship?.Model?.ValueString;

            Breadcrumb_Relationship_RelationshipId = Relationship?.RelationshipId;
            Breadcrumb_Relationship_ValueString = Relationship?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? logicalRelationshipFieldId)
        {
            if (logicalRelationshipFieldId == null)
            {
               return NotFound();
            }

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

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? logicalRelationshipFieldId)
        {
            if (logicalRelationshipFieldId == null)
            {
               return NotFound();
            }

            LogicalRelationshipField = await _context.LogicalRelationshipFields.FindAsync(logicalRelationshipFieldId);

            if (LogicalRelationshipField != null)
            {
                _context.LogicalRelationshipFields.Remove(LogicalRelationshipField);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { relationshipId = RelationshipId });
        }

        #endregion
    }
}
