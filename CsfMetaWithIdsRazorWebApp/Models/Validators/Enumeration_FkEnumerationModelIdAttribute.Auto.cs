/****************************
 * Enumeration_FkEnumerationModelIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.Enumeration" /> models meet the requirements of the
    /// FK_Enumeration_ModelId foreign key constraint
    /// </summary>
    public partial class Enumeration_FkEnumerationModelIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.Enumeration enumeration = (RazorModels.Enumeration)validationContext.ObjectInstance;

            if (enumeration.ModelId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.Model referencedModel = context.Models
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.ModelId == enumeration.ModelId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedModel == null)
                {
                    return new ValidationResult("The Model could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
