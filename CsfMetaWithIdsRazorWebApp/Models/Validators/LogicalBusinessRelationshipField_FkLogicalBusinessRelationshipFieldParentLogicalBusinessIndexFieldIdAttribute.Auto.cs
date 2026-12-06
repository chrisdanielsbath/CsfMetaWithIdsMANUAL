/****************************
 * LogicalBusinessRelationshipField_FkLogicalBusinessRelationshipFieldParentLogicalBusinessIndexFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.LogicalBusinessRelationshipField" /> models meet the requirements of the
    /// FK_LogicalBusinessRelationshipField_ParentLogicalBusinessIndexFieldId foreign key constraint
    /// </summary>
    public partial class LogicalBusinessRelationshipField_FkLogicalBusinessRelationshipFieldParentLogicalBusinessIndexFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalBusinessRelationshipField logicalBusinessRelationshipField = (RazorModels.LogicalBusinessRelationshipField)validationContext.ObjectInstance;

            if (logicalBusinessRelationshipField.ParentLogicalBusinessIndexFieldId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.LogicalBusinessIndexField referencedLogicalBusinessIndexField = context.LogicalBusinessIndexFields
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.LogicalBusinessIndexFieldId == logicalBusinessRelationshipField.ParentLogicalBusinessIndexFieldId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedLogicalBusinessIndexField == null)
                {
                    return new ValidationResult("The Parent Logical Business Index Field could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
