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

namespace netDxf.Collections;

/// <summary>
/// Represents a dictionary that raises events before and after items are added or removed.
/// </summary>
/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
public sealed class ObservableDictionary<TKey, TValue> :
    IDictionary<TKey, TValue>
{
    /// <summary>
    /// Represents the method that handles the addition of an item to the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being added.</param>
    public delegate void AddItemEventHandler(ObservableDictionary<TKey, TValue> sender,
        ObservableDictionaryEventArgs<TKey, TValue> e);

    /// <summary>
    /// Represents the method that handles the notification that an item is about to be added to the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being added.</param>
    public delegate void BeforeAddItemEventHandler(ObservableDictionary<TKey, TValue> sender,
        ObservableDictionaryEventArgs<TKey, TValue> e);

    /// <summary>
    /// Represents the method that handles the removal of an item from the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being removed.</param>
    public delegate void RemoveItemEventHandler(ObservableDictionary<TKey, TValue> sender,
        ObservableDictionaryEventArgs<TKey, TValue> e);

    /// <summary>
    /// Represents the method that handles the notification that an item is about to be removed from the dictionary.
    /// </summary>
    /// <param name="sender">The dictionary raising the event.</param>
    /// <param name="e">The event data containing the item being removed.</param>
    public delegate void BeforeRemoveItemEventHandler(ObservableDictionary<TKey, TValue> sender,
        ObservableDictionaryEventArgs<TKey, TValue> e);

    /// <summary>
    /// Occurs before an item is added, allowing handlers to inspect or cancel the operation.
    /// </summary>
    public event BeforeAddItemEventHandler BeforeAddItem;

    /// <summary>
    /// Occurs when a new item is added.
    /// </summary>
    public event AddItemEventHandler AddItem;

    /// <summary>
    /// Occurs before an item is removed, allowing handlers to inspect or cancel the removal operation.
    /// </summary>
    public event BeforeRemoveItemEventHandler BeforeRemoveItem;

    /// <summary>
    /// Occurs when an item is removed from the dictionary.
    /// </summary>
    public event RemoveItemEventHandler RemoveItem;

    private bool BeforeAddItemEvent(KeyValuePair<TKey, TValue> item)
    {
        BeforeAddItemEventHandler ae = BeforeAddItem;
        if (ae != null)
        {
            ObservableDictionaryEventArgs<TKey, TValue> e = new(item);
            ae(this, e);
            return e.Cancel;
        }

        return false;
    }

    private void AddItemEvent(KeyValuePair<TKey, TValue> item)
    {
        AddItemEventHandler ae = AddItem;
        ae?.Invoke(this, new ObservableDictionaryEventArgs<TKey, TValue>(item));
    }

    private bool BeforeRemoveItemEvent(KeyValuePair<TKey, TValue> item)
    {
        BeforeRemoveItemEventHandler ae = BeforeRemoveItem;
        if (ae != null)
        {
            ObservableDictionaryEventArgs<TKey, TValue> e = new(item);
            ae(this, e);
            return e.Cancel;
        }

        return false;
    }

    private void RemoveItemEvent(KeyValuePair<TKey, TValue> item)
    {
        RemoveItemEventHandler ae = RemoveItem;
        ae?.Invoke(this, new ObservableDictionaryEventArgs<TKey, TValue>(item));
    }

    private readonly Dictionary<TKey, TValue> innerDictionary;

    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableDictionary{TKey,TValue}"/> class.
    /// </summary>
    public ObservableDictionary()
    {
        innerDictionary = new Dictionary<TKey, TValue>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableDictionary{TKey,TValue}"/> class that has the specified initial capacity.
    /// </summary>
    /// <param name="capacity">The number of items the collection can initially store.</param>
    public ObservableDictionary(int capacity)
    {
        innerDictionary = new Dictionary<TKey, TValue>(capacity);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableDictionary{TKey,TValue}"/> class that uses the specified key comparer.
    /// </summary>
    /// <param name="comparer">The comparer to use when comparing keys.</param>
    public ObservableDictionary(IEqualityComparer<TKey> comparer)
    {
        innerDictionary = new Dictionary<TKey, TValue>(comparer);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableDictionary{TKey,TValue}"/> class that has the specified initial capacity and uses the specified key comparer.
    /// </summary>
    /// <param name="capacity">The number of items the collection can initially store.</param>
    /// <param name="comparer">The comparer to use when comparing keys.</param>
    public ObservableDictionary(int capacity, IEqualityComparer<TKey> comparer)
    {
        innerDictionary = new Dictionary<TKey, TValue>(capacity, comparer);
    }

    /// <summary>
    /// Gets or sets the value associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the value to get or set.</param>
    /// <returns>The value associated with the specified key.</returns>
    public TValue this[TKey key]
    {
        get => innerDictionary[key];
        set
        {
            KeyValuePair<TKey, TValue> remove = new(key, innerDictionary[key]);
            KeyValuePair<TKey, TValue> add = new(key, value);

            if (BeforeRemoveItemEvent(remove))
            {
                return;
            }

            if (BeforeAddItemEvent(add))
            {
                return;
            }

            innerDictionary[key] = value;
            AddItemEvent(add);
            RemoveItemEvent(remove);
        }
    }

    /// <summary>
    /// Gets a collection containing the keys of the dictionary.
    /// </summary>
    public ICollection<TKey> Keys => innerDictionary.Keys;

    /// <summary>
    /// Gets a collection containing the values of the dictionary.
    /// </summary>
    public ICollection<TValue> Values => innerDictionary.Values;

    /// <summary>
    /// Gets the number of key/value pairs contained in the dictionary.
    /// </summary>
    public int Count => innerDictionary.Count;

    /// <summary>
    /// Gets a value indicating whether the dictionary is read-only.
    /// </summary>
    public bool IsReadOnly => false;

    /// <summary>
    /// Adds the specified key and value to the dictionary.
    /// </summary>
    /// <param name="key">The key of the item to add.</param>
    /// <param name="value">The value of the item to add.</param>
    public void Add(TKey key, TValue value)
    {
        KeyValuePair<TKey, TValue> add = new(key, value);
        if (BeforeAddItemEvent(add))
        {
            throw new ArgumentException("The item cannot be added to the dictionary.", nameof(value));
        }

        innerDictionary.Add(key, value);
        AddItemEvent(add);
    }

    void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    /// <summary>
    /// Removes the value with the specified key from the dictionary.
    /// </summary>
    /// <param name="key">The key of the item to remove.</param>
    /// <returns>True if the item is successfully removed; otherwise, false.</returns>
    public bool Remove(TKey key)
    {
        if (!innerDictionary.ContainsKey(key))
        {
            return false;
        }

        KeyValuePair<TKey, TValue> remove = new(key, innerDictionary[key]);
        if (BeforeRemoveItemEvent(remove))
        {
            return false;
        }

        innerDictionary.Remove(key);
        RemoveItemEvent(remove);

        return true;
    }

    bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
    {
        if (!ReferenceEquals(item.Value, innerDictionary[item.Key]))
        {
            return false;
        }

        return Remove(item.Key);
    }

    /// <summary>
    /// Removes all keys and values from the dictionary.
    /// </summary>
    public void Clear()
    {
        TKey[] keys = new TKey[innerDictionary.Count];
        innerDictionary.Keys.CopyTo(keys, 0);
        foreach (TKey key in keys)
        {
            Remove(key);
        }
    }

    bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
    {
        return ((IDictionary<TKey, TValue>)innerDictionary).Contains(item);
    }

    /// <summary>
    /// Determines whether the dictionary contains an element with the specified key.
    /// </summary>
    /// <param name="key">The key to locate in the dictionary.</param>
    /// <returns>True if the dictionary contains an element with the specified key; otherwise, false.</returns>
    public bool ContainsKey(TKey key)
    {
        return innerDictionary.ContainsKey(key);
    }

    /// <summary>
    /// Determines whether the dictionary contains the specified value.
    /// </summary>
    /// <param name="value">The value to locate in the dictionary.</param>
    /// <returns>True if the dictionary contains the specified value; otherwise, false.</returns>
    public bool ContainsValue(TValue value)
    {
        return innerDictionary.ContainsValue(value);
    }

    /// <summary>
    /// Gets the value associated with the specified key.
    /// </summary>
    /// <param name="key">The key whose value to get.</param>
    /// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, the default value for <typeparamref name="TValue"/>.</param>
    /// <returns>True if the dictionary contains an element with the specified key; otherwise, false.</returns>
    public bool TryGetValue(TKey key, out TValue value)
    {
        return innerDictionary.TryGetValue(key, out value);
    }

    void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        ((IDictionary<TKey, TValue>)innerDictionary).CopyTo(array, arrayIndex);
    }

    /// <summary>
    /// Returns an enumerator that iterates through the <see cref="ObservableDictionary{TKey,TValue}"/>.
    /// </summary>
    /// <returns>A <see cref="Dictionary{TKey,TValue}.Enumerator"/> structure for the <see cref="ObservableDictionary{TKey,TValue}"/>.</returns>
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return innerDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
