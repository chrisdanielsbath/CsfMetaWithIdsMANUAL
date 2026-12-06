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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.RelationshipFields
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.RelationshipField" /> entity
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
        /// creates a new instance of the DeleteModel class for the RelationshipField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.RelationshipField RelationshipField { get; set; }
        private RazorModels.Relationship Relationship { get; set; }

        /// <summary>
        /// The RelationshipId which partially defines the context for the RelationshipField that is to be deleted
        /// </summary>
        public int? RelationshipId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = RelationshipField?.RelationshipId;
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
            Relationship = RelationshipField?.Relationship;

            Breadcrumb_Model_ModelId = Relationship?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Relationship?.Model?.ValueString;

            Breadcrumb_Relationship_RelationshipId = Relationship?.RelationshipId;
            Breadcrumb_Relationship_ValueString = Relationship?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? relationshipFieldId)
        {
            if (relationshipFieldId == null)
            {
               return NotFound();
            }

            RelationshipField = await _context.RelationshipFields
                .Include(relationshipField => relationshipField.Relationship)
                .Include(relationshipField => relationshipField.Relationship.Model)
                .Include(relationshipField => relationshipField.Relationship.ChildEntity)
                .Include(relationshipField => relationshipField.Relationship.ChildEntity.Model)
                .Include(relationshipField => relationshipField.Relationship.ParentEntity)
                .Include(relationshipField => relationshipField.Relationship.ParentEntity.Model)
                .Include(relationshipField => relationshipField.Relationship.ParentIndex)
                .Include(relationshipField => relationshipField.Relationship.ParentIndex.Entity)
                .Include(relationshipField => relationshipField.Relationship.ParentIndex.Entity.Model)
                .Include(relationshipField => relationshipField.ChildField)
                .Include(relationshipField => relationshipField.ChildField.Entity)
                .Include(relationshipField => relationshipField.ChildField.Entity.Model)
                .Include(relationshipField => relationshipField.ParentIndexField)
                .Include(relationshipField => relationshipField.ParentIndexField.Field)
                .Include(relationshipField => relationshipField.ParentIndexField.Index)
                .Include(relationshipField => relationshipField.ParentIndexField.Index.Entity)
                .Include(relationshipField => relationshipField.ParentIndexField.Index.Entity.Model)
                .Include(relationshipField => relationshipField.ParentIndexField.Field.Entity)
                .Include(relationshipField => relationshipField.ParentIndexField.Field.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(relationshipField => 
                        (relationshipField.RelationshipFieldId == relationshipFieldId));

            if (RelationshipField == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? relationshipFieldId)
        {
            if (relationshipFieldId == null)
            {
               return NotFound();
            }

            RelationshipField = await _context.RelationshipFields.FindAsync(relationshipFieldId);

            if (RelationshipField != null)
            {
                _context.RelationshipFields.Remove(RelationshipField);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { relationshipId = RelationshipId });
        }

        #endregion
    }
}
