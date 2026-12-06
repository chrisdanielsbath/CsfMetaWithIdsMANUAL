/****************************
 * BusinessIndexField_FkBusinessIndexFieldFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.BusinessIndexField" /> models meet the requirements of the
    /// FK_BusinessIndexField_FieldId foreign key constraint
    /// </summary>
    public partial class BusinessIndexField_FkBusinessIndexFieldFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.BusinessIndexField businessIndexField = (RazorModels.BusinessIndexField)validationContext.ObjectInstance;

            if (businessIndexField.FieldId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.Field referencedField = context.Fields
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.FieldId == businessIndexField.FieldId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedField == null)
                {
                    return new ValidationResult("The Field could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
