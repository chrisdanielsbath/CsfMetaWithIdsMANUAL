/****************************
 * SubTypeFieldFamily_FkSubTypeFieldFamilySubTypeIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.SubTypeFieldFamily" /> models meet the requirements of the
    /// FK_SubTypeFieldFamily_SubTypeId foreign key constraint
    /// </summary>
    public partial class SubTypeFieldFamily_FkSubTypeFieldFamilySubTypeIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.SubTypeFieldFamily subTypeFieldFamily = (RazorModels.SubTypeFieldFamily)validationContext.ObjectInstance;

            if (subTypeFieldFamily.SubTypeId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.SubType referencedSubType = context.SubTypes
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.SubTypeId == subTypeFieldFamily.SubTypeId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedSubType == null)
                {
                    return new ValidationResult("The Sub Type could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
