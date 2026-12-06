/****************************
 * BusinessIndexField_AkBusinessIndexFieldIndexIdFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.BusinessIndexField" /> models
    /// </summary>
    public partial class BusinessIndexField_AkBusinessIndexFieldIndexIdFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.BusinessIndexField businessIndexField = (RazorModels.BusinessIndexField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.BusinessIndexField existingBusinessIndexField = context.BusinessIndexFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.IndexId == businessIndexField.IndexId)
                        &&  (e.FieldId == businessIndexField.FieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.BusinessIndexFieldId != businessIndexField.BusinessIndexFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingBusinessIndexField != null)
            {
                return new ValidationResult("The Index Id, Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
