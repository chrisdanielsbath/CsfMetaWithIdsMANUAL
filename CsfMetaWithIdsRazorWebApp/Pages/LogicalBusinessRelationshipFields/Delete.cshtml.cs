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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalBusinessRelationshipFields
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.LogicalBusinessRelationshipField" /> entity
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
        /// creates a new instance of the DeleteModel class for the LogicalBusinessRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.LogicalBusinessRelationshipField LogicalBusinessRelationshipField { get; set; }
        private RazorModels.Relationship Relationship { get; set; }

        /// <summary>
        /// The RelationshipId which partially defines the context for the LogicalBusinessRelationshipField that is to be deleted
        /// </summary>
        public int? RelationshipId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = LogicalBusinessRelationshipField?.RelationshipId;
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
            Relationship = LogicalBusinessRelationshipField?.Relationship;

            Breadcrumb_Model_ModelId = Relationship?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Relationship?.Model?.ValueString;

            Breadcrumb_Relationship_RelationshipId = Relationship?.RelationshipId;
            Breadcrumb_Relationship_ValueString = Relationship?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? logicalBusinessRelationshipFieldId)
        {
            if (logicalBusinessRelationshipFieldId == null)
            {
               return NotFound();
            }

            LogicalBusinessRelationshipField = await _context.LogicalBusinessRelationshipFields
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
                .FirstOrDefaultAsync(logicalBusinessRelationshipField => 
                        (logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId == logicalBusinessRelationshipFieldId));

            if (LogicalBusinessRelationshipField == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? logicalBusinessRelationshipFieldId)
        {
            if (logicalBusinessRelationshipFieldId == null)
            {
               return NotFound();
            }

            LogicalBusinessRelationshipField = await _context.LogicalBusinessRelationshipFields.FindAsync(logicalBusinessRelationshipFieldId);

            if (LogicalBusinessRelationshipField != null)
            {
                _context.LogicalBusinessRelationshipFields.Remove(LogicalBusinessRelationshipField);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { relationshipId = RelationshipId });
        }

        #endregion
    }
}
