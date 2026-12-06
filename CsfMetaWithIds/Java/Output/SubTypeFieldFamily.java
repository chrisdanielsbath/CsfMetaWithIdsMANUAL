/****************************
 * SubTypeFieldFamily.java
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
 * An association between a Sub Type and a Field Family
 */
@Entity
@Table(name = "SubTypeFieldFamily", schema = "dbo")
public class SubTypeFieldFamily {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "SubTypeFieldFamilyId")
    private Integer subTypeFieldFamilyId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "SubTypeId")
    private Integer subTypeId;

    @Column(name = "SubTypeName")
    private String subTypeName;

    @Column(name = "FieldFamilyId")
    private Integer fieldFamilyId;

    @Column(name = "FieldFamilyName")
    private String fieldFamilyName;

    @Column(name = "SubTypeFieldFamilySeqNo")
    private Integer subTypeFieldFamilySeqNo;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "SubTypeId")
    private SubType subType;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "FieldFamilyId")
    private FieldFamily fieldFamily;

    // end of region

    // Instance Properties region

    /**
     * The ID the Sub Type/Field Family combination
     */
    public Integer getSubTypeFieldFamilyId {
        return this.subTypeFieldFamilyId;
    }
    public void setSubTypeFieldFamilyId {
        subTypeFieldFamilyId = value;
    }

    /**
     * The ID the Sub Type
     */
    public Integer getSubTypeId {
        return this.subTypeId;
    }
    public void setSubTypeId {
        subTypeId = value;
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
     * The sequence number that determines the sort order of the current item within lists or collections
     */
    public Integer getSubTypeFieldFamilySeqNo {
        return this.subTypeFieldFamilySeqNo;
    }
    public void setSubTypeFieldFamilySeqNo {
        subTypeFieldFamilySeqNo = value;
    }

    /**
     * the associated SubType object
     * that is referenced using the SubTypeId property
     */
    public SubType getSubType {
        return this.subType;
    }
    public void setSubType {
        subType = value;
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

    // end of region
}
