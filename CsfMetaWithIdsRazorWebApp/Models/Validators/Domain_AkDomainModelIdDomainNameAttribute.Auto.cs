/****************************
 * Domain_AkDomainModelIdDomainNameAttribute.Auto.cs
 ****************************/
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators
{
    /// <summary>
    /// Validator to prevent duplicate <see cref="RazorModels.Domain" /> models
    /// </summary>
    public partial class Domain_AkDomainModelIdDomainNameAttribute
        : ValidationAttribute
    {

        #region Instance Methods
#nullable enable
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            RazorModels.Domain domain = (RazorModels.Domain)validationContext.ObjectInstance;

            CsfMetaWithIdsDbModelsContext context = new CsfMetaWithIdsDbModelsContext();

            #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            RazorModels.Domain existingDomain = context.Domains
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                            // find any matching item
                            (e.ModelId == domain.ModelId)
                        &&  (e.DomainName == domain.DomainName)
                            // ...but ignore the item that shares the same primary key
                        &&  (    (e.DomainId != domain.DomainId)
                            )
                    )
                    .GetAwaiter()
                    .GetResult();
            #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            if (existingDomain != null)
            {
                return new ValidationResult("The Model Id, Domain Name must be unique");
            }

            return ValidationResult.Success;
        }
#nullable disable

        #endregion
    }
}
