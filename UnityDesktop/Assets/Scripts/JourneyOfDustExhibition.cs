using System.Collections.Generic;
using UnityEngine;

// A bounded, visitor-paced session. The village, controls and real farm remain the same.
public sealed partial class JourneyOfDustScene
{
    private const float ExhibitionPrepSeconds = 120f;
    private const float ExhibitionEventSpacing = 30f;
    private const float ExhibitionResultsSeconds = 435f;
    private static readonly WeatherEvent[] ExhibitionEvents =
    {
        WeatherEvent.Heatwave, WeatherEvent.Sandstorm, WeatherEvent.Drought,
        WeatherEvent.SaltyWater, WeatherEvent.Goat, WeatherEvent.PumpBroke,
        WeatherEvent.Rain, WeatherEvent.MorningDew
    };

    public static void ValidateExhibitionPlanForCI()
    {
        if (ExhibitionEvents.Length != 8 || new HashSet<WeatherEvent>(ExhibitionEvents).Count != 8)
            throw new System.InvalidOperationException("Exhibition requires eight distinct events.");
        if (ExhibitionEventSpacing < EventDuration || ExhibitionPrepSeconds + 7 * ExhibitionEventSpacing + EventDuration >= ExhibitionResultsSeconds
            || ExhibitionResultsSeconds >= GameDayDuration)
            throw new System.InvalidOperationException("Exhibition schedule exceeds the session budget.");
    }

    private sealed class ExhibitionResult
    {
        public WeatherEvent Event;
        public float Before, After;
        public int Losses;
        public bool Missed;
        public string Explanation;
    }

    private readonly List<ExhibitionResult> exhibitionResults = new List<ExhibitionResult>();
    private float exhibitionStart = -1f;
    private int exhibitionCompletedEvents;
    private int exhibitionCropLosses;
    private int exhibitionLossesAtStart;
    private float exhibitionHealthAtStart;
    private float exhibitionObservedSeconds;
    private float exhibitionHarvestHealth;
    private bool exhibitionManualWater;
    private bool exhibitionAssisted;
    private bool exhibitionKitOpen;
    private bool exhibitionKitUsed;
    private int exhibitionSeedTrait = -1;
    private string exhibitionProtectionAtStart;
    private Vector2 exhibitionSummaryScroll;
    private float nextExhibitionCropVisualAt;
    private float nextExhibitionWaterAt;
    private MaterialPropertyBlock exhibitionTint;

    private void ResetExhibitionSession()
    {
        exhibitionStart = -1f;
        exhibitionCompletedEvents = exhibitionCropLosses = exhibitionLossesAtStart = 0;
        exhibitionHealthAtStart = exhibitionHarvestHealth = exhibitionObservedSeconds = 0f;
        exhibitionManualWater = exhibitionAssisted = exhibitionKitOpen = exhibitionKitUsed = false;
        exhibitionSeedTrait = -1;
        exhibitionProtectionAtStart = null;
        exhibitionSummaryScroll = Vector2.zero;
        exhibitionResults.Clear();
        nextExhibitionCropVisualAt = nextExhibitionWaterAt = 0f;
    }

