using System;
using System.Collections.Generic;
using System.IO;
using Scrapfall.Core;
using Scrapfall.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Scrapfall.Saving
{
    /// <summary>
    /// Saves and loads the player's progress as a JSON file.
    ///
    /// - On Awake it LOADS the file into the Wallet, Inventory and LootBoxState assets.
    /// - It listens to their OnChanged events. Any change marks the save as "dirty",
    ///   and the file is written once at the end of that frame (LateUpdate), so buying
    ///   one box (which changes 3 things) only writes the file once.
    /// - Put one SaveSystem in EVERY scene. Because every change is saved right away,
    ///   loading again in the next scene always gives the same, up-to-date values.
    ///
    /// DefaultExecutionOrder(-100) makes this Awake run before other scripts' Awake/Start,
    /// so they already see loaded values.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [AddComponentMenu("Scrapfall/Saving/Save System")]
    public class SaveSystem : MonoBehaviour
    {
        [Header("What gets saved (shared assets)")]
        [SerializeField] private Wallet wallet;
        [SerializeField] private Inventory inventory;
        [SerializeField] private LootBoxState boxState;

        [Header("File")]
        [Tooltip("File name inside Application.persistentDataPath. Right-click this component > 'Log Save File Path' to find it.")]
        [SerializeField] private string fileName = "scrapfall_save.json";

        [Tooltip("Write the JSON with line breaks so it's easy to read in a text editor.")]
        [SerializeField] private bool prettyPrint = true;

        [Header("Debug")]
        [Tooltip("Print a Console message on every load/save.")]
        [SerializeField] private bool logSaveAndLoad = true;

        [Header("Events")]
        [Tooltip("Invoked after Reset Save (e.g. to close popups).")]
        [SerializeField] private UnityEvent onSaveReset = new UnityEvent();

        /// <summary>Code event fired after Reset Save.</summary>
        public event Action SaveReset;

        // True while we're pushing loaded values into the assets, so their
        // OnChanged events don't trigger a pointless save of what we just loaded.
        private bool isApplyingSave;

        // True when something changed and the file needs writing.
        private bool saveRequested;

        public string SaveFilePath => Path.Combine(Application.persistentDataPath, fileName);

        // ------------------------------------------------------------------ Unity events

        private void Awake()
        {
            Load();
        }

        private void OnEnable()
        {
            if (!HasAllReferences()) return;
            wallet.OnChanged += RequestSave;
            inventory.OnChanged += RequestSave;
            boxState.OnChanged += RequestSave;
        }

        private void OnDisable()
        {
            if (HasAllReferences())
            {
                wallet.OnChanged -= RequestSave;
                inventory.OnChanged -= RequestSave;
                boxState.OnChanged -= RequestSave;
            }

            // Leaving the scene or stopping Play mode: write anything not saved yet.
            SaveIfRequested();
        }

        private void LateUpdate()
        {
            SaveIfRequested();
        }

        // On mobile the app may be killed while paused, so save then too.
        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveIfRequested();
        }

        private void OnApplicationQuit()
        {
            SaveIfRequested();
        }

        // ------------------------------------------------------------------ Public API

        /// <summary>Reads the save file and puts the values into the shared assets.</summary>
        public void Load()
        {
            if (!HasAllReferences())
            {
                Debug.LogError("[SaveSystem] Missing Wallet / Inventory / LootBoxState reference.", this);
                return;
            }

            SaveData data = ReadFile();

            isApplyingSave = true;
            if (data == null)
            {
                // No save yet (or it was broken): start fresh.
                ApplyFreshStart();
            }
            else
            {
                Apply(data);
            }
            isApplyingSave = false;

            // A fresh start gets written to disk straight away; a loaded save doesn't need re-writing.
            saveRequested = data == null;

            if (logSaveAndLoad)
            {
                Debug.Log(data == null
                    ? $"[SaveSystem] No save found - new game. ({SaveFilePath})"
                    : $"[SaveSystem] Loaded: {wallet.Scrap} Scrap, {wallet.Gems} Gems, {inventory.OwnedCount} items.", this);
            }
        }

        /// <summary>Writes the current values to the save file right now.</summary>
        public void Save()
        {
            if (!HasAllReferences()) return;

            string json = JsonUtility.ToJson(Capture(), prettyPrint);
            try
            {
                File.WriteAllText(SaveFilePath, json);
                saveRequested = false;
                if (logSaveAndLoad)
                {
                    Debug.Log($"[SaveSystem] Saved: {wallet.Scrap} Scrap, {wallet.Gems} Gems, {inventory.OwnedCount} items.", this);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Could not write save file: {e.Message}", this);
            }
        }

        /// <summary>
        /// Deletes the save and goes back to starting values. Hook a "Reset Save" button's OnClick to this.
        /// </summary>
        [ContextMenu("Reset Save")]
        public void ResetSave()
        {
            if (!HasAllReferences()) return;

            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }

            isApplyingSave = true;
            ApplyFreshStart();
            isApplyingSave = false;

            Save();

            if (logSaveAndLoad) Debug.Log("[SaveSystem] Save reset.", this);
            SaveReset?.Invoke();
            onSaveReset.Invoke();
        }

        [ContextMenu("Log Save File Path")]
        private void LogSaveFilePath()
        {
            Debug.Log($"[SaveSystem] Save file: {SaveFilePath}", this);
        }

        // ------------------------------------------------------------------ Helpers

        private void RequestSave()
        {
            if (!isApplyingSave)
            {
                saveRequested = true;
            }
        }

        private void SaveIfRequested()
        {
            if (saveRequested)
            {
                Save();
            }
        }

        private SaveData ReadFile()
        {
            if (!File.Exists(SaveFilePath))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(SaveFilePath);
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveSystem] Save file is broken, starting fresh. ({e.Message})", this);
                return null;
            }
        }

        private void ApplyFreshStart()
        {
            wallet.ResetToStartingValues();
            inventory.Clear();
            boxState.ResetAll();
        }

        /// <summary>Save file -> shared assets.</summary>
        private void Apply(SaveData data)
        {
            wallet.SetBalances(data.scrap, data.gems);

            List<OwnedItem> owned = new List<OwnedItem>();
            if (data.items != null)
            {
                foreach (SavedItem saved in data.items)
                {
                    ItemData item = inventory.FindById(saved.id);
                    if (item == null)
                    {
                        // e.g. the item was deleted or its ID changed.
                        Debug.LogWarning($"[SaveSystem] Saved item id '{saved.id}' not found in Inventory's All Items. Skipped.", this);
                        continue;
                    }
                    owned.Add(new OwnedItem(item, saved.level));
                }
            }
            inventory.SetAll(owned);

            PityCounters pity = new PityCounters
            {
                boxesSinceEpic = data.boxesSinceEpic,
                boxesSinceLegendary = data.boxesSinceLegendary
            };
            boxState.SetAll(data.scrapBoxPurchases, pity);
        }

        /// <summary>Shared assets -> save file data.</summary>
        private SaveData Capture()
        {
            SaveData data = new SaveData
            {
                scrap = wallet.Scrap,
                gems = wallet.Gems,
                scrapBoxPurchases = boxState.ScrapBoxPurchases,
                boxesSinceEpic = boxState.Pity.boxesSinceEpic,
                boxesSinceLegendary = boxState.Pity.boxesSinceLegendary
            };

            foreach (OwnedItem owned in inventory.GetOwnedItems())
            {
                data.items.Add(new SavedItem { id = owned.Item.ItemId, level = owned.Level });
            }
            return data;
        }

        private bool HasAllReferences()
        {
            return wallet != null && inventory != null && boxState != null;
        }
    }
}
