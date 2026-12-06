/****************************
 * LogicalRelationshipField_AkLogicalRelationshipFieldRelationshipIdChildFieldIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.LogicalRelationshipField" /> models
    /// </summary>
    public partial class LogicalRelationshipField_AkLogicalRelationshipFieldRelationshipIdChildFieldIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalRelationshipField logicalRelationshipField = (RazorModels.LogicalRelationshipField)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.LogicalRelationshipField existingLogicalRelationshipField = context.LogicalRelationshipFields
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.RelationshipId == logicalRelationshipField.RelationshipId)
                        &&  (e.ChildFieldId == logicalRelationshipField.ChildFieldId)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.LogicalRelationshipFieldId != logicalRelationshipField.LogicalRelationshipFieldId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingLogicalRelationshipField != null)
            {
                return new ValidationResult("The Relationship Id, Child Field Id must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
