namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models
{
    public enum BasicDataType
    {
        String, 
        Integer, 
        Decimal, 
        Date, 
        Boolean, 
        Binary, 
        Xml
    }
    public enum ConceptualRelationshipType { UniqueContainer, Identifying, Descriptive }
    public enum DomainType { Basic, Enumeration, Restriction }
    public enum ErsDataType
    {
        BIGINT, 
        BINARY, 
        BIT, 
        CHAR, 
        COUNTER, 
        DATE, 
        DATETIME, 
        DATETIMEOFFSET, 
        DATETIMN, 
        DECIMAL, 
        DECIMALN, 
        DOUBLE_PRECISION, 
        FLOAT, 
        FLOATN, 
        GEOGRAPHY, 
        GEOMETRY, 
        HIERARCHYID, 
        IMAGE_slash_LONG_BINARY, 
        INTEGER, 
        INTERVAL, 
        INTN, 
        LONG_VARCHAR, 
        MLSLABEL_slash_VARCHAR, 
        MONEY, 
        MONEYN, 
        NCHAR, 
        NTEXT_slash_LONG_NVARCHAR, 
        NUMERIC, 
        NUMERICN, 
        NVARCHAR, 
        PICTURE, 
        REAL_slash_SMALLFLOAT, 
        ROWID_slash_VARCHAR, 
        ROWVERSION, 
        SERIAL_slash_INTEGER, 
        SMALLDATETIME, 
        SMALLINT, 
        SMALLMONEY, 
        TEXT, 
        TIME_slash_DATETIME, 
        TIMESTAMP_slash_DATE, 
        TINYINT, 
        UNIQUEID, 
        VARBINARY_slash_BLOB, 
        VARCHAR, 
        VARIANT, 
        XML
    }
    public enum FieldUsage { Common, Implied, PersistenceOnly, ImpliedInPersistenceOnly, ImpliedInPersistence }
    public enum IndexFieldType { IndexField, LogicalIndexField, LogicalBusinessField, BusinessField }
    public enum IndexType { InversionEntry, PrimaryKey, PrimaryKeyLogicalKey, AlternateKey, AlternateKeyLogicalKey }
    public enum JsonDataType
    {
        String, 
        Number, 
        Object, 
        Array, 
        Boolean, 
        Null
    }
    public enum ModelPurpose { Blueprint, Persistence, Domain, Presentation }
    public enum ModelStyle { Relational, Hierarchical, FullyNormalised }
    public enum OpenApiDataType
    {
        String, 
        Number, 
        Integer, 
        Boolean, 
        Array, 
        Object
    }
    public enum RelationshipDirection { ToPrimary, ToSecondary }
    public enum RelationshipFieldType { RelationshipField, LogicalRelationshipField, LogicalBusinessRelationshipField, BusinessRelationshipField }
    public enum RelationshipType
    {
        Reference, 
        ParentChild, 
        NestedObject, 
        DescriptiveReference, 
        Subtype, 
        UniqueChild, 
        PassThrough
    }
    public enum SelectorType { Dropdown, Searchable }
    public enum SimpleRelationshipType { NestingRelationship, ReferenceRelationship, SubtypeRelationship, PassThrough }
}