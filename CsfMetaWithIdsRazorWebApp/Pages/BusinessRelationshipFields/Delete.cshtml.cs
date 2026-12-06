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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.BusinessRelationshipFields
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.BusinessRelationshipField" /> entity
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
        /// creates a new instance of the DeleteModel class for the BusinessRelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.BusinessRelationshipField BusinessRelationshipField { get; set; }
        private RazorModels.Relationship Relationship { get; set; }

        /// <summary>
        /// The RelationshipId which partially defines the context for the BusinessRelationshipField that is to be deleted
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
        private void BuildBreadcrumb()
        {
            Relationship = BusinessRelationshipField?.Relationship;

            Breadcrumb_Model_ModelId = Relationship?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Relationship?.Model?.ValueString;

            Breadcrumb_Relationship_RelationshipId = Relationship?.RelationshipId;
            Breadcrumb_Relationship_ValueString = Relationship?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? businessRelationshipFieldId)
        {
            if (businessRelationshipFieldId == null)
            {
               return NotFound();
            }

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

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? businessRelationshipFieldId)
        {
            if (businessRelationshipFieldId == null)
            {
               return NotFound();
            }

            BusinessRelationshipField = await _context.BusinessRelationshipFields.FindAsync(businessRelationshipFieldId);

            if (BusinessRelationshipField != null)
            {
                _context.BusinessRelationshipFields.Remove(BusinessRelationshipField);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { relationshipId = RelationshipId });
        }

        #endregion
    }
}
