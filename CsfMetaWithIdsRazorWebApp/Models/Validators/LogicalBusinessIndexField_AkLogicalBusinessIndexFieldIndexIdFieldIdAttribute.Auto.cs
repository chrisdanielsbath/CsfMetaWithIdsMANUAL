/****************************
 * LogicalBusinessIndexField_AkLogicalBusinessIndexFieldIndexIdFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.LogicalBusinessIndexField" /> models
    /// </summary>
    public partial class LogicalBusinessIndexField_AkLogicalBusinessIndexFieldIndexIdFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalBusinessIndexField logicalBusinessIndexField = (RazorModels.LogicalBusinessIndexField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.LogicalBusinessIndexField existingLogicalBusinessIndexField = context.LogicalBusinessIndexFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.IndexId == logicalBusinessIndexField.IndexId)
                        &&  (e.FieldId == logicalBusinessIndexField.FieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.LogicalBusinessIndexFieldId != logicalBusinessIndexField.LogicalBusinessIndexFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingLogicalBusinessIndexField != null)
            {
                return new ValidationResult("The Index Id, Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
