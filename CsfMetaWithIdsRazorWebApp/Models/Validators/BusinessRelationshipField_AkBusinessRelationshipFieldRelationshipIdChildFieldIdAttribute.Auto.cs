/****************************
 * BusinessRelationshipField_AkBusinessRelationshipFieldRelationshipIdChildFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.BusinessRelationshipField" /> models
    /// </summary>
    public partial class BusinessRelationshipField_AkBusinessRelationshipFieldRelationshipIdChildFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.BusinessRelationshipField businessRelationshipField = (RazorModels.BusinessRelationshipField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.BusinessRelationshipField existingBusinessRelationshipField = context.BusinessRelationshipFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.RelationshipId == businessRelationshipField.RelationshipId)
                        &&  (e.ChildFieldId == businessRelationshipField.ChildFieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.BusinessRelationshipFieldId != businessRelationshipField.BusinessRelationshipFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingBusinessRelationshipField != null)
            {
                return new ValidationResult("The Relationship Id, Child Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
