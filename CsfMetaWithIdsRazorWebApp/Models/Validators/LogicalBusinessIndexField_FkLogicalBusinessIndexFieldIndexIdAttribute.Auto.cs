/****************************
 * LogicalBusinessIndexField_FkLogicalBusinessIndexFieldIndexIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.LogicalBusinessIndexField" /> models meet the requirements of the
    /// FK_LogicalBusinessIndexField_IndexId foreign key constraint
    /// </summary>
    public partial class LogicalBusinessIndexField_FkLogicalBusinessIndexFieldIndexIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalBusinessIndexField logicalBusinessIndexField = (RazorModels.LogicalBusinessIndexField)validationContext.ObjectInstance;

            if (logicalBusinessIndexField.IndexId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.Index referencedIndex = context.Indexes
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.IndexId == logicalBusinessIndexField.IndexId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedIndex == null)
                {
                    return new ValidationResult("The Index could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
