/****************************
 * IndexFieldRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityRepositories
{
    /// <summary>
    /// Repository class for the <see cref="DbEntities.IndexField" /> entity
    /// </summary>
    public partial class IndexFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.IndexField>,
        IIndexFieldRepository
    {

        #region Constructors
        public IndexFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified indexField
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.IndexField indexField)
        {
            return new object[] { indexField.IndexFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the indexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.IndexField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.IndexFieldId == (int)keyValues[0]) && (e.IndexFieldId != default && e.IndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified indexField
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.IndexField, bool>> GetPrimaryKeyPredicate(DbEntities.IndexField indexField)
        {
            return (e => 
                (e.IndexFieldId == indexField.IndexFieldId) && (e.IndexFieldId != default && e.IndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified indexField
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.IndexField, bool>> GetLogicalKeyPredicate(DbEntities.IndexField indexField)
        {
            return (e => 
                (e.IndexId == indexField.IndexId) && 
                (e.FieldId == indexField.FieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified indexField
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.IndexField indexField)
        {
            return new object[] { indexField.ModelName, indexField.EntityName, indexField.IndexName, indexField.FieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the indexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.IndexField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.IndexName == (string)keyValues[2]) && (e.IndexName != default && e.IndexName != "") && 
                (e.FieldName == (string)keyValues[3]) && (e.FieldName != default && e.FieldName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.IndexField from,
            DbEntities.IndexField to)
        {
            to.IndexId = from.IndexId;
            to.FieldId = from.FieldId;
            to.SeqNo = from.SeqNo;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Index");
            RichEntityIncludes.Add("Index.Entity");
            RichEntityIncludes.Add("Index.Entity.Model");
            RichEntityIncludes.Add("Field");
            RichEntityIncludes.Add("Field.Entity");
            RichEntityIncludes.Add("Field.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.IndexField indexField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="indexField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.IndexField indexField,
            out DbEntities.IndexField sterilisedEntity)
        {
            sterilisedEntity = null;
        }

        #endregion

        #region Methods that must be implemented separately within each concrete class

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.IndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.IndexFieldId == default || e.IndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int indexFieldId = GetIndexFieldIdByIndexIdFieldId(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (indexFieldId != default && indexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.IndexFieldId = indexFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.IndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.IndexFieldId == default || e.IndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int indexFieldId = await GetIndexFieldIdByIndexIdFieldIdAsync(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (indexFieldId != default && indexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.IndexFieldId = indexFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.IndexField> items)
        {
            foreach (DbEntities.IndexField item in items)
            {
                // populate foreign key fields
                if (item.Index != null)
                {
                    if (item.Index.IndexId != default && item.Index.IndexId != default(int))
                    {
                        item.IndexId = item.Index.IndexId;
                    }
                }
                if (item.Field != null)
                {
                    if (item.Field.FieldId != default && item.Field.FieldId != default(int))
                    {
                        item.FieldId = item.Field.FieldId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.IndexField> items)
        {
            foreach (DbEntities.IndexField item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.RelationshipFields != null)
                {
                    foreach (DbEntities.RelationshipField childItem in item.RelationshipFields)
                    {
                        if (item.IndexFieldId != default && item.IndexFieldId != default(int))
                        {
                            childItem.ParentIndexFieldId = item.IndexFieldId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a indexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.IndexField, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.IndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.IndexFieldId == default || e.IndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.IndexField fromEntity,
            IEnumerable<DbEntities.IndexField> toObjects)
        {
            foreach (DbEntities.IndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.IndexFieldId = fromEntity.IndexFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    indexField =>
                        (indexField.Index.Entity.Model.ModelName == modelName)
                        && (indexField.Index.Entity.EntityName == entityName)
                        && (indexField.Index.IndexName == indexName)
                        && (indexField.Field.FieldName == fieldName)))
                .Select(indexField => indexField.IndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<int> GetIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    indexField =>
                        (indexField.Index.Entity.Model.ModelName == modelName)
                        && (indexField.Index.Entity.EntityName == entityName)
                        && (indexField.Index.IndexName == indexName)
                        && (indexField.Field.FieldName == fieldName)))
                .Select(indexField => indexField.IndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public int GetIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            return (Find(
                    indexField =>
                        (indexField.IndexId == indexId)
                        && (indexField.FieldId == fieldId)))
                .Select(indexField => indexField.IndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<int> GetIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            return (await FindAsync(
                    indexField =>
                        (indexField.IndexId == indexId)
                        && (indexField.FieldId == fieldId)))
                .Select(indexField => indexField.IndexFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        public DbEntities.IndexField GetByIndexFieldId(int? indexFieldId)
        {
            return (Find (
                    indexField =>
                        (indexField.IndexFieldId == indexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.IndexField> GetByIndexFieldIdAsync(int? indexFieldId)
        {
            return (await FindAsync (
                    indexField =>
                        (indexField.IndexFieldId == indexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        public DbEntities.IndexField GetRichEntityByIndexFieldId(int? indexFieldId)
        {
            return (Find(
                    indexField =>
                        (indexField.IndexFieldId == indexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.IndexField> GetRichEntityByIndexFieldIdAsync(int? indexFieldId)
        {
            return (await FindAsync(
                    indexField =>
                        (indexField.IndexFieldId == indexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.IndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find (
                    indexField =>
                        (indexField.Index.Entity.Model.ModelName == modelName)
                        && (indexField.Index.Entity.EntityName == entityName)
                        && (indexField.Index.IndexName == indexName)
                        && (indexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.IndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync (
                    indexField =>
                        (indexField.Index.Entity.Model.ModelName == modelName)
                        && (indexField.Index.Entity.EntityName == entityName)
                        && (indexField.Index.IndexName == indexName)
                        && (indexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.IndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    indexField =>
                        (indexField.Index.Entity.Model.ModelName == modelName)
                        && (indexField.Index.Entity.EntityName == entityName)
                        && (indexField.Index.IndexName == indexName)
                        && (indexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.IndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    indexField =>
                        (indexField.Index.Entity.Model.ModelName == modelName)
                        && (indexField.Index.Entity.EntityName == entityName)
                        && (indexField.Index.IndexName == indexName)
                        && (indexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.IndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find (
                    indexField =>
                        (indexField.IndexId == indexId)
                        && (indexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.IndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync (
                    indexField =>
                        (indexField.IndexId == indexId)
                        && (indexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.IndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find(
                    indexField =>
                        (indexField.IndexId == indexId)
                        && (indexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.IndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync(
                    indexField =>
                        (indexField.IndexId == indexId)
                        && (indexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
