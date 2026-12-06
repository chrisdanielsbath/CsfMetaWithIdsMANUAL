-- BusinessIndexField
CREATE TABLE dbo.BusinessIndexField (
    BusinessIndexFieldId int NOT NULL,
    IndexId int NOT NULL,
    FieldId int NOT NULL,
    SeqNo int NOT NULL,
    CONSTRAINT PK_BusinessIndexField PRIMARY KEY CLUSTERED (BusinessIndexFieldId)
)

CREATE UNIQUE INDEX AK_BusinessIndexField_IndexId_FieldId ON dbo.BusinessIndexField (IndexId, FieldId)
GO

-- BusinessRelationshipField
CREATE TABLE dbo.BusinessRelationshipField (
    BusinessRelationshipFieldId int NOT NULL,
    RelationshipId int NOT NULL,
    ChildFieldId int NOT NULL,
    ParentBusinessIndexFieldId int NOT NULL,
    CONSTRAINT PK_BusinessRelationshipField PRIMARY KEY CLUSTERED (BusinessRelationshipFieldId)
)

CREATE UNIQUE INDEX AK_BusinessRelationshipField_RelationshipId_ChildFieldId ON dbo.BusinessRelationshipField (RelationshipId, ChildFieldId)
GO

-- DataType
CREATE TABLE dbo.DataType (
    DataTypeId int NOT NULL,
    ModelId int NOT NULL,
    DataTypeName nvarchar(200) NOT NULL,
    SqlServerDataType nvarchar(200) NULL,
    OracleDataType nvarchar(200) NULL,
    MySqlDataType nvarchar(200) NULL,
    MongoDbDataType nvarchar(200) NULL,
    DotNetDataType nvarchar(200) NULL,
    JavaDataType nvarchar(200) NULL,
    XmlDataType nvarchar(200) NULL,
    ExampleValueAsString nvarchar(200) NULL,
    JsonDataType nvarchar(200) NULL,
    JsonFormat nvarchar(200) NULL,
    OpenApiDataType nvarchar(200) NULL,
    OpenApiFormat nvarchar(200) NULL,
    ErsDataType nvarchar(200) NULL,
    BasicDataType nvarchar(200) NULL,
    MinLength int NULL,
    MaxLength int NULL,
    MinValue decimal(18, 3) NULL,
    MaxValue decimal(18, 3) NULL,
    TotalDigits int NULL,
    DecimalPlaces int NULL,
    DatePrecision int NULL,
    HasLength bit NULL,
    HasTotalDigits bit NULL,
    HasDecimalPlaces bit NULL,
    HasIdentity bit NULL,
    HasDatePrecision bit NULL,
    CONSTRAINT PK_DataType PRIMARY KEY CLUSTERED (DataTypeId)
)

CREATE UNIQUE INDEX AK_DataType_ModelId_DataTypeName ON dbo.DataType (ModelId, DataTypeName)
GO

-- Domain
CREATE TABLE dbo.[Domain] (
    DomainId int NOT NULL,
    ModelId int NOT NULL,
    DomainName nvarchar(200) NOT NULL,
    DomainType nvarchar(200) NULL,
    DomainDescription nvarchar(400) NULL,
    DataTypeId int NULL,
    EnumerationId int NULL,
    BasedOnDomainId int NULL,
    ExampleValueAsString nvarchar(200) NULL,
    MinLength int NULL,
    MaxLength int NULL,
    MinValue decimal(18, 3) NULL,
    MaxValue decimal(18, 3) NULL,
    TotalDigits int NULL,
    DecimalPlaces int NULL,
    DatePrecision int NULL,
    CONSTRAINT PK_Domain PRIMARY KEY CLUSTERED (DomainId)
)

CREATE UNIQUE INDEX AK_Domain_ModelId_DomainName ON dbo.[Domain] (ModelId, DomainName)
GO

