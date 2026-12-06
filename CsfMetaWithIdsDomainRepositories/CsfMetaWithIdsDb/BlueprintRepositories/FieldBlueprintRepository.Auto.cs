/****************************
 * FieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.Field" /> entity
    /// </summary>
    public partial class FieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.Field, DbEntities.Field, ICsfMetaWithIdsDbUnitOfWork>,
        IFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public FieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.Field> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified field
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.Field field)
        {
            return new object[] { field.FieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.Field ToDbEntity(BlueprintModels.Field blueprintObj)
        {
            return (DbEntities.Field)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Field),
                typeof(DbEntities.Field));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.Field> ToDbEntities(IEnumerable<BlueprintModels.Field> blueprintObjects)
        {
            return (IEnumerable<DbEntities.Field>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Field>),
                typeof(IEnumerable<DbEntities.Field>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override BlueprintModels.Field ToBlueprintObject(DbEntities.Field field)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.Field result = (BlueprintModels.Field)BlueprintUnitOfWork.FromEntityMapper.Map(
                field,
                typeof(DbEntities.Field),
                typeof(BlueprintModels.Field));

            // sort nested objects
            BlueprintUnitOfWork.Fields.SortNestedObjects(new List<BlueprintModels.Field> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Field> ToBlueprintObjects(IEnumerable<DbEntities.Field> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Field> result = (IEnumerable<BlueprintModels.Field>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.Field>),
                typeof(IEnumerable<BlueprintModels.Field>));

            // sort nested objects
            BlueprintUnitOfWork.Fields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.Field, BlueprintModels.Field>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.Field> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.Field, BlueprintModels.Field>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Field>),
                typeof(IEnumerable<KeyValuePair<DbEntities.Field, BlueprintModels.Field>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Field> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.Field, BlueprintModels.Field>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Field> result = (IEnumerable<BlueprintModels.Field>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.Field, BlueprintModels.Field>>),
                typeof(IEnumerable<BlueprintModels.Field>));

            // sort nested objects
            BlueprintUnitOfWork.Fields.SortNestedObjects(result);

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
        public override BlueprintModels.Field GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string fieldName = (string)keyValues[2];
            return GetByModelNameEntityNameFieldName(
                modelName,
                entityName,
                fieldName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Field> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string fieldName = (string)keyValues[2];
            return await GetByModelNameEntityNameFieldNameAsync(
                modelName,
                entityName,
                fieldName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.Field> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a field to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Field, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.FieldName != null ? e.FieldName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Field, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.FieldId == default || e.FieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.Field fromBlueprintObj,
            IEnumerable<BlueprintModels.Field> toObjects)
        {
            foreach (BlueprintModels.Field obj in toObjects)
            {
                // populate the primary key within the object
                obj.FieldId = fromBlueprintObj.FieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.Field> items)
        {
            foreach (BlueprintModels.Field item in items)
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
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.Field> items)
        {
            foreach (BlueprintModels.Field item in items)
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
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.Field> items)
        {
            foreach (BlueprintModels.Field item in items)
            {
                if (item.FieldId == default || item.FieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.FieldId = DbUnitOfWork.Fields.GetFieldIdByModelNameEntityNameFieldName(
                            item.ModelName,
                            item.EntityName,
                            item.FieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.Field> items)
        {
            foreach (BlueprintModels.Field item in items)
            {
                if (item.FieldId == default || item.FieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.FieldId = await DbUnitOfWork.Fields.GetFieldIdByModelNameEntityNameFieldNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.FieldName);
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
            IEnumerable<BlueprintModels.Field> items,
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
            IEnumerable<BlueprintModels.Field> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public BlueprintModels.Field GetByFieldId(int fieldId)
        {
            // get the rich entity
            DbEntities.Field field =
                DbUnitOfWork.Fields.GetRichEntityByFieldId(
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(field);
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Field> GetByFieldIdAsync(int fieldId)
        {
            // get the rich entity
            DbEntities.Field field =
                await DbUnitOfWork.Fields.GetRichEntityByFieldIdAsync(
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(field);
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public BlueprintModels.Field GetByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.Field field =
                DbUnitOfWork.Fields.GetRichEntityByModelNameEntityNameFieldName(
                    modelName,
                    entityName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(field);
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Field> GetByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.Field field =
                await DbUnitOfWork.Fields.GetRichEntityByModelNameEntityNameFieldNameAsync(
                    modelName,
                    entityName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(field);
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public BlueprintModels.Field GetByEntityIdFieldName(
            int entityId,
            string fieldName)
        {
            // get the rich entity
            DbEntities.Field field =
                DbUnitOfWork.Fields.GetRichEntityByEntityIdFieldName(
                    entityId,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(field);
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Field> GetByEntityIdFieldNameAsync(
            int entityId,
            string fieldName)
        {
            // get the rich entity
            DbEntities.Field field =
                await DbUnitOfWork.Fields.GetRichEntityByEntityIdFieldNameAsync(
                    entityId,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(field);
        }

        #endregion
    }
}
