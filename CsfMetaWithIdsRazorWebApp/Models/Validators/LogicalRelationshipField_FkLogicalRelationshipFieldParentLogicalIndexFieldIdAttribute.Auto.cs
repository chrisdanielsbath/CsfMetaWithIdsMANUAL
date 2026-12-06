/****************************
 * LogicalRelationshipField_FkLogicalRelationshipFieldParentLogicalIndexFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.LogicalRelationshipField" /> models meet the requirements of the
    /// FK_LogicalRelationshipField_ParentLogicalIndexFieldId foreign key constraint
    /// </summary>
    public partial class LogicalRelationshipField_FkLogicalRelationshipFieldParentLogicalIndexFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalRelationshipField logicalRelationshipField = (RazorModels.LogicalRelationshipField)validationContext.ObjectInstance;

            if (logicalRelationshipField.ParentLogicalIndexFieldId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.LogicalIndexField referencedLogicalIndexField = context.LogicalIndexFields
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.LogicalIndexFieldId == logicalRelationshipField.ParentLogicalIndexFieldId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedLogicalIndexField == null)
                {
                    return new ValidationResult("The Parent Logical Index Field could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
