/****************************
 * FieldFamily.java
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
 * A family of fields within an entity
 */
@Entity
@Table(name = "FieldFamily", schema = "dbo")
public class FieldFamily {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "FieldFamilyId")
    private Integer fieldFamilyId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "FieldFamilyName")
    private String fieldFamilyName;

    @Column(name = "FieldFamilySeqNo")
    private Integer fieldFamilySeqNo;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "EntityId")
    private Entity entity;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="fieldFamily")
    private Set<Field> fields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="fieldFamily")
    private Set<SubTypeFieldFamily> fieldFamilyRefs;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="fieldFamily")
    private Set<Relationship> childRelationships;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="fieldFamily")
    private Set<Relationship> parentRelationships;

    // end of region

    // Instance Properties region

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
     * The ID of the Entity
     */
    public Integer getEntityId {
        return this.entityId;
    }
    public void setEntityId {
        entityId = value;
    }

    /**
     * The name of the Field Family
     */
    public String getFieldFamilyName {
        return this.fieldFamilyName;
    }
    public void setFieldFamilyName {
        fieldFamilyName = value;
    }

    /**
     * The sequence number that determines the sort order of the current item within lists or collections
     */
    public Integer getFieldFamilySeqNo {
        return this.fieldFamilySeqNo;
    }
    public void setFieldFamilySeqNo {
        fieldFamilySeqNo = value;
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
     * the set of child Field objects
     */
    public Set<Field> getFields {
        return this.field;
    }
    public void setFields {
        field = value;
    }

    /**
     * the set of child SubTypeFieldFamily objects
     */
    public Set<SubTypeFieldFamily> getFieldFamilyRefs {
        return this.subTypeFieldFamily;
    }
    public void setFieldFamilyRefs {
        subTypeFieldFamily = value;
    }

    /**
     * the set of Child Relationship objects
     */
    public Set<Relationship> getChildRelationships {
        return this.relationship;
    }
    public void setChildRelationships {
        relationship = value;
    }

    /**
     * the set of Parent Relationship objects
     */
    public Set<Relationship> getParentRelationships {
        return this.relationship;
    }
    public void setParentRelationships {
        relationship = value;
    }

    // end of region
}
