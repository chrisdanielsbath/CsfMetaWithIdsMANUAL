/****************************
 * RelationshipField_AkRelationshipFieldRelationshipIdChildFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.RelationshipField" /> models
    /// </summary>
    public partial class RelationshipField_AkRelationshipFieldRelationshipIdChildFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.RelationshipField relationshipField = (RazorModels.RelationshipField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.RelationshipField existingRelationshipField = context.RelationshipFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.RelationshipId == relationshipField.RelationshipId)
                        &&  (e.ChildFieldId == relationshipField.ChildFieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.RelationshipFieldId != relationshipField.RelationshipFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingRelationshipField != null)
            {
                return new ValidationResult("The Relationship Id, Child Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
