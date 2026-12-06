/****************************
 * LogicalRelationshipField_FkLogicalRelationshipFieldRelationshipIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.LogicalRelationshipField" /> models meet the requirements of the
    /// FK_LogicalRelationshipField_RelationshipId foreign key constraint
    /// </summary>
    public partial class LogicalRelationshipField_FkLogicalRelationshipFieldRelationshipIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.LogicalRelationshipField logicalRelationshipField = (RazorModels.LogicalRelationshipField)validationContext.ObjectInstance;

            if (logicalRelationshipField.RelationshipId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.Relationship referencedRelationship = context.Relationships
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.RelationshipId == logicalRelationshipField.RelationshipId)
                         )
                        .GetAwaiter()
                        .GetResult();
                #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (referencedRelationship == null)
                {
                    return new ValidationResult("The Relationship could not be found");
                }
            }
            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
