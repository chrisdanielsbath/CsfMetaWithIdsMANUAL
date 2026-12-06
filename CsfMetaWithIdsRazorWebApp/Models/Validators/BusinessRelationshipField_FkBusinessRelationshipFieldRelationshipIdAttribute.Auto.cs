/****************************
 * BusinessRelationshipField_FkBusinessRelationshipFieldRelationshipIdAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to ensure <see cref="RazorModels.BusinessRelationshipField" /> models meet the requirements of the
    /// FK_BusinessRelationshipField_RelationshipId foreign key constraint
    /// </summary>
    public partial class BusinessRelationshipField_FkBusinessRelationshipFieldRelationshipIdAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.BusinessRelationshipField businessRelationshipField = (RazorModels.BusinessRelationshipField)validationContext.ObjectInstance;

            if (businessRelationshipField.RelationshipId != null)
            {
                CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

                #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                RazorModels.Relationship referencedRelationship = context.Relationships
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e =>
                                // find any matching item
                                (e.RelationshipId == businessRelationshipField.RelationshipId)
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