-- Entity
CREATE TABLE dbo.Entity (
    EntityId int NOT NULL,
    ModelId int NOT NULL,
    EntityName nvarchar(200) NOT NULL,
    DbSchemaName nvarchar(200) NULL,
    DbTableName nvarchar(200) NULL,
    EntityDescription nvarchar(400) NULL,
    IsCollectionItem bit NULL,
    ToStringExpression nvarchar(200) NULL,
    IsCreatable bit NULL,
    IsUpdatable bit NULL,
    IsDeletable bit NULL,
    CONSTRAINT PK_Entity PRIMARY KEY CLUSTERED (EntityId)
)

CREATE UNIQUE INDEX AK_Entity_ModelId_EntityName ON dbo.Entity (ModelId, EntityName)
GO

-- EntityIncludePath
CREATE TABLE dbo.EntityIncludePath (
    EntityIncludePathId int NOT NULL,
    EntityId int NOT NULL,
    IncludePath nvarchar(200) NOT NULL,
    SeqNo int NOT NULL,
    CONSTRAINT PK_EntityIncludePath PRIMARY KEY CLUSTERED (EntityIncludePathId)
)

CREATE UNIQUE INDEX AK_EntityIncludePath_EntityId_IncludePath ON dbo.EntityIncludePath (EntityId, IncludePath)
GO

-- Enumeration
CREATE TABLE dbo.Enumeration (
    EnumerationId int NOT NULL,
    ModelId int NOT NULL,
    EnumerationName nvarchar(200) NOT NULL,
    EnumerationDescription nvarchar(400) NULL,
    DataTypeId int NOT NULL,
    CONSTRAINT PK_Enumeration PRIMARY KEY CLUSTERED (EnumerationId)
)

CREATE UNIQUE INDEX AK_Enumeration_ModelId_EnumerationName ON dbo.Enumeration (ModelId, EnumerationName)
GO

-- EnumerationMember
CREATE TABLE dbo.EnumerationMember (
    EnumerationMemberId int NOT NULL,
    EnumerationId int NOT NULL,
    EnumeratedValue nvarchar(200) NOT NULL,
    EnumeratedValueDescription nvarchar(400) NULL,
    CONSTRAINT PK_EnumerationMember PRIMARY KEY CLUSTERED (EnumerationMemberId)
)

CREATE UNIQUE INDEX AK_EnumerationMember_EnumerationId_EnumeratedValue ON dbo.EnumerationMember (EnumerationId, EnumeratedValue)
GO

-- Field
CREATE TABLE dbo.Field (
    FieldId int NOT NULL,
    EntityId int NOT NULL,
    FieldName nvarchar(200) NOT NULL,
    DbColumnName nvarchar(200) NULL,
    DomainId int NOT NULL,
    IsNullable bit NULL,
    IsIdentity bit NULL,
    IsUpdatable bit NULL,
    FieldDescription nvarchar(400) NULL,
    FieldLabel nvarchar(200) NULL,
    ExampleValueAsString nvarchar(200) NULL,
    FieldUsage nvarchar(200) NULL,
    IsScalarFieldToSerialiseInPersistenceModel bit NULL,
    IsScalarFieldToSerialiseInDomainModel bit NULL,
    IsSeqNoField bit NULL,
    IsDiscriminatorField bit NULL,
    FieldFamilyId int NULL,
    PropertySeq int NULL,
    IsXmlAttribute bit NULL,
    CONSTRAINT PK_Field PRIMARY KEY CLUSTERED (FieldId)
)

CREATE UNIQUE INDEX AK_Field_EntityId_FieldName ON dbo.Field (EntityId, FieldName)
GO

-- FieldFamily
CREATE TABLE dbo.FieldFamily (
    FieldFamilyId int NOT NULL,
    EntityId int NOT NULL,
    FieldFamilyName nvarchar(200) NOT NULL,
    FieldFamilySeqNo int NOT NULL,
    CONSTRAINT PK_FieldFamily PRIMARY KEY CLUSTERED (FieldFamilyId)
)

CREATE UNIQUE INDEX AK_FieldFamily_EntityId_FieldFamilyName ON dbo.FieldFamily (EntityId, FieldFamilyName)
GO

