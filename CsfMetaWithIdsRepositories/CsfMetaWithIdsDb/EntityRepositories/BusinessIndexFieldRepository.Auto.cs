/****************************
 * BusinessIndexFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.BusinessIndexField" /> entity
    /// </summary>
    public partial class BusinessIndexFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.BusinessIndexField>,
        IBusinessIndexFieldRepository
    {

        #region Constructors
        public BusinessIndexFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified businessIndexField
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.BusinessIndexField businessIndexField)
        {
            return new object[] { businessIndexField.BusinessIndexFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the businessIndexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessIndexField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.BusinessIndexFieldId == (int)keyValues[0]) && (e.BusinessIndexFieldId != default && e.BusinessIndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified businessIndexField
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessIndexField, bool>> GetPrimaryKeyPredicate(DbEntities.BusinessIndexField businessIndexField)
        {
            return (e => 
                (e.BusinessIndexFieldId == businessIndexField.BusinessIndexFieldId) && (e.BusinessIndexFieldId != default && e.BusinessIndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified businessIndexField
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessIndexField, bool>> GetLogicalKeyPredicate(DbEntities.BusinessIndexField businessIndexField)
        {
            return (e => 
                (e.IndexId == businessIndexField.IndexId) && 
                (e.FieldId == businessIndexField.FieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified businessIndexField
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.BusinessIndexField businessIndexField)
        {
            return new object[] { businessIndexField.ModelName, businessIndexField.EntityName, businessIndexField.IndexName, businessIndexField.FieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the businessIndexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessIndexField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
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
            DbEntities.BusinessIndexField from,
            DbEntities.BusinessIndexField to)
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
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.BusinessIndexField businessIndexField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.BusinessIndexField businessIndexField,
            out DbEntities.BusinessIndexField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.BusinessIndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.BusinessIndexFieldId == default || e.BusinessIndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int businessIndexFieldId = GetBusinessIndexFieldIdByIndexIdFieldId(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (businessIndexFieldId != default && businessIndexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.BusinessIndexFieldId = businessIndexFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.BusinessIndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.BusinessIndexFieldId == default || e.BusinessIndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int businessIndexFieldId = await GetBusinessIndexFieldIdByIndexIdFieldIdAsync(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (businessIndexFieldId != default && businessIndexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.BusinessIndexFieldId = businessIndexFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.BusinessIndexField> items)
        {
            foreach (DbEntities.BusinessIndexField item in items)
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
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.BusinessIndexField> items)
        {
            foreach (DbEntities.BusinessIndexField item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.BusinessRelationshipFields != null)
                {
                    foreach (DbEntities.BusinessRelationshipField childItem in item.BusinessRelationshipFields)
                    {
                        if (item.BusinessIndexFieldId != default && item.BusinessIndexFieldId != default(int))
                        {
                            childItem.ParentBusinessIndexFieldId = item.BusinessIndexFieldId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a businessIndexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.BusinessIndexField, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.BusinessIndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.BusinessIndexFieldId == default || e.BusinessIndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.BusinessIndexField fromEntity,
            IEnumerable<DbEntities.BusinessIndexField> toObjects)
        {
            foreach (DbEntities.BusinessIndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.BusinessIndexFieldId = fromEntity.BusinessIndexFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    businessIndexField =>
                        (businessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (businessIndexField.Index.Entity.EntityName == entityName)
                        && (businessIndexField.Index.IndexName == indexName)
                        && (businessIndexField.Field.FieldName == fieldName)))
                .Select(businessIndexField => businessIndexField.BusinessIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<int> GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    businessIndexField =>
                        (businessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (businessIndexField.Index.Entity.EntityName == entityName)
                        && (businessIndexField.Index.IndexName == indexName)
                        && (businessIndexField.Field.FieldName == fieldName)))
                .Select(businessIndexField => businessIndexField.BusinessIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public int GetBusinessIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            return (Find(
                    businessIndexField =>
                        (businessIndexField.IndexId == indexId)
                        && (businessIndexField.FieldId == fieldId)))
                .Select(businessIndexField => businessIndexField.BusinessIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<int> GetBusinessIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            return (await FindAsync(
                    businessIndexField =>
                        (businessIndexField.IndexId == indexId)
                        && (businessIndexField.FieldId == fieldId)))
                .Select(businessIndexField => businessIndexField.BusinessIndexFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessIndexField GetByBusinessIndexFieldId(int? businessIndexFieldId)
        {
            return (Find (
                    businessIndexField =>
                        (businessIndexField.BusinessIndexFieldId == businessIndexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessIndexField> GetByBusinessIndexFieldIdAsync(int? businessIndexFieldId)
        {
            return (await FindAsync (
                    businessIndexField =>
                        (businessIndexField.BusinessIndexFieldId == businessIndexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessIndexField GetRichEntityByBusinessIndexFieldId(int? businessIndexFieldId)
        {
            return (Find(
                    businessIndexField =>
                        (businessIndexField.BusinessIndexFieldId == businessIndexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessIndexField> GetRichEntityByBusinessIndexFieldIdAsync(int? businessIndexFieldId)
        {
            return (await FindAsync(
                    businessIndexField =>
                        (businessIndexField.BusinessIndexFieldId == businessIndexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.BusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find (
                    businessIndexField =>
                        (businessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (businessIndexField.Index.Entity.EntityName == entityName)
                        && (businessIndexField.Index.IndexName == indexName)
                        && (businessIndexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync (
                    businessIndexField =>
                        (businessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (businessIndexField.Index.Entity.EntityName == entityName)
                        && (businessIndexField.Index.IndexName == indexName)
                        && (businessIndexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.BusinessIndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    businessIndexField =>
                        (businessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (businessIndexField.Index.Entity.EntityName == entityName)
                        && (businessIndexField.Index.IndexName == indexName)
                        && (businessIndexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessIndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    businessIndexField =>
                        (businessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (businessIndexField.Index.Entity.EntityName == entityName)
                        && (businessIndexField.Index.IndexName == indexName)
                        && (businessIndexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessIndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find (
                    businessIndexField =>
                        (businessIndexField.IndexId == indexId)
                        && (businessIndexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessIndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync (
                    businessIndexField =>
                        (businessIndexField.IndexId == indexId)
                        && (businessIndexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessIndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find(
                    businessIndexField =>
                        (businessIndexField.IndexId == indexId)
                        && (businessIndexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessIndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync(
                    businessIndexField =>
                        (businessIndexField.IndexId == indexId)
                        && (businessIndexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
