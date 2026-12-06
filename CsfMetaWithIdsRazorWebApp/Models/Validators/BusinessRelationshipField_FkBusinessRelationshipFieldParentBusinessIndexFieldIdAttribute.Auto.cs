/****************************
 * BusinessRelationshipField_FkBusinessRelationshipFieldParentBusinessIndexFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.BusinessRelationshipField" /> models meet the requirements of the
    /// FK_BusinessRelationshipField_ParentBusinessIndexFieldId foreign key constraint
    /// </summary>
    public partial class BusinessRelationshipField_FkBusinessRelationshipFieldParentBusinessIndexFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.BusinessRelationshipField businessRelationshipField = (RazorModels.BusinessRelationshipField)validationContext.ObjectInstance;

            if (businessRelationshipField.ParentBusinessIndexFieldId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.BusinessIndexField referencedBusinessIndexField = context.BusinessIndexFields
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.BusinessIndexFieldId == businessRelationshipField.ParentBusinessIndexFieldId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedBusinessIndexField == null)
                {
                    return new ValidationResult("The Parent Business Index Field could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
