/****************************
 * BusinessIndexFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.BusinessIndexField" /> entity
    /// </summary>
    public partial class BusinessIndexFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.BusinessIndexField, DbEntities.BusinessIndexField, ICsfMetaWithIdsDbUnitOfWork>,
        IBusinessIndexFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public BusinessIndexFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.BusinessIndexField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified businessIndexField
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.BusinessIndexField businessIndexField)
        {
            return new object[] { businessIndexField.BusinessIndexFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.BusinessIndexField ToDbEntity(BlueprintModels.BusinessIndexField blueprintObj)
        {
            return (DbEntities.BusinessIndexField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.BusinessIndexField),
                typeof(DbEntities.BusinessIndexField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.BusinessIndexField> ToDbEntities(IEnumerable<BlueprintModels.BusinessIndexField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.BusinessIndexField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.BusinessIndexField>),
                typeof(IEnumerable<DbEntities.BusinessIndexField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override BlueprintModels.BusinessIndexField ToBlueprintObject(DbEntities.BusinessIndexField businessIndexField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.BusinessIndexField result = (BlueprintModels.BusinessIndexField)BlueprintUnitOfWork.FromEntityMapper.Map(
                businessIndexField,
                typeof(DbEntities.BusinessIndexField),
                typeof(BlueprintModels.BusinessIndexField));

            // sort nested objects
            BlueprintUnitOfWork.BusinessIndexFields.SortNestedObjects(new List<BlueprintModels.BusinessIndexField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.BusinessIndexField> ToBlueprintObjects(IEnumerable<DbEntities.BusinessIndexField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.BusinessIndexField> result = (IEnumerable<BlueprintModels.BusinessIndexField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.BusinessIndexField>),
                typeof(IEnumerable<BlueprintModels.BusinessIndexField>));

            // sort nested objects
            BlueprintUnitOfWork.BusinessIndexFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.BusinessIndexField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.BusinessIndexField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.BusinessIndexField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.BusinessIndexField> result = (IEnumerable<BlueprintModels.BusinessIndexField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>>),
                typeof(IEnumerable<BlueprintModels.BusinessIndexField>));

            // sort nested objects
            BlueprintUnitOfWork.BusinessIndexFields.SortNestedObjects(result);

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
        public override BlueprintModels.BusinessIndexField GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string indexName = (string)keyValues[2];
            string fieldName = (string)keyValues[3];
            return GetByModelNameEntityNameIndexNameFieldName(
                modelName,
                entityName,
                indexName,
                fieldName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.BusinessIndexField> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string indexName = (string)keyValues[2];
            string fieldName = (string)keyValues[3];
            return await GetByModelNameEntityNameIndexNameFieldNameAsync(
                modelName,
                entityName,
                indexName,
                fieldName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.BusinessIndexField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a businessIndexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.BusinessIndexField, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.IndexId.ToString() + "|"
                + e.FieldId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.BusinessIndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.BusinessIndexFieldId == default || e.BusinessIndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.BusinessIndexField fromBlueprintObj,
            IEnumerable<BlueprintModels.BusinessIndexField> toObjects)
        {
            foreach (BlueprintModels.BusinessIndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.BusinessIndexFieldId = fromBlueprintObj.BusinessIndexFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.BusinessIndexField> items)
        {
            foreach (BlueprintModels.BusinessIndexField item in items)
            {
                // populate non-recursive foreign key fields
                if (item.IndexId == default || item.IndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != "")
                    {
                        item.IndexId = DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexName(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName);
                    }
                }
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
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.BusinessIndexField> items)
        {
            foreach (BlueprintModels.BusinessIndexField item in items)
            {
                // populate non-recursive foreign key fields
                if (item.IndexId == default || item.IndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != "")
                    {
                        item.IndexId = await DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName);
                    }
                }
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
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.BusinessIndexField> items)
        {
            foreach (BlueprintModels.BusinessIndexField item in items)
            {
                if (item.BusinessIndexFieldId == default || item.BusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.BusinessIndexFieldId = DbUnitOfWork.BusinessIndexFields.GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName,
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
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.BusinessIndexField> items)
        {
            foreach (BlueprintModels.BusinessIndexField item in items)
            {
                if (item.BusinessIndexFieldId == default || item.BusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.BusinessIndexFieldId = await DbUnitOfWork.BusinessIndexFields.GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName,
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
            IEnumerable<BlueprintModels.BusinessIndexField> items,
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
            IEnumerable<BlueprintModels.BusinessIndexField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.BusinessIndexField GetByBusinessIndexFieldId(int businessIndexFieldId)
        {
            // get the rich entity
            DbEntities.BusinessIndexField businessIndexField =
                DbUnitOfWork.BusinessIndexFields.GetRichEntityByBusinessIndexFieldId(
                    businessIndexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessIndexField);
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.BusinessIndexField> GetByBusinessIndexFieldIdAsync(int businessIndexFieldId)
        {
            // get the rich entity
            DbEntities.BusinessIndexField businessIndexField =
                await DbUnitOfWork.BusinessIndexFields.GetRichEntityByBusinessIndexFieldIdAsync(
                    businessIndexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessIndexField);
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public BlueprintModels.BusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.BusinessIndexField businessIndexField =
                DbUnitOfWork.BusinessIndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldName(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessIndexField);
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.BusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.BusinessIndexField businessIndexField =
                await DbUnitOfWork.BusinessIndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessIndexField);
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public BlueprintModels.BusinessIndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.BusinessIndexField businessIndexField =
                DbUnitOfWork.BusinessIndexFields.GetRichEntityByIndexIdFieldId(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessIndexField);
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.BusinessIndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.BusinessIndexField businessIndexField =
                await DbUnitOfWork.BusinessIndexFields.GetRichEntityByIndexIdFieldIdAsync(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessIndexField);
        }

        #endregion
    }
}