-- Index
CREATE TABLE dbo.[Index] (
    IndexId int NOT NULL,
    EntityId int NOT NULL,
    IndexName nvarchar(200) NOT NULL,
    DbIndexName nvarchar(200) NULL,
    IndexType nvarchar(200) NULL,
    CONSTRAINT PK_Index PRIMARY KEY CLUSTERED (IndexId)
)

CREATE UNIQUE INDEX AK_Index_EntityId_IndexName ON dbo.[Index] (EntityId, IndexName)
GO

-- IndexField
CREATE TABLE dbo.IndexField (
    IndexFieldId int NOT NULL,
    IndexId int NOT NULL,
    FieldId int NOT NULL,
    SeqNo int NOT NULL,
    CONSTRAINT PK_IndexField PRIMARY KEY CLUSTERED (IndexFieldId)
)

CREATE UNIQUE INDEX AK_IndexField_IndexId_FieldId ON dbo.IndexField (IndexId, FieldId)
GO

-- LogicalBusinessIndexField
CREATE TABLE dbo.LogicalBusinessIndexField (
    LogicalBusinessIndexFieldId int NOT NULL,
    IndexId int NOT NULL,
    FieldId int NOT NULL,
    SeqNo int NOT NULL,
    CONSTRAINT PK_LogicalBusinessIndexField PRIMARY KEY CLUSTERED (LogicalBusinessIndexFieldId)
)

CREATE UNIQUE INDEX AK_LogicalBusinessIndexField_IndexId_FieldId ON dbo.LogicalBusinessIndexField (IndexId, FieldId)
GO

-- LogicalBusinessRelationshipField
CREATE TABLE dbo.LogicalBusinessRelationshipField (
    LogicalBusinessRelationshipFieldId int NOT NULL,
    RelationshipId int NOT NULL,
    ChildFieldId int NOT NULL,
    ParentLogicalBusinessIndexFieldId int NOT NULL,
    CONSTRAINT PK_LogicalBusinessRelationshipField PRIMARY KEY CLUSTERED (LogicalBusinessRelationshipFieldId)
)

CREATE UNIQUE INDEX AK_LogicalBusinessRelationshipField_RelationshipId_ChildFieldId ON dbo.LogicalBusinessRelationshipField (RelationshipId, ChildFieldId)
GO

-- LogicalIndexField
CREATE TABLE dbo.LogicalIndexField (
    LogicalIndexFieldId int NOT NULL,
    IndexId int NOT NULL,
    FieldId int NOT NULL,
    SeqNo int NOT NULL,
    CONSTRAINT PK_LogicalIndexField PRIMARY KEY CLUSTERED (LogicalIndexFieldId)
)

CREATE UNIQUE INDEX AK_LogicalIndexField_IndexId_FieldId ON dbo.LogicalIndexField (IndexId, FieldId)
GO

-- LogicalRelationshipField
CREATE TABLE dbo.LogicalRelationshipField (
    LogicalRelationshipFieldId int NOT NULL,
    RelationshipId int NOT NULL,
    ChildFieldId int NOT NULL,
    ParentLogicalIndexFieldId int NOT NULL,
    CONSTRAINT PK_LogicalRelationshipField PRIMARY KEY CLUSTERED (LogicalRelationshipFieldId)
)

CREATE UNIQUE INDEX AK_LogicalRelationshipField_RelationshipId_ChildFieldId ON dbo.LogicalRelationshipField (RelationshipId, ChildFieldId)
GO

-- Model
CREATE TABLE dbo.Model (
    ModelId int NOT NULL,
    ModelName nvarchar(200) NOT NULL,
    ModelPurpose nvarchar(200) NOT NULL,
    DefaultStringLength int NULL,
    CONSTRAINT PK_Model PRIMARY KEY CLUSTERED (ModelId)
)

CREATE UNIQUE INDEX AK_Model_ModelName ON dbo.Model (ModelName)
GO