    // Wall-clock rather than scaled game time: opening a menu cannot stop the session.
    private void UpdateExhibitionSession()
    {
        if (gameplayEnded) return;
        if (exhibitionStart < 0f) exhibitionStart = Time.realtimeSinceStartup;
        float elapsed = Mathf.Max(0f, Time.realtimeSinceStartup - exhibitionStart);
        gameplayElapsedSeconds = Mathf.Min(GameDayDuration, elapsed);
        if (Time.time >= nextSkyUpdateAt)
        {
            nextSkyUpdateAt = Time.time + (graphicsQuality == 0 ? 0.15f : 0.03f);
            UpdateDaySky();
        }

        if (activeEvent != WeatherEvent.None)
        {
            float slotEnd = ExhibitionPrepSeconds + (activeEventNumber - 1) * ExhibitionEventSpacing + EventDuration;
            if (elapsed >= slotEnd)
            {
                EndWeatherEvent();
            }
            else
            {
                float visibleStep = Mathf.Min(Time.unscaledDeltaTime, 0.5f);
                exhibitionObservedSeconds += visibleStep;
                UpdateActiveEvent(visibleStep);
                if (chiefEventPlaced && Time.time >= chiefReturnAt) RestoreChief();
            }
        }

        if (elapsed >= ExhibitionPrepSeconds && activeEvent == WeatherEvent.None)
        {
            // Browser suspension can skip a whole window. Do not invent an observed result.
            while (exhibitionCompletedEvents < ExhibitionEvents.Length)
            {
                float start = ExhibitionPrepSeconds + exhibitionCompletedEvents * ExhibitionEventSpacing;
                if (elapsed < start) break;
                WeatherEvent next = ExhibitionEvents[exhibitionCompletedEvents];
                if (elapsed >= start + EventDuration)
                {
                    exhibitionResults.Add(new ExhibitionResult
                    {
                        Event = next, Missed = true,
                        Explanation = "Not witnessed (the session was interrupted)."
                    });
                    exhibitionCompletedEvents++;
                    continue;
                }

                CloseExhibitionMenus();
                if (growingCrops.Count == 0 && !playerWon)
                    PrepareDemonstrationCrop();
                StartWeatherEvent(next, exhibitionCompletedEvents + 1);
                // Shorten an event when the device resumed partway through its window.
                eventEndsAt = Time.time + Mathf.Max(0.1f, start + EventDuration - elapsed);
                break;
            }
        }

        if (elapsed >= ExhibitionResultsSeconds || (playerWon && exhibitionCompletedEvents == ExhibitionEvents.Length && elapsed >= 370f))
        {
            if (activeEvent != WeatherEvent.None) EndWeatherEvent();
            CloseExhibitionMenus();
            gameplayEnded = true;
            driveSpeed = throttleInput = steeringInput = 0f;
            mobileWaterHeld = mobileWaterButtonHeld = false;
            SetMenuPaused(false);
        }
    }

    private void CloseExhibitionMenus()
    {
        exhibitionKitOpen = helpOpen = tailorOpen = controlsOpen = cropInfoOpen = inventoryOpen = false;
        wifeDialogueLine = -1;
        SetMenuPaused(false);
    }

    private void ExhibitionRecordStart(WeatherEvent weather)
    {
        exhibitionHealthAtStart = ExhibitionAverageHealth();
        exhibitionObservedSeconds = 0f;
        exhibitionLossesAtStart = exhibitionCropLosses;
        exhibitionProtectionAtStart = ExhibitionProtection(weather);
    }

    private void ExhibitionRecordEnd(WeatherEvent weather)
    {
        if (exhibitionCompletedEvents >= ExhibitionEvents.Length || weather != ExhibitionEvents[exhibitionCompletedEvents]) return;
        string explanation = exhibitionProtectionAtStart ?? GetEventProtectionHint(weather);
        if (weather == WeatherEvent.PumpBroke)
            explanation = pumpRepaired ? "You repaired the pump; irrigation resumed." : "Pump unrepaired; irrigation was interrupted. Hydrogel can buffer short shortages.";
        exhibitionResults.Add(new ExhibitionResult
        {
            Event = weather, Before = exhibitionHealthAtStart, After = ExhibitionAverageHealth(),
            Losses = exhibitionCropLosses - exhibitionLossesAtStart,
            Missed = exhibitionObservedSeconds < EventDuration * 0.75f,
            Explanation = exhibitionObservedSeconds < EventDuration * 0.75f ? "Partly witnessed or interrupted. " + explanation : explanation
        });
        exhibitionCompletedEvents++;
        ShowChiefBanner(explanation, 6f);
        if (growingCrops.Count == 0 && !playerWon && exhibitionCompletedEvents < ExhibitionEvents.Length)
            ShowNotification("The next event will use an assisted replacement crop. The original loss is recorded.");
    }

