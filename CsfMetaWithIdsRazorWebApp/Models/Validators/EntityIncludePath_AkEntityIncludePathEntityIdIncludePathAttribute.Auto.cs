/****************************
 * EntityIncludePath_AkEntityIncludePathEntityIdIncludePathAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.EntityIncludePath" /> models
    /// </summary>
    public partial class EntityIncludePath_AkEntityIncludePathEntityIdIncludePathAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.EntityIncludePath entityIncludePath = (RazorModels.EntityIncludePath)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.EntityIncludePath existingEntityIncludePath = context.EntityIncludePaths
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.EntityId == entityIncludePath.EntityId)
                        &&  (e.IncludePath == entityIncludePath.IncludePath)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.EntityIncludePathId != entityIncludePath.EntityIncludePathId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingEntityIncludePath != null)
            {
                return new ValidationResult("The Entity Id, Include Path must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
