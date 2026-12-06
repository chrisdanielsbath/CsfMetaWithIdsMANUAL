/****************************
 * LogicalBusinessRelationshipField_AkLogicalBusinessRelationshipFieldRelationshipIdChildFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.LogicalBusinessRelationshipField" /> models
    /// </summary>
    public partial class LogicalBusinessRelationshipField_AkLogicalBusinessRelationshipFieldRelationshipIdChildFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalBusinessRelationshipField logicalBusinessRelationshipField = (RazorModels.LogicalBusinessRelationshipField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.LogicalBusinessRelationshipField existingLogicalBusinessRelationshipField = context.LogicalBusinessRelationshipFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.RelationshipId == logicalBusinessRelationshipField.RelationshipId)
                        &&  (e.ChildFieldId == logicalBusinessRelationshipField.ChildFieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.LogicalBusinessRelationshipFieldId != logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingLogicalBusinessRelationshipField != null)
            {
                return new ValidationResult("The Relationship Id, Child Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
