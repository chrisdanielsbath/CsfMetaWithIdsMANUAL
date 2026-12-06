/****************************
 * Field_FkFieldFieldFamilyIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.Field" /> models meet the requirements of the
    /// FK_Field_FieldFamilyId foreign key constraint
    /// </summary>
    public partial class Field_FkFieldFieldFamilyIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.Field field = (RazorModels.Field)validationContext.ObjectInstance;

            if (field.FieldFamilyId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.FieldFamily referencedFieldFamily = context.FieldFamilies
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.FieldFamilyId == field.FieldFamilyId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedFieldFamily == null)
                {
                    return new ValidationResult("The Field Family could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
