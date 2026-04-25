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
/// Represents a dictionary of <see cref="AttributeDefinition">AttributeDefinitions</see>.
/// </summary>
public sealed class AttributeDefinitionDictionary :
    IDictionary<string, AttributeDefinition>
{
    /// <summary>
    /// Represents the method that handles the notification that an item is about to be added to the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being added.</param>
    public delegate void BeforeAddItemEventHandler(AttributeDefinitionDictionary sender,
        AttributeDefinitionDictionaryEventArgs e);

    /// <summary>
    /// Occurs before an item is added, allowing handlers to inspect or cancel the operation.
    /// </summary>
    public event BeforeAddItemEventHandler BeforeAddItem;

    private bool OnBeforeAddItemEvent(AttributeDefinition item)
    {
        BeforeAddItemEventHandler ae = BeforeAddItem;
        if (ae != null)
        {
            AttributeDefinitionDictionaryEventArgs e = new(item);
            ae(this, e);
            return e.Cancel;
        }

        return false;
    }

    /// <summary>
    /// Represents the method that handles the addition of an item to the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being added.</param>
    public delegate void AddItemEventHandler(AttributeDefinitionDictionary sender,
        AttributeDefinitionDictionaryEventArgs e);

    /// <summary>
    /// Occurs when a new item is added.
    /// </summary>
    public event AddItemEventHandler AddItem;

    private void OnAddItemEvent(AttributeDefinition item)
    {
        AddItemEventHandler ae = AddItem;
        ae?.Invoke(this, new AttributeDefinitionDictionaryEventArgs(item));
    }

    /// <summary>
    /// Represents the method that handles the notification that an item is about to be removed from the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being removed.</param>
    public delegate void BeforeRemoveItemEventHandler(AttributeDefinitionDictionary sender,
        AttributeDefinitionDictionaryEventArgs e);

    /// <summary>
    /// Occurs before an item is removed, allowing handlers to inspect or cancel the removal operation.
    /// </summary>
    public event BeforeRemoveItemEventHandler BeforeRemoveItem;

    private bool OnBeforeRemoveItemEvent(AttributeDefinition item)
    {
        BeforeRemoveItemEventHandler ae = BeforeRemoveItem;
        if (ae != null)
        {
            AttributeDefinitionDictionaryEventArgs e = new(item);
            ae(this, e);
            return e.Cancel;
        }

        return false;
    }

    /// <summary>
    /// Represents the method that handles the removal of an item from the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being removed.</param>
    public delegate void RemoveItemEventHandler(AttributeDefinitionDictionary sender,
        AttributeDefinitionDictionaryEventArgs e);

    /// <summary>
    /// Occurs when an item is removed from the dictionary.
    /// </summary>
    public event RemoveItemEventHandler RemoveItem;

    private void OnRemoveItemEvent(AttributeDefinition item)
    {
        RemoveItemEventHandler ae = RemoveItem;
        ae?.Invoke(this, new AttributeDefinitionDictionaryEventArgs(item));
    }

    private readonly Dictionary<string, AttributeDefinition> innerDictionary;

    /// <summary>
    /// Initializes a new instance of the <see cref="AttributeDefinitionDictionary"/> class.
    /// </summary>
    public AttributeDefinitionDictionary()
    {
        innerDictionary = new Dictionary<string, AttributeDefinition>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AttributeDefinitionDictionary"/> class that has the specified initial capacity.
    /// </summary>
    /// <param name="capacity">The number of items the collection can initially store.</param>
    public AttributeDefinitionDictionary(int capacity)
    {
        innerDictionary = new Dictionary<string, AttributeDefinition>(capacity, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets or sets the <see cref="AttributeDefinition">attribute definition</see> with the specified tag.
    /// </summary>
    /// <param name="tag">The tag of the attribute definition to get or set.</param>
    /// <returns>The <see cref="AttributeDefinition">attribute definition</see> with the specified tag.</returns>
    public AttributeDefinition this[string tag]
    {
        get => innerDictionary[tag];
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (!string.Equals(tag, value.Tag, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    $"The dictionary tag: {tag}, and the attribute definition tag: {value.Tag}, must be the same");
            }

            // there is no need to add the same object, it might cause overflow issues
            if (ReferenceEquals(innerDictionary[tag], value))
            {
                return;
            }

            AttributeDefinition remove = innerDictionary[tag];
            if (OnBeforeRemoveItemEvent(remove))
            {
                return;
            }

            if (OnBeforeAddItemEvent(value))
            {
                return;
            }

            innerDictionary[tag] = value;
            OnAddItemEvent(value);
            OnRemoveItemEvent(remove);
        }
    }

    /// <summary>
    /// Gets an ICollection containing the tags of the current dictionary.
    /// </summary>
    public ICollection<string> Tags => innerDictionary.Keys;

    /// <summary>
    /// Gets an ICollection containing the <see cref="AttributeDefinition">attribute definition</see> list of the current dictionary.
    /// </summary>
    public ICollection<AttributeDefinition> Values => innerDictionary.Values;

    /// <summary>
    /// Gets the number of <see cref="AttributeDefinition">attribute definition</see> contained in the current dictionary.
    /// </summary>
    public int Count => innerDictionary.Count;

    /// <summary>
    /// Gets a value indicating whether the actual dictionary is read-only.
    /// </summary>
    public bool IsReadOnly => false;

    /// <summary>
    /// Adds an <see cref="AttributeDefinition">attribute definition</see> to the dictionary.
    /// </summary>
    /// <param name="item">The <see cref="AttributeDefinition">attribute definition</see> to add.</param>
    public void Add(AttributeDefinition item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (OnBeforeAddItemEvent(item))
        {
            throw new ArgumentException("The attribute definition cannot be added to the collection.", nameof(item));
        }

        innerDictionary.Add(item.Tag, item);
        OnAddItemEvent(item);
    }

    /// <summary>
    /// Adds an <see cref="AttributeDefinition">attribute definition</see> list to the dictionary.
    /// </summary>
    /// <param name="collection">The collection whose elements should be added.</param>
    public void AddRange(IEnumerable<AttributeDefinition> collection)
    {
        if (collection == null)
        {
            throw new ArgumentNullException(nameof(collection));
        }

        // we will make room for so the collection will fit without having to resize the internal array during the Add method
        foreach (AttributeDefinition item in collection)
        {
            Add(item);
        }
    }

    /// <summary>
    /// Removes an <see cref="AttributeDefinition">attribute definition</see> with the specified tag from the current dictionary.
    /// </summary>
    /// <param name="tag">The tag of the <see cref="AttributeDefinition">attribute definition</see> to remove.</param>
    /// <returns>True if the <see cref="AttributeDefinition">attribute definition</see> is successfully removed; otherwise, false.</returns>
    public bool Remove(string tag)
    {
        if (!innerDictionary.TryGetValue(tag, out AttributeDefinition remove))
        {
            return false;
        }

        if (OnBeforeRemoveItemEvent(remove))
        {
            return false;
        }

        innerDictionary.Remove(tag);
        OnRemoveItemEvent(remove);
        return true;
    }

    /// <summary>
    /// Removes all <see cref="AttributeDefinition">attribute definition</see> from the current dictionary.
    /// </summary>
    public void Clear()
    {
        string[] tags = new string[innerDictionary.Count];
        innerDictionary.Keys.CopyTo(tags, 0);
        foreach (string tag in tags)
        {
            Remove(tag);
        }
    }

    /// <summary>
    /// Determines whether current dictionary contains an <see cref="AttributeDefinition">attribute definition</see> with the specified tag.
    /// </summary>
    /// <param name="tag">The tag to locate in the current dictionary.</param>
    /// <returns>True if the current dictionary contains an <see cref="AttributeDefinition">attribute definition</see> with the tag; otherwise, false.</returns>
    public bool ContainsTag(string tag)
    {
        return innerDictionary.ContainsKey(tag);
    }

    /// <summary>
    /// Determines whether current dictionary contains a specified <see cref="AttributeDefinition">attribute definition</see>.
    /// </summary>
    /// <param name="value">The <see cref="AttributeDefinition">attribute definition</see> to locate in the current dictionary.</param>
    /// <returns>True if the current dictionary contains the <see cref="AttributeDefinition">attribute definition</see>; otherwise, false.</returns>
    public bool ContainsValue(AttributeDefinition value)
    {
        return innerDictionary.ContainsValue(value);
    }

    /// <summary>
    /// Gets the <see cref="AttributeDefinition">attribute definition</see> associated with the specified tag.
    /// </summary>
    /// <param name="tag">The tag whose value to get.</param>
    /// <param name="value">When this method returns, the <see cref="AttributeDefinition">attribute definition</see> associated with the specified tag,
    /// if the tag is found; otherwise, null. This parameter is passed uninitialized.</param>
    /// <returns>True if the current dictionary contains an <see cref="AttributeDefinition">attribute definition</see> with the specified tag; otherwise, false.</returns>
    public bool TryGetValue(string tag, out AttributeDefinition value)
    {
        return innerDictionary.TryGetValue(tag, out value);
    }

    /// <summary>
    /// Returns an enumerator that iterates through the dictionary.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the dictionary.</returns>
    public IEnumerator<KeyValuePair<string, AttributeDefinition>> GetEnumerator()
    {
        return innerDictionary.GetEnumerator();
    }

    ICollection<string> IDictionary<string, AttributeDefinition>.Keys => innerDictionary.Keys;

    bool IDictionary<string, AttributeDefinition>.ContainsKey(string tag)
    {
        return innerDictionary.ContainsKey(tag);
    }

    void IDictionary<string, AttributeDefinition>.Add(string key, AttributeDefinition value)
    {
        Add(value);
    }

    void ICollection<KeyValuePair<string, AttributeDefinition>>.Add(KeyValuePair<string, AttributeDefinition> item)
    {
        Add(item.Value);
    }

    bool ICollection<KeyValuePair<string, AttributeDefinition>>.Remove(KeyValuePair<string, AttributeDefinition> item)
    {
        if (!ReferenceEquals(item.Value, innerDictionary[item.Key]))
        {
            return false;
        }

        return Remove(item.Key);
    }

    bool ICollection<KeyValuePair<string, AttributeDefinition>>.Contains(KeyValuePair<string, AttributeDefinition> item)
    {
        return ((IDictionary<string, AttributeDefinition>)innerDictionary).Contains(item);
    }

    void ICollection<KeyValuePair<string, AttributeDefinition>>.CopyTo(
        KeyValuePair<string, AttributeDefinition>[] array, int arrayIndex)
    {
        ((IDictionary<string, AttributeDefinition>)innerDictionary).CopyTo(array, arrayIndex);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
