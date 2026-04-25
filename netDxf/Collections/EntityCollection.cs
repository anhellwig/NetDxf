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

using System;
using System.Collections;
using System.Collections.Generic;
using netDxf.Entities;

namespace netDxf.Collections;

/// <summary>
/// Represent a collection of <see cref="EntityObject">entities</see> that fire events when it is modified. 
/// </summary>
public class EntityCollection :
    IList<EntityObject>
{
    /// <summary>
    /// Represents the method that handles the notification that an item is about to be added to the collection.
    /// </summary>
    /// <param name="sender">The collection raising the event</param>
    /// <param name="e">The event data containing the item being added.</param>
    public delegate void BeforeAddItemEventHandler(EntityCollection sender, EntityCollectionEventArgs e);

    /// <summary>
    /// Occurs before an item is added, allowing handlers to inspect or cancel the operation.
    /// </summary>
    public event BeforeAddItemEventHandler BeforeAddItem;

    /// <summary>
    /// Raises the <see cref="BeforeAddItem"/> event and determines whether the addition of the specified item should be canceled.
    /// </summary>
    /// <param name="item">The entity object that is about to be added to the collection.</param>
    /// <returns>true if the addition of the item is canceled by an event handler; otherwise, false.</returns>
    protected virtual bool OnBeforeAddItemEvent(EntityObject item)
    {
        BeforeAddItemEventHandler ae = BeforeAddItem;
        if (ae != null)
        {
            EntityCollectionEventArgs e = new(item);
            ae(this, e);
            return e.Cancel;
        }

        return false;
    }

    /// <summary>
    /// Represents the method that handles the addition of an item to the collection.
    /// </summary>
    /// <param name="sender">The collection raising the event.</param>
    /// <param name="e">The event data containing the item being added.</param>
    public delegate void AddItemEventHandler(EntityCollection sender, EntityCollectionEventArgs e);

    /// <summary>
    /// Occurs when a new item is added to the collection.
    /// </summary>
    public event AddItemEventHandler AddItem;

    /// <summary>
    /// Raises the <see cref="AddItem"/> event to notify subscribers that a new item has been added to the collection.
    /// </summary>
    /// <param name="item">The entity object that was added to the collection. Cannot be null.</param>
    protected virtual void OnAddItemEvent(EntityObject item)
    {
        AddItemEventHandler ae = AddItem;
        ae?.Invoke(this, new EntityCollectionEventArgs(item));
    }

    /// <summary>
    /// Represents the method that handles the removal of an item from the collection.
    /// </summary>
    /// <param name="sender">The collection raising the event</param>
    /// <param name="e">The event data containing the item being removed.</param>
    public delegate void RemoveItemEventHandler(EntityCollection sender, EntityCollectionEventArgs e);

    /// <summary>
    /// Occurs before an item is removed, allowing handlers to inspect or cancel the removal operation.
    /// </summary>
    public event BeforeRemoveItemEventHandler BeforeRemoveItem;

    /// <summary>
    /// Raises the <see cref="BeforeRemoveItem"/> event and determines whether the removal of the specified item should be canceled.
    /// </summary>
    /// <param name="item">The entity object that is about to be removed from the collection.</param>
    /// <returns>true if the removal operation is canceled by an event handler; otherwise, false.</returns>
    protected virtual bool OnBeforeRemoveItemEvent(EntityObject item)
    {
        BeforeRemoveItemEventHandler ae = BeforeRemoveItem;
        if (ae != null)
        {
            EntityCollectionEventArgs e = new(item);
            ae(this, e);
            return e.Cancel;
        }

        return false;
    }

    /// <summary>
    /// Represents the method that handles the notification that an item is about to be removed from the collection.
    /// </summary>
    /// <param name="sender">The collection raising the event</param>
    /// <param name="e">The event data containing the item being removed.</param>
    public delegate void BeforeRemoveItemEventHandler(EntityCollection sender, EntityCollectionEventArgs e);

    /// <summary>
    /// Occurs when an item is about to be removed from the collection.
    /// </summary>
    public event RemoveItemEventHandler RemoveItem;

    /// <summary>
    /// Raises the <see cref="RemoveItem"/> event to notify subscribers that an item has been removed from the collection.
    /// </summary>
    /// <param name="item">The entity object that was removed from the collection. Cannot be null.</param>
    protected virtual void OnRemoveItemEvent(EntityObject item)
    {
        RemoveItemEventHandler ae = RemoveItem;
        ae?.Invoke(this, new EntityCollectionEventArgs(item));
    }

    private readonly List<EntityObject> innerArray;

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityCollection"/> class.
    /// </summary>
    public EntityCollection()
    {
        innerArray = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityCollection"/> class that has the specified initial capacity.
    /// </summary>
    /// <param name="capacity">The number of items the collection can initially store.</param>
    public EntityCollection(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "The collection capacity cannot be negative.");
        }

        innerArray = new List<EntityObject>(capacity);
    }

    /// <summary>
    /// Gets or sets the <see cref="EntityObject">entity</see> at the specified index.
    /// </summary>
    /// <param name="index"> The zero-based index of the element to get or set.</param>
    /// <returns>The <see cref="EntityObject">entity</see> at the specified index.</returns>
    public EntityObject this[int index]
    {
        get => innerArray[index];
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            EntityObject remove = innerArray[index];

            if (OnBeforeRemoveItemEvent(remove))
            {
                return;
            }

            if (OnBeforeAddItemEvent(value))
            {
                return;
            }

            innerArray[index] = value;
            OnAddItemEvent(value);
            OnRemoveItemEvent(remove);
        }
    }

    /// <summary>
    /// Gets the number of <see cref="EntityObject">entities</see> contained in the collection.
    /// </summary>
    public int Count => innerArray.Count;

    /// <summary>
    /// Gets a value indicating whether the collection is read-only.
    /// </summary>
    public virtual bool IsReadOnly => false;

    /// <summary>
    /// Adds an <see cref="EntityObject">entity</see> to the collection.
    /// </summary>
    /// <param name="item"> The <see cref="EntityObject">entity</see> to add to the collection.</param>
    /// <returns>True if the <see cref="EntityObject">entity</see> has been added to the collection, or false otherwise.</returns>
    public void Add(EntityObject item)
    {
        if (OnBeforeAddItemEvent(item))
        {
            throw new ArgumentException("The entity cannot be added to the collection.", nameof(item));
        }

        innerArray.Add(item);
        OnAddItemEvent(item);
    }

    /// <summary>
    /// Adds an <see cref="EntityObject">entity</see> list to the end of the collection.
    /// </summary>
    /// <param name="collection">The collection whose elements should be added.</param>
    public void AddRange(IEnumerable<EntityObject> collection)
    {
        if (collection == null)
        {
            throw new ArgumentNullException(nameof(collection));
        }

        foreach (EntityObject item in collection)
        {
            Add(item);
        }
    }

    /// <summary>
    /// Inserts an <see cref="EntityObject">entity</see> into the collection at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index at which item should be inserted.</param>
    /// <param name="item">The <see cref="EntityObject">entity</see> to insert. The value can not be null.</param>
    public void Insert(int index, EntityObject item)
    {
        if (index < 0 || index >= innerArray.Count)
        {
            throw new ArgumentOutOfRangeException(
                $"The parameter index {index} must be in between {0} and {innerArray.Count}.");
        }

        if (OnBeforeRemoveItemEvent(innerArray[index]))
        {
            return;
        }

        if (OnBeforeAddItemEvent(item))
        {
            throw new ArgumentException("The entity cannot be added to the collection.", nameof(item));
        }

        OnRemoveItemEvent(innerArray[index]);
        innerArray.Insert(index, item);
        OnAddItemEvent(item);
    }

    /// <summary>
    /// Removes the first occurrence of a specific <see cref="EntityObject">entity</see> from the collection
    /// </summary>
    /// <param name="item">The <see cref="EntityObject">entity</see> to remove from the collection.</param>
    /// <returns>True if <see cref="EntityObject">entity</see> is successfully removed; otherwise, false.</returns>
    public bool Remove(EntityObject item)
    {
        if (OnBeforeRemoveItemEvent(item))
        {
            return false;
        }

        bool ok = innerArray.Remove(item);
        if (ok)
        {
            OnRemoveItemEvent(item);
        }

        return ok;
    }

    /// <summary>
    /// Removes the first occurrence of a specific object from the collection
    /// </summary>
    /// <param name="items">The list of objects to remove from the collection.</param>
    /// <returns>True if object is successfully removed; otherwise, false.</returns>
    public void Remove(IEnumerable<EntityObject> items)
    {
        if (items == null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        foreach (EntityObject item in items)
        {
            Remove(item);
        }
    }

    /// <summary>
    /// Removes the <see cref="EntityObject">entity</see> at the specified index of the collection.
    /// </summary>
    /// <param name="index">The zero-based index of the <see cref="EntityObject">entity</see> to remove.</param>
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= innerArray.Count)
        {
            throw new ArgumentOutOfRangeException(
                $"The parameter index {index} must be in between {0} and {innerArray.Count}.");
        }

        EntityObject remove = innerArray[index];
        if (OnBeforeRemoveItemEvent(remove))
        {
            return;
        }

        innerArray.RemoveAt(index);
        OnRemoveItemEvent(remove);
    }

    /// <summary>
    /// Removes all <see cref="EntityObject">entities</see> from the collection.
    /// </summary>
    public void Clear()
    {
        EntityObject[] entities = new EntityObject[innerArray.Count];
        innerArray.CopyTo(entities, 0);
        foreach (EntityObject item in entities)
        {
            Remove(item);
        }
    }

    /// <summary>
    /// Searches for the specified <see cref="EntityObject">entity</see> and returns the zero-based index of the first occurrence within the entire collection.
    /// </summary>
    /// <param name="item">The <see cref="EntityObject">entity</see> to locate in the collection.</param>
    /// <returns>The zero-based index of the first occurrence of item within the entire collection, if found; otherwise, –1.</returns>
    public int IndexOf(EntityObject item)
    {
        return innerArray.IndexOf(item);
    }

    /// <summary>
    /// Determines whether an <see cref="EntityObject">entity</see> is in the collection.
    /// </summary>
    /// <param name="item">The <see cref="EntityObject">entity</see> to locate in the collection.</param>
    /// <returns>True if item is found in the collection; otherwise, false.</returns>
    public bool Contains(EntityObject item)
    {
        return innerArray.Contains(item);
    }

    /// <summary>
    /// Copies the entire collection to a compatible one-dimensional array, starting at the specified index of the target array.
    /// </summary>
    /// <param name="array"> The one-dimensional System.Array that is the destination of the elements copied from the collection. The System.Array must have zero-based indexing.</param>
    /// <param name="arrayIndex">The zero-based index in array at which copying begins.</param>
    public void CopyTo(EntityObject[] array, int arrayIndex)
    {
        innerArray.CopyTo(array, arrayIndex);
    }

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the collection.</returns>
    public IEnumerator<EntityObject> GetEnumerator()
    {
        return innerArray.GetEnumerator();
    }

    void ICollection<EntityObject>.Add(EntityObject item)
    {
        Add(item);
    }

    void IList<EntityObject>.Insert(int index, EntityObject item)
    {
        Insert(index, item);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