-- Relationship
CREATE TABLE dbo.Relationship (
    RelationshipId int NOT NULL,
    ModelId int NOT NULL,
    RelationshipName nvarchar(200) NOT NULL,
    DbForeignKeyName nvarchar(200) NULL,
    ChildCollectionName nvarchar(200) NULL,
    ChildItemName nvarchar(200) NULL,
    ChildPropertySeq int NULL,
    ChildPropertyDescription nvarchar(400) NULL,
    ChildVerbPhrase nvarchar(200) NULL,
    ChildQualifier nvarchar(200) NULL,
    ChildEntityId int NOT NULL,
    ParentPropertyName nvarchar(200) NULL,
    ParentPropertyDescription nvarchar(400) NULL,
    ParentPropertySeq int NULL,
    ParentVerbPhrase nvarchar(200) NULL,
    ParentQualifier nvarchar(200) NULL,
    ParentEntityId int NOT NULL,
    ParentIndexId int NOT NULL,
    ChildFieldFamilyId int NOT NULL,
    ParentFieldFamilyId int NOT NULL,
    GrandparentQualifier nvarchar(200) NULL,
    ConceptualRelationshipType nvarchar(200) NULL,
    IsPropagating bit NULL,
    MinOccurrences int NULL,
    MaxOccurrences int NULL,
    SelectorType nvarchar(200) NULL,
    RelationshipType nvarchar(200) NULL,
    OutputExplicitXmlCollectionElement bit NULL,
    CONSTRAINT PK_Relationship PRIMARY KEY CLUSTERED (RelationshipId)
)

CREATE UNIQUE INDEX AK_Relationship_ModelId_RelationshipName ON dbo.Relationship (ModelId, RelationshipName)
GO

-- RelationshipField
CREATE TABLE dbo.RelationshipField (
    RelationshipFieldId int NOT NULL,
    RelationshipId int NOT NULL,
    ChildFieldId int NOT NULL,
    ParentIndexFieldId int NOT NULL,
    CONSTRAINT PK_RelationshipField PRIMARY KEY CLUSTERED (RelationshipFieldId)
)

CREATE UNIQUE INDEX AK_RelationshipField_RelationshipId_ChildFieldId ON dbo.RelationshipField (RelationshipId, ChildFieldId)
GO

-- SubType
CREATE TABLE dbo.SubType (
    SubTypeId int NOT NULL,
    EntityId int NOT NULL,
    SubTypeName nvarchar(200) NOT NULL,
    SubTypeSeqNo int NOT NULL,
    CONSTRAINT PK_SubType PRIMARY KEY CLUSTERED (SubTypeId)
)

CREATE UNIQUE INDEX AK_SubType_EntityId_SubTypeName ON dbo.SubType (EntityId, SubTypeName)
GO

-- SubTypeFieldFamily
CREATE TABLE dbo.SubTypeFieldFamily (
    SubTypeFieldFamilyId int NOT NULL,
    SubTypeId int NOT NULL,
    FieldFamilyId int NOT NULL,
    SubTypeFieldFamilySeqNo int NOT NULL,
    CONSTRAINT PK_SubTypeFieldFamily PRIMARY KEY CLUSTERED (SubTypeFieldFamilyId)
)

CREATE UNIQUE INDEX AK_SubTypeFieldFamily_SubTypeId_FieldFamilyId ON dbo.SubTypeFieldFamily (SubTypeId, FieldFamilyId)
GO

