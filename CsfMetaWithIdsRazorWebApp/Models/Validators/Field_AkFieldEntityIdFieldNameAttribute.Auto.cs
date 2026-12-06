/****************************
 * Field_AkFieldEntityIdFieldNameAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.Field" /> models
    /// </summary>
    public partial class Field_AkFieldEntityIdFieldNameAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.Field field = (RazorModels.Field)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.Field existingField = context.Fields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.EntityId == field.EntityId)
                        &&  (e.FieldName == field.FieldName)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.FieldId != field.FieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingField != null)
            {
                return new ValidationResult("The Entity Id, Field Name must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
