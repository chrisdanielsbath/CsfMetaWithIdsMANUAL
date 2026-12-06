/****************************
 * SubTypeFieldFamily_AkSubTypeFieldFamilySubTypeIdFieldFamilyIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.SubTypeFieldFamily" /> models
    /// </summary>
    public partial class SubTypeFieldFamily_AkSubTypeFieldFamilySubTypeIdFieldFamilyIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.SubTypeFieldFamily subTypeFieldFamily = (RazorModels.SubTypeFieldFamily)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.SubTypeFieldFamily existingSubTypeFieldFamily = context.SubTypeFieldFamilies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.SubTypeId == subTypeFieldFamily.SubTypeId)
                        &&  (e.FieldFamilyId == subTypeFieldFamily.FieldFamilyId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.SubTypeFieldFamilyId != subTypeFieldFamily.SubTypeFieldFamilyId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingSubTypeFieldFamily != null)
            {
                return new ValidationResult("The Sub Type Id, Field Family Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
