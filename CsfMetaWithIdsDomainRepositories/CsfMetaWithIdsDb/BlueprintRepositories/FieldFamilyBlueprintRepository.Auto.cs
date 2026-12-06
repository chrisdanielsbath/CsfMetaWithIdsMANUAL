/****************************
 * FieldFamilyBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.FieldFamily" /> entity
    /// </summary>
    public partial class FieldFamilyBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.FieldFamily, DbEntities.FieldFamily, ICsfMetaWithIdsDbUnitOfWork>,
        IFieldFamilyBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public FieldFamilyBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.FieldFamily> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified fieldFamily
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.FieldFamily fieldFamily)
        {
            return new object[] { fieldFamily.FieldFamilyId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.FieldFamily ToDbEntity(BlueprintModels.FieldFamily blueprintObj)
        {
            return (DbEntities.FieldFamily)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.FieldFamily),
                typeof(DbEntities.FieldFamily));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.FieldFamily> ToDbEntities(IEnumerable<BlueprintModels.FieldFamily> blueprintObjects)
        {
            return (IEnumerable<DbEntities.FieldFamily>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.FieldFamily>),
                typeof(IEnumerable<DbEntities.FieldFamily>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override BlueprintModels.FieldFamily ToBlueprintObject(DbEntities.FieldFamily fieldFamily)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.FieldFamily result = (BlueprintModels.FieldFamily)BlueprintUnitOfWork.FromEntityMapper.Map(
                fieldFamily,
                typeof(DbEntities.FieldFamily),
                typeof(BlueprintModels.FieldFamily));

            // sort nested objects
            BlueprintUnitOfWork.FieldFamilies.SortNestedObjects(new List<BlueprintModels.FieldFamily> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.FieldFamily> ToBlueprintObjects(IEnumerable<DbEntities.FieldFamily> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.FieldFamily> result = (IEnumerable<BlueprintModels.FieldFamily>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.FieldFamily>),
                typeof(IEnumerable<BlueprintModels.FieldFamily>));

            // sort nested objects
            BlueprintUnitOfWork.FieldFamilies.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.FieldFamily> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.FieldFamily>),
                typeof(IEnumerable<KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.FieldFamily> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.FieldFamily> result = (IEnumerable<BlueprintModels.FieldFamily>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>>),
                typeof(IEnumerable<BlueprintModels.FieldFamily>));

            // sort nested objects
            BlueprintUnitOfWork.FieldFamilies.SortNestedObjects(result);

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
        public override BlueprintModels.FieldFamily GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string fieldFamilyName = (string)keyValues[2];
            return GetByModelNameEntityNameFieldFamilyName(
                modelName,
                entityName,
                fieldFamilyName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.FieldFamily> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string fieldFamilyName = (string)keyValues[2];
            return await GetByModelNameEntityNameFieldFamilyNameAsync(
                modelName,
                entityName,
                fieldFamilyName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.FieldFamily> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a fieldFamily to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.FieldFamily, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.FieldFamilyName != null ? e.FieldFamilyName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.FieldFamily, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.FieldFamilyId == default || e.FieldFamilyId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.FieldFamily fromBlueprintObj,
            IEnumerable<BlueprintModels.FieldFamily> toObjects)
        {
            foreach (BlueprintModels.FieldFamily obj in toObjects)
            {
                // populate the primary key within the object
                obj.FieldFamilyId = fromBlueprintObj.FieldFamilyId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.FieldFamily> items)
        {
            foreach (BlueprintModels.FieldFamily item in items)
            {
                // populate non-recursive foreign key fields
                if (item.EntityId == default || item.EntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != "")
                    {
                        item.EntityId = DbUnitOfWork.Entities.GetEntityIdByModelNameEntityName(
                            item.ModelName,
                            item.EntityName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.FieldFamily> items)
        {
            foreach (BlueprintModels.FieldFamily item in items)
            {
                // populate non-recursive foreign key fields
                if (item.EntityId == default || item.EntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != "")
                    {
                        item.EntityId = await DbUnitOfWork.Entities.GetEntityIdByModelNameEntityNameAsync(
                            item.ModelName,
                            item.EntityName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.FieldFamily> items)
        {
            foreach (BlueprintModels.FieldFamily item in items)
            {
                if (item.FieldFamilyId == default || item.FieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldFamilyName != default && item.FieldFamilyName != "")
                    {
                        item.FieldFamilyId = DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyName(
                            item.ModelName,
                            item.EntityName,
                            item.FieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.FieldFamily> items)
        {
            foreach (BlueprintModels.FieldFamily item in items)
            {
                if (item.FieldFamilyId == default || item.FieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldFamilyName != default && item.FieldFamilyName != "")
                    {
                        item.FieldFamilyId = await DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.FieldFamilyName);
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
            IEnumerable<BlueprintModels.FieldFamily> items,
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
            IEnumerable<BlueprintModels.FieldFamily> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public BlueprintModels.FieldFamily GetByFieldFamilyId(int fieldFamilyId)
        {
            // get the rich entity
            DbEntities.FieldFamily fieldFamily =
                DbUnitOfWork.FieldFamilies.GetRichEntityByFieldFamilyId(
                    fieldFamilyId);

            // transform the rich entity and return the result
            return ToBlueprintObject(fieldFamily);
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.FieldFamily> GetByFieldFamilyIdAsync(int fieldFamilyId)
        {
            // get the rich entity
            DbEntities.FieldFamily fieldFamily =
                await DbUnitOfWork.FieldFamilies.GetRichEntityByFieldFamilyIdAsync(
                    fieldFamilyId);

            // transform the rich entity and return the result
            return ToBlueprintObject(fieldFamily);
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public BlueprintModels.FieldFamily GetByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            // get the rich entity
            DbEntities.FieldFamily fieldFamily =
                DbUnitOfWork.FieldFamilies.GetRichEntityByModelNameEntityNameFieldFamilyName(
                    modelName,
                    entityName,
                    fieldFamilyName);

            // transform the rich entity and return the result
            return ToBlueprintObject(fieldFamily);
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.FieldFamily> GetByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            // get the rich entity
            DbEntities.FieldFamily fieldFamily =
                await DbUnitOfWork.FieldFamilies.GetRichEntityByModelNameEntityNameFieldFamilyNameAsync(
                    modelName,
                    entityName,
                    fieldFamilyName);

            // transform the rich entity and return the result
            return ToBlueprintObject(fieldFamily);
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public BlueprintModels.FieldFamily GetByEntityIdFieldFamilyName(
            int entityId,
            string fieldFamilyName)
        {
            // get the rich entity
            DbEntities.FieldFamily fieldFamily =
                DbUnitOfWork.FieldFamilies.GetRichEntityByEntityIdFieldFamilyName(
                    entityId,
                    fieldFamilyName);

            // transform the rich entity and return the result
            return ToBlueprintObject(fieldFamily);
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.FieldFamily> GetByEntityIdFieldFamilyNameAsync(
            int entityId,
            string fieldFamilyName)
        {
            // get the rich entity
            DbEntities.FieldFamily fieldFamily =
                await DbUnitOfWork.FieldFamilies.GetRichEntityByEntityIdFieldFamilyNameAsync(
                    entityId,
                    fieldFamilyName);

            // transform the rich entity and return the result
            return ToBlueprintObject(fieldFamily);
        }

        #endregion
    }
}
