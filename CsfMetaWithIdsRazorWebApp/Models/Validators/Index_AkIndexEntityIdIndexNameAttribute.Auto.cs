/****************************
 * Index_AkIndexEntityIdIndexNameAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.Index" /> models
    /// </summary>
    public partial class Index_AkIndexEntityIdIndexNameAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.Index index = (RazorModels.Index)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.Index existingIndex = context.Indexes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.EntityId == index.EntityId)
                        &&  (e.IndexName == index.IndexName)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.IndexId != index.IndexId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingIndex != null)
            {
                return new ValidationResult("The Entity Id, Index Name must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
