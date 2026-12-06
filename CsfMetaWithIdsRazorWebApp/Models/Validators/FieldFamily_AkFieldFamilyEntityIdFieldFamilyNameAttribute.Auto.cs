/****************************
 * FieldFamily_AkFieldFamilyEntityIdFieldFamilyNameAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.FieldFamily" /> models
    /// </summary>
    public partial class FieldFamily_AkFieldFamilyEntityIdFieldFamilyNameAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.FieldFamily fieldFamily = (RazorModels.FieldFamily)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.FieldFamily existingFieldFamily = context.FieldFamilies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.EntityId == fieldFamily.EntityId)
                        &&  (e.FieldFamilyName == fieldFamily.FieldFamilyName)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.FieldFamilyId != fieldFamily.FieldFamilyId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingFieldFamily != null)
            {
                return new ValidationResult("The Entity Id, Field Family Name must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
