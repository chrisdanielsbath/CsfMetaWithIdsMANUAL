/****************************
 * BusinessIndexField.java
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
 * A field that appears within the business variant of an Index in order to help consumers to find particular records
 */
@Entity
@Table(name = "BusinessIndexField", schema = "dbo")
public class BusinessIndexField {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "BusinessIndexFieldId")
    private Integer businessIndexFieldId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "IndexId")
    private Integer indexId;

    @Column(name = "IndexName")
    private String indexName;

    @Column(name = "DataTypeId")
    private Integer dataTypeId;

    @Column(name = "DataTypeName")
    private String dataTypeName;

    @Column(name = "FieldId")
    private Integer fieldId;

    @Column(name = "FieldName")
    private String fieldName;

    @Column(name = "SeqNo")
    private Integer seqNo;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "IndexId")
    private Index index;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "FieldId")
    private Field field;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="businessIndexField")
    private Set<BusinessRelationshipField> businessRelationshipFields;

    // end of region

    // Instance Properties region

    /**
     * The ID of the BusinessIndexField
     */
    public Integer getBusinessIndexFieldId {
        return this.businessIndexFieldId;
    }
    public void setBusinessIndexFieldId {
        businessIndexFieldId = value;
    }

    /**
     * The ID of the Index
     */
    public Integer getIndexId {
        return this.indexId;
    }
    public void setIndexId {
        indexId = value;
    }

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
     * The sequence number that determines the sort order of the current item within lists or collections
     */
    public Integer getSeqNo {
        return this.seqNo;
    }
    public void setSeqNo {
        seqNo = value;
    }

    /**
     * the associated Index object
     * that is referenced using the IndexId property
     */
    public Index getIndex {
        return this.index;
    }
    public void setIndex {
        index = value;
    }

    /**
     * the associated Field object
     * that is referenced using the FieldId property
     */
    public Field getField {
        return this.field;
    }
    public void setField {
        field = value;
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
