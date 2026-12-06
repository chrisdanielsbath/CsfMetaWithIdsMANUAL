/****************************
 * RelationshipField_FkRelationshipFieldParentIndexFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.RelationshipField" /> models meet the requirements of the
    /// FK_RelationshipField_ParentIndexFieldId foreign key constraint
    /// </summary>
    public partial class RelationshipField_FkRelationshipFieldParentIndexFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.RelationshipField relationshipField = (RazorModels.RelationshipField)validationContext.ObjectInstance;

            if (relationshipField.ParentIndexFieldId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.IndexField referencedIndexField = context.IndexFields
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.IndexFieldId == relationshipField.ParentIndexFieldId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedIndexField == null)
                {
                    return new ValidationResult("The Parent Index Field could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