    private float ExhibitionAverageHealth()
    {
        float sum = 0f;
        int count = 0;
        foreach (GrowingCrop crop in growingCrops)
            if (crop != null && crop.Root != null) { sum += crop.Health; count++; }
        return count == 0 ? 0f : sum / count;
    }

    private static bool IsSaltTolerant(GrowingCrop crop)
    {
        return crop.SeedTrait == 1 || crop.SeedTrait == 3 || crop.SeedType == FarmItemType.BarleySeeds;
    }

    private bool AllCropsHaveTrait(int trait)
    {
        if (growingCrops.Count == 0) return false;
        foreach (GrowingCrop crop in growingCrops)
            if (crop.SeedTrait != trait && crop.SeedTrait != 3) return false;
        return true;
    }

    private string ExhibitionProtection(WeatherEvent weather)
    {
        switch (weather)
        {
            case WeatherEvent.Heatwave:
                return (ChoseBiotech(3) || ChoseBiotech(1) || AllCropsHaveTrait(2))
                    ? "Heat protection chosen: shade, mulch or tolerant varieties limit heat stress."
                    : "No heat protection: high temperature increases water loss. Try shade or tolerant seeds.";
            case WeatherEvent.Sandstorm:
                return ChoseBiotech(1) ? "Mulch chosen: soil retains moisture during wind." : "No mulch: wind dries soil and disrupts irrigation.";
            case WeatherEvent.Drought:
                return (ChoseBiotech(0) || ChoseBiotech(1) || ChoseBiotech(2) || AllCropsHaveTrait(0))
                    ? "Water-saving protection chosen: drip, mulch, hydrogel or drought-tolerant seeds reduce stress."
                    : "No drought protection: scarce water causes stress. Try drip, hydrogel, mulch or tolerant varieties.";
            case WeatherEvent.SaltyWater:
                bool allSalt = growingCrops.Count > 0;
                foreach (GrowingCrop crop in growingCrops) allSalt &= IsSaltTolerant(crop);
                return allSalt ? "Salt-tolerant crop choice reduces salt stress; it does not remove salt from the soil."
                    : "Sensitive crop exposed to salinity. Try a tested salt-tolerant variety and suitable irrigation.";
            case WeatherEvent.Goat:
                return ChoseBiotech(5) ? "Fence chosen: a physical barrier protects the crop from grazing."
                    : "No fence: grazing damages the crop. A physical barrier helps.";
            case WeatherEvent.Rain: return "Rain adds moisture and can relieve stress; adjust irrigation rather than wasting water.";
            case WeatherEvent.MorningDew: return "Dew is condensation. It gives a small moisture benefit, not a full watering.";
            default: return GetEventProtectionHint(weather);
        }
    }

    // Add only selected kit items. The normal Souq, pickups and hotbar remain usable.
    private void AddExhibitionItem(FarmItemType item)
    {
        if (HasCollected(item)) return;
        int empty = System.Array.IndexOf(inventory, FarmItemType.None);
        if (empty >= 0) inventory[empty] = item;
    }

    private void WalkToExhibitionFarm()
    {
        if (farmer == null || farmer.Root == null || farmerController == null) return;
        if (vehicleBody != null) { driveSpeed = throttleInput = steeringInput = 0f; }
        vehicleMode = VehicleMode.OnFoot;
        vehicleModeTimer = 0f;
        SetDriverDoorAngle(0f);
        hasExitedCar = true;
        enteringHome = insideHome = false;
        farmer.Root.gameObject.SetActive(true);
        farmerController.enabled = false;
        farmer.Root.position = new Vector3(24f, GetTerrainHeight(24f, 96.7f) + 0.03f, 96.7f);
        farmer.Root.rotation = Quaternion.identity;
        farmerController.enabled = true;
        foundPlot = true;
        tutorialOpen = true;
        tutorialStep = 2;
        cameraVelocity = Vector3.zero;
        UpdateFarmerVisibility();
        UpdateHeldItem();
    }

