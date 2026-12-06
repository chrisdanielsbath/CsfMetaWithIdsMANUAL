/****************************
 * DomainBlueprintRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Blueprint.Comparers;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositories
{
    /// <summary>
    /// Repository class for the <see cref="BlueprintModels.Domain" /> entity
    /// </summary>
    public partial class DomainBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.Domain, DbEntities.Domain, ICsfMetaWithIdsDbUnitOfWork>,
        IDomainBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public DomainBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.Domain> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified domain
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.Domain domain)
        {
            return new object[] { domain.DomainId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.Domain ToDbEntity(BlueprintModels.Domain blueprintObj)
        {
            return (DbEntities.Domain)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Domain),
                typeof(DbEntities.Domain));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.Domain> ToDbEntities(IEnumerable<BlueprintModels.Domain> blueprintObjects)
        {
            return (IEnumerable<DbEntities.Domain>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Domain>),
                typeof(IEnumerable<DbEntities.Domain>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override BlueprintModels.Domain ToBlueprintObject(DbEntities.Domain domain)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.Domain result = (BlueprintModels.Domain)BlueprintUnitOfWork.FromEntityMapper.Map(
                domain,
                typeof(DbEntities.Domain),
                typeof(BlueprintModels.Domain));

            // sort nested objects
            BlueprintUnitOfWork.Domains.SortNestedObjects(new List<BlueprintModels.Domain> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Domain> ToBlueprintObjects(IEnumerable<DbEntities.Domain> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Domain> result = (IEnumerable<BlueprintModels.Domain>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.Domain>),
                typeof(IEnumerable<BlueprintModels.Domain>));

            // sort nested objects
            BlueprintUnitOfWork.Domains.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.Domain> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Domain>),
                typeof(IEnumerable<KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Domain> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Domain> result = (IEnumerable<BlueprintModels.Domain>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>>),
                typeof(IEnumerable<BlueprintModels.Domain>));

            // sort nested objects
            BlueprintUnitOfWork.Domains.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        #endregion

        #region Methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override BlueprintModels.Domain GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string domainName = (string)keyValues[1];
            return GetByModelNameDomainName(
                modelName,
                domainName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Domain> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string domainName = (string)keyValues[1];
            return await GetByModelNameDomainNameAsync(
                modelName,
                domainName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.Domain> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a domain to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Domain, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.ModelId.ToString() + "|"
                + (e.DomainName != null ? e.DomainName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Domain, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.DomainId == default || e.DomainId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.Domain fromBlueprintObj,
            IEnumerable<BlueprintModels.Domain> toObjects)
        {
            foreach (BlueprintModels.Domain obj in toObjects)
            {
                // populate the primary key within the object
                obj.DomainId = fromBlueprintObj.DomainId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.Domain> items)
        {
            foreach (BlueprintModels.Domain item in items)
            {
                // populate non-recursive foreign key fields
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = DbUnitOfWork.Models.GetModelIdByModelName(
                            item.ModelName);
                    }
                }
                if (item.DataTypeId == default || item.DataTypeId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.DataTypeName != default && item.DataTypeName != "")
                    {
                        item.DataTypeId = DbUnitOfWork.DataTypes.GetDataTypeIdByModelNameDataTypeName(
                            item.ModelName,
                            item.DataTypeName);
                    }
                }
                if (item.EnumerationId == default || item.EnumerationId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EnumerationName != default && item.EnumerationName != "")
                    {
                        item.EnumerationId = DbUnitOfWork.Enumerations.GetEnumerationIdByModelNameEnumerationName(
                            item.ModelName,
                            item.EnumerationName);
                    }
                }
                // populate recursive foreign key fields
                if (item.BasedOnDomainId == default || item.BasedOnDomainId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.BasedOnDomainName != default && item.BasedOnDomainName != "")
                    {
                        item.BasedOnDomainId = DbUnitOfWork.Domains.GetDomainIdByModelNameDomainName(
                            item.ModelName,
                            item.BasedOnDomainName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.Domain> items)
        {
            foreach (BlueprintModels.Domain item in items)
            {
                // populate non-recursive foreign key fields
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = await DbUnitOfWork.Models.GetModelIdByModelNameAsync(
                            item.ModelName);
                    }
                }
                if (item.DataTypeId == default || item.DataTypeId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.DataTypeName != default && item.DataTypeName != "")
                    {
                        item.DataTypeId = await DbUnitOfWork.DataTypes.GetDataTypeIdByModelNameDataTypeNameAsync(
                            item.ModelName,
                            item.DataTypeName);
                    }
                }
                if (item.EnumerationId == default || item.EnumerationId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EnumerationName != default && item.EnumerationName != "")
                    {
                        item.EnumerationId = await DbUnitOfWork.Enumerations.GetEnumerationIdByModelNameEnumerationNameAsync(
                            item.ModelName,
                            item.EnumerationName);
                    }
                }
                // populate recursive foreign key fields
                if (item.BasedOnDomainId == default || item.BasedOnDomainId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.BasedOnDomainName != default && item.BasedOnDomainName != "")
                    {
                        item.BasedOnDomainId = await DbUnitOfWork.Domains.GetDomainIdByModelNameDomainNameAsync(
                            item.ModelName,
                            item.BasedOnDomainName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.Domain> items)
        {
            foreach (BlueprintModels.Domain item in items)
            {
                if (item.DomainId == default || item.DomainId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.DomainName != default && item.DomainName != "")
                    {
                        item.DomainId = DbUnitOfWork.Domains.GetDomainIdByModelNameDomainName(
                            item.ModelName,
                            item.DomainName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.Domain> items)
        {
            foreach (BlueprintModels.Domain item in items)
            {
                if (item.DomainId == default || item.DomainId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.DomainName != default && item.DomainName != "")
                    {
                        item.DomainId = await DbUnitOfWork.Domains.GetDomainIdByModelNameDomainNameAsync(
                            item.ModelName,
                            item.DomainName);
                    }
                }
            }
        }

        /// <summary>
        /// Renumbers nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void RenumberNestedObjects(
            IEnumerable<BlueprintModels.Domain> items,
            bool recurse = true)
        {
            // nothing to renumber
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.Domain> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        public BlueprintModels.Domain GetByDomainId(int domainId)
        {
            // get the rich entity
            DbEntities.Domain domain =
                DbUnitOfWork.Domains.GetRichEntityByDomainId(
                    domainId);

            // transform the rich entity and return the result
            return ToBlueprintObject(domain);
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Domain> GetByDomainIdAsync(int domainId)
        {
            // get the rich entity
            DbEntities.Domain domain =
                await DbUnitOfWork.Domains.GetRichEntityByDomainIdAsync(
                    domainId);

            // transform the rich entity and return the result
            return ToBlueprintObject(domain);
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public BlueprintModels.Domain GetByModelNameDomainName(
            string modelName,
            string domainName)
        {
            // get the rich entity
            DbEntities.Domain domain =
                DbUnitOfWork.Domains.GetRichEntityByModelNameDomainName(
                    modelName,
                    domainName);

            // transform the rich entity and return the result
            return ToBlueprintObject(domain);
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Domain> GetByModelNameDomainNameAsync(
            string modelName,
            string domainName)
        {
            // get the rich entity
            DbEntities.Domain domain =
                await DbUnitOfWork.Domains.GetRichEntityByModelNameDomainNameAsync(
                    modelName,
                    domainName);

            // transform the rich entity and return the result
            return ToBlueprintObject(domain);
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public BlueprintModels.Domain GetByModelIdDomainName(
            int modelId,
            string domainName)
        {
            // get the rich entity
            DbEntities.Domain domain =
                DbUnitOfWork.Domains.GetRichEntityByModelIdDomainName(
                    modelId,
                    domainName);

            // transform the rich entity and return the result
            return ToBlueprintObject(domain);
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Domain> GetByModelIdDomainNameAsync(
            int modelId,
            string domainName)
        {
            // get the rich entity
            DbEntities.Domain domain =
                await DbUnitOfWork.Domains.GetRichEntityByModelIdDomainNameAsync(
                    modelId,
                    domainName);

            // transform the rich entity and return the result
            return ToBlueprintObject(domain);
        }

        #endregion
    }
}
