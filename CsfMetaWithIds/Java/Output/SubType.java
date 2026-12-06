/****************************
 * SubType.java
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
 * A specialised sub type of an entity
 */
@Entity
@Table(name = "SubType", schema = "dbo")
public class SubType {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "SubTypeId")
    private Integer subTypeId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "SubTypeName")
    private String subTypeName;

    @Column(name = "SubTypeSeqNo")
    private Integer subTypeSeqNo;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "EntityId")
    private Entity entity;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="subType")
    private Set<SubTypeFieldFamily> subTypeFieldFamilies;

    // end of region

    // Instance Properties region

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
     * The ID of the Entity
     */
    public Integer getEntityId {
        return this.entityId;
    }
    public void setEntityId {
        entityId = value;
    }

    /**
     * The name of the Sub Type
     */
    public String getSubTypeName {
        return this.subTypeName;
    }
    public void setSubTypeName {
        subTypeName = value;
    }

    /**
     * The sequence number that determines the sort order of the current item within lists or collections
     */
    public Integer getSubTypeSeqNo {
        return this.subTypeSeqNo;
    }
    public void setSubTypeSeqNo {
        subTypeSeqNo = value;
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
     * the set of child SubTypeFieldFamily objects
     */
    public Set<SubTypeFieldFamily> getSubTypeFieldFamilies {
        return this.subTypeFieldFamily;
    }
    public void setSubTypeFieldFamilies {
        subTypeFieldFamily = value;
    }

    // end of region
}