    private void ApplyExhibitionKit()
    {
        // No silent changes to physical supplies: selections are additive, only before sowing.
        if (growingCrops.Count != 0 || gameplayElapsedSeconds >= ExhibitionPrepSeconds) return;
        int needed = HasCollected(CropChoiceSeeds[selectedCropIndex]) ? 0 : 1;
        if (!HasCollected(FarmItemType.WateringCan)) needed++;
        for (int i = 0; i < selectedBiotech.Length; i++) if (selectedBiotech[i] && !HasCollected(BiotechChoiceItems[i])) needed++;
        int available = 0;
        foreach (FarmItemType item in inventory) if (item == FarmItemType.None) available++;
        if (available < needed) { biotechValidationMessage = "Your bag is full; make room before taking the kit."; return; }
        exhibitionSeedTrait = selectedSeedIndex;
        exhibitionKitUsed = true;
        FarmItemType seed = CropChoiceSeeds[selectedCropIndex];
        AddExhibitionItem(seed);
        AddExhibitionItem(FarmItemType.WateringCan);
        for (int i = 0; i < selectedBiotech.Length; i++)
            if (selectedBiotech[i]) AddExhibitionItem(BiotechChoiceItems[i]);
        int slot = System.Array.IndexOf(inventory, seed);
        if (slot >= 5) { FarmItemType prior = inventory[0]; inventory[0] = inventory[slot]; inventory[slot] = prior; slot = 0; }
        if (slot >= 0) selectedInventorySlot = slot;
        CloseExhibitionMenus();
        WalkToExhibitionFarm();
        ShowChiefBanner("Your kit is ready. Plant your seed, then water it. Choices affect every challenge.", 5f);
    }

    private void PrepareDemonstrationCrop()
    {
        exhibitionAssisted = true;
        FarmItemType seed = FarmItemType.WheatSeeds;
        for (int i = 0; i < inventory.Length; i++)
            if (IsSeedItem(inventory[i])) { seed = inventory[i]; break; }
        if (exhibitionKitUsed) seed = CropChoiceSeeds[selectedCropIndex];
        AddExhibitionItem(FarmItemType.WateringCan);
        WalkToExhibitionFarm();
        if (PlantCropAt(new Vector3(24f, 0f, 99f), seed, false))
        {
            GrowCrop(growingCrops[growingCrops.Count - 1], 0.25f);
            ShowNotification("Assisted demonstration crop planted; your original result stays separate.");
        }
    }

    private Rect ExhibitionHudRect()
    {
        float width = Mathf.Min(240f, Screen.width - 24f);
        float y = activeEvent == WeatherEvent.None ? 108f : Mathf.Max(195f, Screen.height - 235f);
        return new Rect(12f, y, width, 76f);
    }

    private bool ExhibitionHudContains(Vector2 pointer)
    {
        return ExhibitionHudRect().Contains(new Vector2(pointer.x, Screen.height - pointer.y));
    }