ALTER TABLE dbo.BusinessIndexField ADD CONSTRAINT FK_BusinessIndexField_FieldId FOREIGN KEY (FieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.BusinessRelationshipField ADD CONSTRAINT FK_BusinessRelationshipField_ChildFieldId FOREIGN KEY (ChildFieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.BusinessRelationshipField ADD CONSTRAINT FK_BusinessRelationshipField_ParentBusinessIndexFieldId FOREIGN KEY (ParentBusinessIndexFieldId) REFERENCES dbo.BusinessIndexField (BusinessIndexFieldId)
ALTER TABLE dbo.[Domain] ADD CONSTRAINT FK_Domain_BasedOnDomainId FOREIGN KEY (BasedOnDomainId) REFERENCES dbo.[Domain] (DomainId)
ALTER TABLE dbo.[Domain] ADD CONSTRAINT FK_Domain_DataTypeId FOREIGN KEY (DataTypeId) REFERENCES dbo.DataType (DataTypeId)
ALTER TABLE dbo.[Domain] ADD CONSTRAINT FK_Domain_EnumerationId FOREIGN KEY (EnumerationId) REFERENCES dbo.Enumeration (EnumerationId)
ALTER TABLE dbo.FieldFamily ADD CONSTRAINT FK_FieldFamily_EntityId FOREIGN KEY (EntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.Field ADD CONSTRAINT FK_Field_EntityId FOREIGN KEY (EntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.EntityIncludePath ADD CONSTRAINT FK_EntityIncludePath_EntityId FOREIGN KEY (EntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.[Index] ADD CONSTRAINT FK_Index_EntityId FOREIGN KEY (EntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.SubType ADD CONSTRAINT FK_SubType_EntityId FOREIGN KEY (EntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.Enumeration ADD CONSTRAINT FK_Enumeration_DataTypeId FOREIGN KEY (DataTypeId) REFERENCES dbo.DataType (DataTypeId)
ALTER TABLE dbo.EnumerationMember ADD CONSTRAINT FK_EnumerationMember_EnumerationId FOREIGN KEY (EnumerationId) REFERENCES dbo.Enumeration (EnumerationId)
ALTER TABLE dbo.Field ADD CONSTRAINT FK_Field_DomainId FOREIGN KEY (DomainId) REFERENCES dbo.[Domain] (DomainId)
ALTER TABLE dbo.Field ADD CONSTRAINT FK_Field_FieldFamilyId FOREIGN KEY (FieldFamilyId) REFERENCES dbo.FieldFamily (FieldFamilyId)
ALTER TABLE dbo.BusinessIndexField ADD CONSTRAINT FK_BusinessIndexField_IndexId FOREIGN KEY (IndexId) REFERENCES dbo.[Index] (IndexId)
ALTER TABLE dbo.IndexField ADD CONSTRAINT FK_IndexField_IndexId FOREIGN KEY (IndexId) REFERENCES dbo.[Index] (IndexId)
ALTER TABLE dbo.LogicalBusinessIndexField ADD CONSTRAINT FK_LogicalBusinessIndexField_IndexId FOREIGN KEY (IndexId) REFERENCES dbo.[Index] (IndexId)
ALTER TABLE dbo.LogicalIndexField ADD CONSTRAINT FK_LogicalIndexField_IndexId FOREIGN KEY (IndexId) REFERENCES dbo.[Index] (IndexId)
ALTER TABLE dbo.IndexField ADD CONSTRAINT FK_IndexField_FieldId FOREIGN KEY (FieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.LogicalBusinessIndexField ADD CONSTRAINT FK_LogicalBusinessIndexField_FieldId FOREIGN KEY (FieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.LogicalBusinessRelationshipField ADD CONSTRAINT FK_LogicalBusinessRelationshipField_ChildFieldId FOREIGN KEY (ChildFieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.LogicalBusinessRelationshipField ADD CONSTRAINT FK_LogicalBusinessRelationshipField_ParentLogicalBusinessIndexFieldId FOREIGN KEY (ParentLogicalBusinessIndexFieldId) REFERENCES dbo.LogicalBusinessIndexField (LogicalBusinessIndexFieldId)
ALTER TABLE dbo.LogicalIndexField ADD CONSTRAINT FK_LogicalIndexField_FieldId FOREIGN KEY (FieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.LogicalRelationshipField ADD CONSTRAINT FK_LogicalRelationshipField_ChildFieldId FOREIGN KEY (ChildFieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.LogicalRelationshipField ADD CONSTRAINT FK_LogicalRelationshipField_ParentLogicalIndexFieldId FOREIGN KEY (ParentLogicalIndexFieldId) REFERENCES dbo.LogicalIndexField (LogicalIndexFieldId)
ALTER TABLE dbo.DataType ADD CONSTRAINT FK_DataType_ModelId FOREIGN KEY (ModelId) REFERENCES dbo.Model (ModelId)
ALTER TABLE dbo.[Domain] ADD CONSTRAINT FK_Domain_ModelId FOREIGN KEY (ModelId) REFERENCES dbo.Model (ModelId)
ALTER TABLE dbo.Entity ADD CONSTRAINT FK_Entity_ModelId FOREIGN KEY (ModelId) REFERENCES dbo.Model (ModelId)
ALTER TABLE dbo.Enumeration ADD CONSTRAINT FK_Enumeration_ModelId FOREIGN KEY (ModelId) REFERENCES dbo.Model (ModelId)
ALTER TABLE dbo.Relationship ADD CONSTRAINT FK_Relationship_ModelId FOREIGN KEY (ModelId) REFERENCES dbo.Model (ModelId)
ALTER TABLE dbo.BusinessRelationshipField ADD CONSTRAINT FK_BusinessRelationshipField_RelationshipId FOREIGN KEY (RelationshipId) REFERENCES dbo.Relationship (RelationshipId)
ALTER TABLE dbo.Relationship ADD CONSTRAINT FK_Relationship_ChildEntityId FOREIGN KEY (ChildEntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.Relationship ADD CONSTRAINT FK_Relationship_ChildFieldFamilyId FOREIGN KEY (ChildFieldFamilyId) REFERENCES dbo.FieldFamily (FieldFamilyId)
ALTER TABLE dbo.LogicalBusinessRelationshipField ADD CONSTRAINT FK_LogicalBusinessRelationshipField_RelationshipId FOREIGN KEY (RelationshipId) REFERENCES dbo.Relationship (RelationshipId)
ALTER TABLE dbo.LogicalRelationshipField ADD CONSTRAINT FK_LogicalRelationshipField_RelationshipId FOREIGN KEY (RelationshipId) REFERENCES dbo.Relationship (RelationshipId)
ALTER TABLE dbo.Relationship ADD CONSTRAINT FK_Relationship_ParentEntityId FOREIGN KEY (ParentEntityId) REFERENCES dbo.Entity (EntityId)
ALTER TABLE dbo.Relationship ADD CONSTRAINT FK_Relationship_ParentFieldFamilyId FOREIGN KEY (ParentFieldFamilyId) REFERENCES dbo.FieldFamily (FieldFamilyId)
ALTER TABLE dbo.Relationship ADD CONSTRAINT FK_Relationship_ParentIndexId FOREIGN KEY (ParentIndexId) REFERENCES dbo.[Index] (IndexId)
ALTER TABLE dbo.RelationshipField ADD CONSTRAINT FK_RelationshipField_RelationshipId FOREIGN KEY (RelationshipId) REFERENCES dbo.Relationship (RelationshipId)
ALTER TABLE dbo.RelationshipField ADD CONSTRAINT FK_RelationshipField_ChildFieldId FOREIGN KEY (ChildFieldId) REFERENCES dbo.Field (FieldId)
ALTER TABLE dbo.RelationshipField ADD CONSTRAINT FK_RelationshipField_ParentIndexFieldId FOREIGN KEY (ParentIndexFieldId) REFERENCES dbo.IndexField (IndexFieldId)
ALTER TABLE dbo.SubTypeFieldFamily ADD CONSTRAINT FK_SubTypeFieldFamily_SubTypeId FOREIGN KEY (SubTypeId) REFERENCES dbo.SubType (SubTypeId)
ALTER TABLE dbo.SubTypeFieldFamily ADD CONSTRAINT FK_SubTypeFieldFamily_FieldFamilyId FOREIGN KEY (FieldFamilyId) REFERENCES dbo.FieldFamily (FieldFamilyId)

GO
