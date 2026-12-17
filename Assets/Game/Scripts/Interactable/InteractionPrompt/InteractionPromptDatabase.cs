using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InteractionPromptEntry
{
    public string Key;
    public string DisplayName;
    public string Action;
    public Sprite Icon;
    public bool Blocked;
}

public struct InteractionPromptInfo
{
    public string Name;
    public string Action;
    public Sprite Icon;
    public bool Blocked;
}

[CreateAssetMenu(fileName = "InteractionPromptDatabase", menuName = "Interaction/Prompt Database")]
public class InteractionPromptDatabase : ScriptableObject
{
    [SerializeField] private List<InteractionPromptEntry> _entries = new List<InteractionPromptEntry>();

    private Dictionary<string, InteractionPromptEntry> _lookup;

    private void OnEnable()
    {
        _lookup = null;
    }

    private void OnValidate()
    {
        _lookup = null;
    }

    public static InteractionPromptInfo Resolve(InteractionPromptDatabase database, InteractionPromptRequest request)
    {
        InteractionPromptEntry idEntry = null;
        InteractionPromptEntry actionEntry = null;
        if (database != null)
        {
            database.TryFind(request.Id, out idEntry);
            database.TryFind(request.ActionId, out actionEntry);
        }

        string defaultAction = GetDefaultAction(request.ActionId, out bool defaultBlocked);

        InteractionPromptInfo info = new InteractionPromptInfo();
        info.Name = FirstNonEmpty(idEntry != null ? idEntry.DisplayName : null, request.Name, null);
        info.Action = FirstNonEmpty(
            idEntry != null ? idEntry.Action : null,
            actionEntry != null ? actionEntry.Action : null,
            defaultAction);

        if (idEntry != null && idEntry.Icon != null)
        {
            info.Icon = idEntry.Icon;
        }
        else if (actionEntry != null)
        {
            info.Icon = actionEntry.Icon;
        }

        info.Blocked = (idEntry != null && idEntry.Blocked)
            || (actionEntry != null && actionEntry.Blocked)
            || defaultBlocked;
        return info;
    }

    private bool TryFind(string key, out InteractionPromptEntry entry)
    {
        entry = null;
        if (string.IsNullOrEmpty(key))
        {
            return false;
        }

        if (_lookup == null)
        {
            BuildLookup();
        }
        return _lookup.TryGetValue(key, out entry);
    }

    private void BuildLookup()
    {
        _lookup = new Dictionary<string, InteractionPromptEntry>(_entries.Count);
        for (int i = 0; i < _entries.Count; i++)
        {
            InteractionPromptEntry entry = _entries[i];
            if (entry == null || string.IsNullOrEmpty(entry.Key))
            {
                continue;
            }
            _lookup[entry.Key] = entry;
        }
    }

    private static string FirstNonEmpty(string first, string second, string third)
    {
        if (!string.IsNullOrEmpty(first))
        {
            return first;
        }
        if (!string.IsNullOrEmpty(second))
        {
            return second;
        }
        return third;
    }

    private static string GetDefaultAction(string actionId, out bool blocked)
    {
        blocked = false;
        switch (actionId)
        {
            case "pick":
                return "Pick";
            case "use":
                return "Use";
            case "talk":
                return "Talk";
            case "door.open":
                return "Open";
            case "door.close":
                return "Close";
            case "door.unlock":
                return "Unlock with Key";
            case "door.locked":
                blocked = true;
                return "Locked";
            case "hide.enter":
                return "Hide";
            case "hide.exit":
                return "Leave";
            default:
                return "Interaction";
        }
    }
}
