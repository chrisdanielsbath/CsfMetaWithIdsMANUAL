/****************************
 * SubTypeRegistry.Auto.cs
 ****************************/
using System.Collections.Immutable;
using System.Linq;
using CsfMetaWithIds.Collections;
using DomainModels = CsfMetaWithIds.Domain;

namespace CsfMetaWithIds.DomainRegistryClasses
{
    /// <summary>
    /// Registry to manage the object-valued children of a particular SubType domain object
    /// </summary>
    internal partial class SubTypeRegistry
    {

        #region Instance Variables
        private readonly IndexedSet<DomainModels.SubTypeFieldFamily> subTypeFieldFamilies = new IndexedSet<DomainModels.SubTypeFieldFamily>(s => s.FieldFamilyName);

        #endregion

        #region Constructors
        internal SubTypeRegistry(DomainModels.SubType subType)
        {
            SubType = subType;
        }

        #endregion

        #region Instance Properties
        private DomainModels.SubType SubType { get; }
        internal EntityRegistry EntityRegistry { get; set; }
        internal IndexedSet<DomainModels.SubTypeFieldFamily> SubTypeFieldFamilies => subTypeFieldFamilies;

        #endregion

        #region "Find one" methods
        internal DomainModels.SubTypeFieldFamily FindSubTypeFieldFamilyByFieldFamilyName(string fieldFamilyName)
        {
            if (SubTypeFieldFamilies.ContainsKey(fieldFamilyName))
            {
                return SubTypeFieldFamilies.GetItem(fieldFamilyName);
            }
            return null;
        }

        #endregion
    }
}
