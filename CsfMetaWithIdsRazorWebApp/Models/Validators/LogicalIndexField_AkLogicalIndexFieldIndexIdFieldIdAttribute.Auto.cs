/****************************
 * LogicalIndexField_AkLogicalIndexFieldIndexIdFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.LogicalIndexField" /> models
    /// </summary>
    public partial class LogicalIndexField_AkLogicalIndexFieldIndexIdFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalIndexField logicalIndexField = (RazorModels.LogicalIndexField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.LogicalIndexField existingLogicalIndexField = context.LogicalIndexFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.IndexId == logicalIndexField.IndexId)
                        &&  (e.FieldId == logicalIndexField.FieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.LogicalIndexFieldId != logicalIndexField.LogicalIndexFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingLogicalIndexField != null)
            {
                return new ValidationResult("The Index Id, Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