    private void DrawExhibitionHud()
    {
        if (gameplayEnded || exhibitionKitOpen || helpOpen || controlsOpen || inventoryOpen || cropInfoOpen || tailorOpen) return;
        Rect rect = ExhibitionHudRect();
        int remain = Mathf.Max(0, Mathf.CeilToInt(ExhibitionResultsSeconds - gameplayElapsedSeconds));
        GUI.Box(rect, GUIContent.none, panelStyle);
        GUI.Label(new Rect(rect.x + 8f, rect.y + 2f, rect.width - 16f, 22f),
            $"{remain / 60}:{remain % 60:00}  |  EVENTS {exhibitionCompletedEvents}/8", hintStyle);
        if (gameplayElapsedSeconds < ExhibitionPrepSeconds && growingCrops.Count == 0 && !exhibitionKitUsed)
        {
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 25f, rect.width - 10f, 22f), "CHOOSE FARM KIT / QUICK ROUTE"))
            {
                exhibitionKitOpen = true;
                driveSpeed = throttleInput = steeringInput = 0f;
            }
        }
        else
            GUI.Label(new Rect(rect.x + 8f, rect.y + 24f, rect.width - 16f, 22f),
                activeEvent == WeatherEvent.None ? "Farm and prepare" : GetEventDisplayName(activeEvent), GUI.skin.label);
        GrowingCrop near = ExhibitionNearbyCrop();
        if (near != null && HasCollected(FarmItemType.WateringCan))
        {
            string label = near.Growth >= 1f ? "HARVEST" : $"WATER  |  growth {Mathf.RoundToInt(near.Growth * 100f)}%";
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 49f, rect.width - 10f, 23f), label))
            {
                if (near.Growth >= 1f) HarvestCrop(near);
                else if (Time.time >= nextExhibitionWaterAt)
                {
                    nextExhibitionWaterAt = Time.time + 0.6f;
                    if (TryIrrigateCrop(near, 0.10f, true) && activeEvent == WeatherEvent.SaltyWater)
                        ApplyCropDamage(near, IsSaltTolerant(near) ? 0.2f : 0.55f);
                    else if (pumpBroken && !pumpRepaired) ShowNotification("Repair the pump first.");
                }
            }
        }
    }

    private GrowingCrop ExhibitionNearbyCrop()
    {
        if (vehicleMode != VehicleMode.OnFoot || farmer == null || farmer.Root == null) return null;
        GrowingCrop found = null;
        float best = 3f;
        foreach (GrowingCrop crop in growingCrops)
        {
            float distance = HorizontalDistance(crop.Position, farmer.Root.position);
            if (distance < best) { found = crop; best = distance; }
        }
        return found;
    }

    private void ApplyExhibitionTint(Renderer renderer, Color color)
    {
        Material material = renderer.sharedMaterial;
        if (material == null) return;
        if (exhibitionTint == null) exhibitionTint = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(exhibitionTint);
        if (material.HasProperty("_BaseColor")) exhibitionTint.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) exhibitionTint.SetColor("_Color", color);
        renderer.SetPropertyBlock(exhibitionTint);
    }

    private void DrawExhibitionKit()
    {
        Matrix4x4 old = GUI.matrix;
        float scale = Mathf.Min(1f, Mathf.Min((Screen.width - 12f) / 580f, (Screen.height - 12f) / 510f));
        GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        Rect panel = new Rect((Screen.width / scale - 580f) / 2f, (Screen.height / scale - 510f) / 2f, 580f, 510f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 16, panel.y + 8, 548, 38), "Choose your farm kit", titleStyle);
        GUI.Label(new Rect(panel.x + 16, panel.y + 49, 548, 28), "1. Choose a crop", sectionStyle);
        selectedCropIndex = GUI.SelectionGrid(new Rect(panel.x + 16, panel.y + 78, 548, 66), selectedCropIndex, CropChoiceNames, 3);
        GUI.Label(new Rect(panel.x + 16, panel.y + 150, 548, 28), "2. Choose a seed variety (simulation)", sectionStyle);
        selectedSeedIndex = GUI.SelectionGrid(new Rect(panel.x + 16, panel.y + 181, 548, 66), selectedSeedIndex, SeedChoiceNames, 2);
        GUI.Label(new Rect(panel.x + 16, panel.y + 252, 548, 28), "3. Select up to three protections", sectionStyle);
        int count = 0;
        for (int i = 0; i < selectedBiotech.Length; i++) if (selectedBiotech[i]) count++;
        for (int i = 0; i < selectedBiotech.Length; i++)
        {
            Rect check = new Rect(panel.x + 18 + (i % 2) * 272, panel.y + 286 + (i / 2) * 42, 268, 38);
            bool selected = GUI.Toggle(check, selectedBiotech[i], BiotechChoiceNames[i]);
            if (selected != selectedBiotech[i] && (!selected || count < 3))
            {
                selectedBiotech[i] = selected;
                count += selected ? 1 : -1;
            }
        }
        GUI.Label(new Rect(panel.x + 16, panel.y + 416, 548, 26), biotechValidationMessage ?? (count + "/3 protections. Varieties vary; no crop is immune."), GUI.skin.label);
        if (GUI.Button(new Rect(panel.x + 14, panel.y + 450, 150, 44), "KEEP EXPLORING")) exhibitionKitOpen = false;
        if (GUI.Button(new Rect(panel.x + 176, panel.y + 450, 390, 44), "TAKE KIT AND GO TO FARM")) ApplyExhibitionKit();
        GUI.matrix = old;
    }

    private void DrawExhibitionSummary()
    {
        float width = Mathf.Min(850f, Screen.width - 24f);
        float height = Screen.height - 24f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, 12f, width, height);
        GUI.color = new Color(0.04f, 0.05f, 0.05f, 0.94f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Box(panel, GUIContent.none, panelStyle);
        int witnessed = 0;
        foreach (ExhibitionResult result in exhibitionResults) if (!result.Missed) witnessed++;
        GUIStyle header = new GUIStyle(titleStyle) { fontSize = width < 500 ? 20 : 27, wordWrap = true };
        GUIStyle text = new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = width < 500 ? 13 : 17, normal = { textColor = HudCream } };
        GUI.Label(new Rect(panel.x + 14, panel.y + 8, width - 28, 40), "VILLAGE CHIEF | FIELD REPORT", header);
        string outcome = playerWon ? "Harvest secured" : "No harvest this session";
        if (exhibitionAssisted) outcome += " (assisted crop)";
        if (exhibitionCropLosses > 0) outcome += " | crops lost: " + exhibitionCropLosses;
        GUI.Label(new Rect(panel.x + 14, panel.y + 55, width - 28, 58),
            outcome + "\nEvents witnessed " + witnessed + "/8 | Manual watering: " + (exhibitionManualWater ? "yes" : "no") + (playerWon ? " | Harvest health: " + Mathf.RoundToInt(exhibitionHarvestHealth) + "%" : ""), text);
        Rect view = new Rect(panel.x + 12, panel.y + 116, width - 24, Mathf.Max(64f, height - 178f));
        float innerWidth = view.width - 22;
        exhibitionSummaryScroll = GUI.BeginScrollView(view, exhibitionSummaryScroll, new Rect(0, 0, innerWidth, exhibitionResults.Count * 100f + 64f));
        float y = 0f;
        foreach (ExhibitionResult result in exhibitionResults)
        {
            string line = GetEventDisplayName(result.Event) + " — " + (result.Missed ? "Not witnessed" : "Health " + Mathf.RoundToInt(result.Before) + "% → " + Mathf.RoundToInt(result.After) + "%; lost " + result.Losses);
            GUI.Label(new Rect(6, y, innerWidth - 12, 28), line, text);
            GUI.Label(new Rect(6, y + 29, innerWidth - 12, 67), result.Explanation, text);
            y += 100f;
        }
        GUI.Label(new Rect(6, y, innerWidth - 12, 64), "This is a learning simulation, not a prediction of real crop yields. Use appropriate varieties and local agricultural advice.", text);
        GUI.EndScrollView();
        if (GUI.Button(new Rect(panel.x + 12, panel.y + height - 52, width - 24, 40), "PLAY AGAIN / NEXT VISITOR"))
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            WebFxReload();
#else
            RestartDay();
#endif
        }
    }
}
