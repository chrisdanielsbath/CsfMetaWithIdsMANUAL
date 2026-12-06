/****************************
 * SubTypeFieldFamily_FkSubTypeFieldFamilyFieldFamilyIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.SubTypeFieldFamily" /> models meet the requirements of the
    /// FK_SubTypeFieldFamily_FieldFamilyId foreign key constraint
    /// </summary>
    public partial class SubTypeFieldFamily_FkSubTypeFieldFamilyFieldFamilyIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.SubTypeFieldFamily subTypeFieldFamily = (RazorModels.SubTypeFieldFamily)validationContext.ObjectInstance;

            if (subTypeFieldFamily.FieldFamilyId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.FieldFamily referencedFieldFamily = context.FieldFamilies
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.FieldFamilyId == subTypeFieldFamily.FieldFamilyId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedFieldFamily == null)
                {
                    return new ValidationResult("The Field Family could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
