#region netDxf library licensed under the MIT License

// 
//                       netDxf library
// Copyright (c) Daniel Carvajal (haplokuon@gmail.com)
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
// 

#endregion

using System.Collections.Generic;
using netDxf.Collections;
using netDxf.Entities;
using netDxf.Tables;

namespace netDxf.Objects;

/// <summary>
/// Represents a group of entities.
/// </summary>
public class Group :
    TableObject
{
    /// <summary>
    /// Represents the method that will handle notifications when an entity is added to a <see cref="Group"/>.
    /// </summary>
    /// <param name="sender">The group whose entity collection changed.</param>
    /// <param name="e">The event data containing the added entity.</param>
    public delegate void EntityAddedEventHandler(Group sender, GroupEntityChangeEventArgs e);

    /// <summary>
    /// Occurs when an entity is added to the group.
    /// </summary>
    public event EntityAddedEventHandler EntityAdded;

    /// <summary>
    /// Raises the <see cref="EntityAdded"/> event.
    /// </summary>
    /// <param name="item">The entity that was added.</param>
    protected virtual void OnEntityAddedEvent(EntityObject item)
    {
        EntityAddedEventHandler ae = EntityAdded;
        ae?.Invoke(this, new GroupEntityChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle notifications when an entity is removed from a <see cref="Group"/>.
    /// </summary>
    /// <param name="sender">The group whose entity collection changed.</param>
    /// <param name="e">The event data containing the removed entity.</param>
    public delegate void EntityRemovedEventHandler(Group sender, GroupEntityChangeEventArgs e);

    /// <summary>
    /// Occurs when an entity is removed from the group.
    /// </summary>
    public event EntityRemovedEventHandler EntityRemoved;

    /// <summary>
    /// Raises the <see cref="EntityRemoved"/> event.
    /// </summary>
    /// <param name="item">The entity that was removed.</param>
    protected virtual void OnEntityRemovedEvent(EntityObject item)
    {
        EntityRemovedEventHandler ae = EntityRemoved;
        ae?.Invoke(this, new GroupEntityChangeEventArgs(item));
    }

    /// <summary>
    /// Initialized a new unnamed empty group.
    /// </summary>
    /// <remarks>
    /// A unique name will be generated when the group is added to the document.
    /// </remarks>
    public Group()
        : this(string.Empty)
    {
    }

    /// <summary>
    /// Initialized a new empty group.
    /// </summary>
    /// <param name="name">Group name.</param>
    /// <remarks>
    /// If the name is set to null or empty, a unique name will be generated when the group is added to the document.
    /// </remarks>
    public Group(string name)
        : this(name, null)
    {
    }

    /// <summary>
    /// Initialized a new group with the specified entities.
    /// </summary>
    /// <param name="entities">The list of entities contained in the group.</param>
    /// <remarks>
    /// A unique name will be generated when the group is added to the document.
    /// </remarks>
    public Group(IEnumerable<EntityObject> entities)
        : this(string.Empty, entities)
    {
    }

    /// <summary>
    /// Initialized a new group with the specified entities.
    /// </summary>
    /// <param name="name">Group name (optional).</param>
    /// <param name="entities">The list of entities contained in the group.</param>
    /// <remarks>
    /// If the name is set to null or empty, a unique name will be generated when the group is added to the document.
    /// </remarks>
    public Group(string name, IEnumerable<EntityObject> entities)
        : base(name, DxfObjectCode.Group, !string.IsNullOrEmpty(name))
    {
        IsUnnamed = string.IsNullOrEmpty(name);
        Description = string.Empty;
        IsSelectable = true;
        Entities = [];
        Entities.BeforeAddItem += Entities_BeforeAddItem;
        Entities.AddItem += Entities_AddItem;
        Entities.BeforeRemoveItem += Entities_BeforeRemoveItem;
        Entities.RemoveItem += Entities_RemoveItem;
        if (entities != null)
        {
            Entities.AddRange(entities);
        }
    }

    internal Group(string name, bool checkName)
        : base(name, DxfObjectCode.Group, checkName)
    {
        IsUnnamed = string.IsNullOrEmpty(name) || name.StartsWith("*");
        Description = string.Empty;
        IsSelectable = true;
        Entities = [];
        Entities.BeforeAddItem += Entities_BeforeAddItem;
        Entities.AddItem += Entities_AddItem;
        Entities.BeforeRemoveItem += Entities_BeforeRemoveItem;
        Entities.RemoveItem += Entities_RemoveItem;
    }

    /// <summary>
    /// Gets the name of the table object.
    /// </summary>
    /// <remarks>Table object names are case insensitive.</remarks>
    public new string Name
    {
        get => base.Name;
        set
        {
            base.Name = value;
            IsUnnamed = false;
        }
    }

    /// <summary>
    /// Gets or sets the description of the group.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets if the group has an automatic generated name.
    /// </summary>
    public bool IsUnnamed { get; internal set; }

    /// <summary>
    /// Gets or sets if the group is selectable.
    /// </summary>
    public bool IsSelectable { get; set; }

    /// <summary>
    /// Gets the list of entities contained in the group.
    /// </summary>
    /// <remarks>
    /// When the group is added to the document the entities in it will be automatically added too.<br/>
    /// An entity may be contained in different groups.
    /// </remarks>
    public EntityCollection Entities { get; }

    /// <summary>
    /// Gets the owner of the actual DXF object.
    /// </summary>
    public new Groups Owner
    {
        get => (Groups)base.Owner;
        internal set => base.Owner = value;
    }

    /// <summary>
    /// Checks if this instance has been referenced by other DxfObjects. 
    /// </summary>
    /// <returns>
    /// Returns true if this instance has been referenced by other DxfObjects, false otherwise.
    /// It will always return false if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same value as the HasReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override bool HasReferences()
    {
        return Owner != null && Owner.HasReferences(Name);
    }

    /// <summary>
    /// Gets the list of DxfObjects referenced by this instance.
    /// </summary>
    /// <returns>
    /// A list of DxfObjectReference that contains the DxfObject referenced by this instance and the number of times it does.
    /// It will return null if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same list as the GetReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override List<DxfObjectReference> GetReferences()
    {
        if (Owner == null)
        {
            return null;
        }

        return Owner.GetReferences(Name);
    }

    /// <summary>
    /// Creates a new <see cref="Group"/> that is a copy of the current instance.
    /// </summary>
    /// <param name="newName">Group name of the copy.</param>
    /// <returns>A new <see cref="Group"/> that is a copy of this instance.</returns>
    /// <remarks>The entities that belong to the group will also be cloned.</remarks>
    public override TableObject Clone(string newName)
    {
        EntityObject[] refs = new EntityObject[Entities.Count];
        for (int i = 0; i < Entities.Count; i++)
        {
            refs[i] = (EntityObject)Entities[i].Clone();
        }

        Group copy = new(newName, refs)
        {
            Description = Description,
            IsSelectable = IsSelectable
        };

        foreach (XData data in XData.Values)
        {
            copy.XData.Add((XData)data.Clone());
        }

        return copy;
    }

    /// <summary>
    /// Creates a new <see cref="Group"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="Group"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        return Clone(IsUnnamed ? string.Empty : Name);
    }

    private void Entities_BeforeAddItem(EntityCollection sender, EntityCollectionEventArgs e)
    {
        // null or duplicate items are not allowed in the entities list.
        if (e.Item == null)
        {
            e.Cancel = true;
        }
        else if (Entities.Contains(e.Item))
        {
            e.Cancel = true;
        }
        else
        {
            e.Cancel = false;
        }
    }

    private void Entities_AddItem(EntityCollection sender, EntityCollectionEventArgs e)
    {
        e.Item.AddReactor(this);
        OnEntityAddedEvent(e.Item);
    }

    private void Entities_BeforeRemoveItem(EntityCollection sender, EntityCollectionEventArgs e)
    {
    }

    private void Entities_RemoveItem(EntityCollection sender, EntityCollectionEventArgs e)
    {
        e.Item.RemoveReactor(this);
        OnEntityRemovedEvent(e.Item);
    }
}
