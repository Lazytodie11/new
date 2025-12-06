// MissionMenuDisplay.cs
using TMPro;
using UnityEngine;
using Code.Mission;

public class MissionMenuDisplay : MonoBehaviour
{
    [Header("Assign these in Inspector")]
    public TextMeshProUGUI textNPC;      // Slot 0: Destroy NPC progress
    public TextMeshProUGUI textResource; // Slot 1: Collect Resources progress
    public TextMeshProUGUI textStation;  // Slot 2: Interact with Station ✔

    private void OnEnable()
    {
        Debug.Log("MissionMenuDisplay → OnEnable, refreshing mission UI");
        UpdateMissionDisplay();
    }

    /// <summary>
    /// Logs raw mission text & completion, then updates UI.
    /// </summary>
    public void UpdateMissionDisplay()
    {
        var manager = MissionManager.Instance;
        if (manager == null)
        {
            Debug.LogError("MissionManager.Instance is null!");
            return;
        }

        var seq = manager.missionSequence;
        if (seq == null)
        {
            Debug.LogError("missionSequence is null!");
            return;
        }

        Debug.Log($"[MissionMenuDisplay] missionSequence.Count = {seq.Count}");

        // Helper to strip "Progress: " prefix if any
        string StripPrefix(string raw)
        {
            const string prefix = "Progress: ";
            return raw.StartsWith(prefix) ? raw.Substring(prefix.Length) : raw;
        }

        // SLOT 0: Destroy NPC
        if (seq.Count > 0)
        {
            var m = seq[0];
            string raw = m.GetProgressText();
            bool done = m.IsCompleted;
            Debug.Log($"[Slot 0] DestroyNPC → GetProgressText() = '{raw}', IsCompleted = {done}");
            if (textNPC != null)
                textNPC.text = $"{StripPrefix(raw)}";
        }

        // SLOT 1: Collect Resources
        if (seq.Count > 1)
        {
            var m = seq[1];
            string raw = m.GetProgressText();
            bool done = m.IsCompleted;
            Debug.Log($"[Slot 1] CollectResources → GetProgressText() = '{raw}', IsCompleted = {done}");
            if (textResource != null)
                textResource.text = $"{StripPrefix(raw)}";
        }

        // SLOT 2: Interact with Station
        if (seq.Count > 2)
        {
            var m = seq[2];
            string raw = m.GetProgressText();
            bool done = m.IsCompleted;
            Debug.Log($"[Slot 2] InteractStation → GetProgressText() = '{raw}', IsCompleted = {done}");
            if (textStation != null)
                textStation.text = done ? "Done" : "";
        }
    }
}
