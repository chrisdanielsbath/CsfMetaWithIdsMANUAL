/****************************
 * Field.java
 ****************************/
Package CsfMetaWithIds.entity;

import java.io.Serializable;
import javax.persistence.Column;
import javax.persistence.Entity;
import javax.persistence.Table;
import javax.persistence.GeneratedValue;
import javax.persistence.GenerationType;
import javax.persistence.Id;
import javax.persistence.JoinColumn;
import javax.persistence.ManyToOne;
import javax.persistence.OneToMany;
import org.hibernate.annotations.Type;

/**
 * A scalar-valued property that appears within a class (i.e. within an Entity)
 */
@Entity
@Table(name = "Field", schema = "dbo")
public class Field {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "FieldId")
    private Integer fieldId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "FieldName")
    private String fieldName;

    @Column(name = "DbColumnName")
    private String dbColumnName;

    @Column(name = "DataTypeId")
    private Integer dataTypeId;

    @Column(name = "DataTypeName")
    private String dataTypeName;

    @Column(name = "DomainId")
    private Integer domainId;

    @Column(name = "DomainName")
    private String domainName;

    @Column(name = "IsNullable")
    private Boolean isNullable;

    @Column(name = "IsIdentity")
    private Boolean isIdentity;

    @Column(name = "IsUpdatable")
    private Boolean isUpdatable;

    @Column(name = "FieldDescription")
    private String fieldDescription;

    @Column(name = "FieldLabel")
    private String fieldLabel;

    @Column(name = "ExampleValueAsString")
    private String exampleValueAsString;

    @Column(name = "FieldUsage")
    private String fieldUsage;

    @Column(name = "IsScalarFieldToSerialiseInPersistenceModel")
    private Boolean isScalarFieldToSerialiseInPersistenceModel;

    @Column(name = "IsScalarFieldToSerialiseInDomainModel")
    private Boolean isScalarFieldToSerialiseInDomainModel;

    @Column(name = "IsSeqNoField")
    private Boolean isSeqNoField;

    @Column(name = "IsDiscriminatorField")
    private Boolean isDiscriminatorField;

    @Column(name = "FieldFamilyId")
    private Integer fieldFamilyId;

    @Column(name = "FieldFamilyName")
    private String fieldFamilyName;

    @Column(name = "PropertySeq")
    private Integer propertySeq;

    @Column(name = "IsXmlAttribute")
    private Boolean isXmlAttribute;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "EntityId")
    private Entity entity;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "DomainId")
    private Domain domain;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "FieldFamilyId")
    private FieldFamily fieldFamily;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<IndexField> indexFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<LogicalIndexField> logicalIndexFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<LogicalBusinessIndexField> logicalBusinessIndexFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<BusinessIndexField> businessIndexFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<RelationshipField> relationshipFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<LogicalRelationshipField> logicalRelationshipFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<LogicalBusinessRelationshipField> logicalBusinessRelationshipFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="field")
    private Set<BusinessRelationshipField> businessRelationshipFields;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Field
     */
    public Integer getFieldId {
        return this.fieldId;
    }
    public void setFieldId {
        fieldId = value;
    }

    /**
     * The ID of the Entity
     */
    public Integer getEntityId {
        return this.entityId;
    }
    public void setEntityId {
        entityId = value;
    }

    /**
     * The name of the Field
     */
    public String getFieldName {
        return this.fieldName;
    }
    public void setFieldName {
        fieldName = value;
    }

    /**
     * The name of the database column
     */
    public String getDbColumnName {
        return this.dbColumnName;
    }
    public void setDbColumnName {
        dbColumnName = value;
    }

    /**
     * The ID of the Domain
     */
    public Integer getDomainId {
        return this.domainId;
    }
    public void setDomainId {
        domainId = value;
    }

    /**
     * Reflects whether the field accepts null values
     */
    public Boolean getIsNullable {
        return this.isNullable;
    }
    public void setIsNullable {
        isNullable = value;
    }

    /**
     * Reflects whether the field contains an auto-generated integer identity value
     */
    public Boolean getIsIdentity {
        return this.isIdentity;
    }
    public void setIsIdentity {
        isIdentity = value;
    }

    /**
     * Reflects whether instances of the item can be updated by end users
     */
    public Boolean getIsUpdatable {
        return this.isUpdatable;
    }
    public void setIsUpdatable {
        isUpdatable = value;
    }

    /**
     * The description of the Field, typically beginning with the word 'The'
     */
    public String getFieldDescription {
        return this.fieldDescription;
    }
    public void setFieldDescription {
        fieldDescription = value;
    }

    /**
     * The label to be displayed next to this field when it appears within user interfaces
     */
    public String getFieldLabel {
        return this.fieldLabel;
    }
    public void setFieldLabel {
        fieldLabel = value;
    }

    /**
     * The string representation of an appropriate example value
     */
    public String getExampleValueAsString {
        return this.exampleValueAsString;
    }
    public void setExampleValueAsString {
        exampleValueAsString = value;
    }

    /**
     * Reflects the way in which the field should be implemented within each model
     */
    public String getFieldUsage {
        return this.fieldUsage;
    }
    public void setFieldUsage {
        fieldUsage = value;
    }

    /**
     * Reflects whether the field holds the scalar value within an entity that exists to represent a scalar value
     */
    public Boolean getIsScalarFieldToSerialiseInPersistenceModel {
        return this.isScalarFieldToSerialiseInPersistenceModel;
    }
    public void setIsScalarFieldToSerialiseInPersistenceModel {
        isScalarFieldToSerialiseInPersistenceModel = value;
    }

    /**
     * Reflects whether the field holds the scalar value that can be used to represent a domain object
     */
    public Boolean getIsScalarFieldToSerialiseInDomainModel {
        return this.isScalarFieldToSerialiseInDomainModel;
    }
    public void setIsScalarFieldToSerialiseInDomainModel {
        isScalarFieldToSerialiseInDomainModel = value;
    }

    /**
     * Reflects whether the field holds the sequence number that determines element ordering
     */
    public Boolean getIsSeqNoField {
        return this.isSeqNoField;
    }
    public void setIsSeqNoField {
        isSeqNoField = value;
    }

    /**
     * Reflects whether the field acts as the discriminator, differentiating between different subtypes
     */
    public Boolean getIsDiscriminatorField {
        return this.isDiscriminatorField;
    }
    public void setIsDiscriminatorField {
        isDiscriminatorField = value;
    }

    /**
     * The ID the Field Family
     */
    public Integer getFieldFamilyId {
        return this.fieldFamilyId;
    }
    public void setFieldFamilyId {
        fieldFamilyId = value;
    }

    /**
     * The sequence number that is used to determine the order in which properties should be listed
     */
    public Integer getPropertySeq {
        return this.propertySeq;
    }
    public void setPropertySeq {
        propertySeq = value;
    }

    /**
     * Reflects whether the field should be rendered as an XML Attribute within XML renderings of the entity
     */
    public Boolean getIsXmlAttribute {
        return this.isXmlAttribute;
    }
    public void setIsXmlAttribute {
        isXmlAttribute = value;
    }

    /**
     * the associated Entity object
     * that is referenced using the EntityId property
     */
    public Entity getEntity {
        return this.entity;
    }
    public void setEntity {
        entity = value;
    }

    /**
     * the associated Domain object
     * that is referenced using the DomainId property
     */
    public Domain getDomain {
        return this.domain;
    }
    public void setDomain {
        domain = value;
    }

    /**
     * the associated FieldFamily object
     * that is referenced using the FieldFamilyId property
     */
    public FieldFamily getFieldFamily {
        return this.fieldFamily;
    }
    public void setFieldFamily {
        fieldFamily = value;
    }

    /**
     * the set of child IndexField objects
     */
    public Set<IndexField> getIndexFields {
        return this.indexField;
    }
    public void setIndexFields {
        indexField = value;
    }

    /**
     * the set of child LogicalIndexField objects
     */
    public Set<LogicalIndexField> getLogicalIndexFields {
        return this.logicalIndexField;
    }
    public void setLogicalIndexFields {
        logicalIndexField = value;
    }

    /**
     * the set of child LogicalBusinessIndexField objects
     */
    public Set<LogicalBusinessIndexField> getLogicalBusinessIndexFields {
        return this.logicalBusinessIndexField;
    }
    public void setLogicalBusinessIndexFields {
        logicalBusinessIndexField = value;
    }

    /**
     * the set of child BusinessIndexField objects
     */
    public Set<BusinessIndexField> getBusinessIndexFields {
        return this.businessIndexField;
    }
    public void setBusinessIndexFields {
        businessIndexField = value;
    }

    /**
     * the set of child RelationshipField objects
     */
    public Set<RelationshipField> getRelationshipFields {
        return this.relationshipField;
    }
    public void setRelationshipFields {
        relationshipField = value;
    }

    /**
     * the set of child LogicalRelationshipField objects
     */
    public Set<LogicalRelationshipField> getLogicalRelationshipFields {
        return this.logicalRelationshipField;
    }
    public void setLogicalRelationshipFields {
        logicalRelationshipField = value;
    }

    /**
     * the set of child LogicalBusinessRelationshipField objects
     */
    public Set<LogicalBusinessRelationshipField> getLogicalBusinessRelationshipFields {
        return this.logicalBusinessRelationshipField;
    }
    public void setLogicalBusinessRelationshipFields {
        logicalBusinessRelationshipField = value;
    }

    /**
     * the set of child BusinessRelationshipField objects
     */
    public Set<BusinessRelationshipField> getBusinessRelationshipFields {
        return this.businessRelationshipField;
    }
    public void setBusinessRelationshipFields {
        businessRelationshipField = value;
    }

    // end of region
}
