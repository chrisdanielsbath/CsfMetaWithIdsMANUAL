/****************************
 * Model_AkModelModelNameAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.Model" /> models
    /// </summary>
    public partial class Model_AkModelModelNameAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.Model model = (RazorModels.Model)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.Model existingModel = context.Models
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.ModelName == model.ModelName)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.ModelId != model.ModelId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingModel != null)
            {
                return new ValidationResult("The Model Name must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
