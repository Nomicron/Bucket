using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

// Put [SaveAcrossScenes] above any field (public OR private) that holds player progress.
// Its value is copied from Day 1 into the object with the same key in Day 2.
//
// Supported field types: int, float, bool, string, enums, structs (Vector3 etc.),
// List<T>, HashSet<T>, arrays, and ScriptableObject references.
// NOT supported (skipped with a warning): references to scene objects
// (GameObject, Transform, other components, NPCs...). Those belong to the old
// scene and die with it, so Day 2 keeps its own pre-wired references.
[AttributeUsage(AttributeTargets.Field)]
public class SaveAcrossScenesAttribute : Attribute { }

// Optional: implement this on a component to choose its own save key instead of
// the GameObject name. Character uses it so NPCs match by their NPC name, even
// if the GameObject is named differently in Day 2.
public interface ISceneStateKey
{
    string SceneStateKey { get; }
}

// Carries [SaveAcrossScenes] fields from one scene to the next.
// Nothing to place in the scene: it starts itself when the game starts.
//
// IMPORTANT: change scenes through SceneStateBridge.LoadScene(...) instead of
// SceneManager.LoadScene(...) whenever progress should carry over. That is the
// moment the data gets copied, while the old scene's objects are still alive.
public static class SceneStateBridge
{
    static readonly Dictionary<string, object> savedValues = new Dictionary<string, object>();

    const BindingFlags FieldFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        savedValues.Clear(); // also correct when "Enter Play Mode Options" skips domain reload
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // ---------- Public API ----------

    public static void LoadScene(string sceneName)
    {
        Capture();
        SceneManager.LoadScene(sceneName);
    }

    public static void LoadScene(int buildIndex)
    {
        Capture();
        SceneManager.LoadScene(buildIndex);
    }

    // Call when starting a new game so old progress doesn't leak in.
    public static void ClearAll()
    {
        savedValues.Clear();
    }

    // Snapshot every [SaveAcrossScenes] field in the currently loaded scenes.
    // Values are only added/overwritten, never removed, so passing through a
    // comic scene (which has no tagged fields) keeps Day 1's data intact.
    public static void Capture()
    {
        int count = 0;
        foreach (var (script, field, key) in TaggedFields())
        {
            object value = field.GetValue(script);
            if (!IsSupported(field.FieldType))
            {
                Debug.LogWarning($"[SceneStateBridge] Skipping {key}: type {field.FieldType.Name} can't be carried across scenes.");
                continue;
            }
            savedValues[key] = Copy(value, field.FieldType);
            count++;
        }
        Debug.Log($"[SceneStateBridge] Saved {count} values.");
    }

    // ---------- Restoring ----------

    // Runs after Awake/OnEnable of the new scene's objects, before their Start().
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (savedValues.Count == 0) return;

        var restored = new HashSet<string>();
        foreach (var (script, field, key) in TaggedFields())
        {
            if (!savedValues.TryGetValue(key, out object saved)) continue;

            object current = field.GetValue(script);
            if (current != null && saved != null && IsSetLike(field.FieldType))
            {
                // Collections are merged: Day 1's entries are added to whatever
                // Day 2 already set in the Inspector, so nothing gets lost.
                MergeInto(current, saved);
            }
            else
            {
                field.SetValue(script, Copy(saved, field.FieldType));
            }
            restored.Add(key);
        }

        Debug.Log($"[SceneStateBridge] Restored {restored.Count} values into '{scene.name}'.");
    }

    // ---------- Helpers ----------

    static IEnumerable<(MonoBehaviour script, FieldInfo field, string key)> TaggedFields()
    {
        // Includes inactive objects; filter out prefabs/assets that aren't in a scene.
        foreach (var script in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            if (script == null || !script.gameObject.scene.isLoaded) continue;

            string owner = script is ISceneStateKey k && !string.IsNullOrEmpty(k.SceneStateKey)
                ? k.SceneStateKey
                : script.gameObject.name;

            // Walk up the class hierarchy so private fields of base classes
            // (e.g. Character's fields on a Butler) are found too.
            for (Type t = script.GetType(); t != null && t != typeof(MonoBehaviour); t = t.BaseType)
            {
                foreach (var field in t.GetFields(FieldFlags))
                {
                    if (!field.IsDefined(typeof(SaveAcrossScenesAttribute), false)) continue;
                    yield return (script, field, $"{owner}.{t.Name}.{field.Name}");
                }
            }
        }
    }

    static bool IsSupported(Type type)
    {
        if (type.IsArray) return IsSupported(type.GetElementType());
        if (type.IsGenericType)
        {
            var def = type.GetGenericTypeDefinition();
            if (def == typeof(List<>) || def == typeof(HashSet<>))
                return IsSupported(type.GetGenericArguments()[0]);
            return false;
        }
        if (typeof(ScriptableObject).IsAssignableFrom(type)) return true;
        if (typeof(UnityEngine.Object).IsAssignableFrom(type)) return false; // scene object
        return type.IsValueType || type == typeof(string);
    }

    static bool IsSetLike(Type type) =>
        type.IsGenericType &&
        (type.GetGenericTypeDefinition() == typeof(List<>) || type.GetGenericTypeDefinition() == typeof(HashSet<>));

    // Collections are copied so the old and new scene never share the same list.
    static object Copy(object value, Type type)
    {
        if (value == null) return null;
        if (value is Array arr) return arr.Clone();
        if (IsSetLike(type)) return Activator.CreateInstance(type, value);
        return value; // value types, strings, ScriptableObjects
    }

    static void MergeInto(object target, object source)
    {
        var add = target.GetType().GetMethod("Add");
        var contains = target.GetType().GetMethod("Contains");
        foreach (var item in (IEnumerable)source)
        {
            if (!(bool)contains.Invoke(target, new[] { item }))
                add.Invoke(target, new[] { item });
        }
    }
}
