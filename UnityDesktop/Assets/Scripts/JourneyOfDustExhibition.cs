using System.Collections.Generic;
using UnityEngine;

// A bounded, visitor-paced session. The village, controls and real farm remain the same.
public sealed partial class JourneyOfDustScene
{
    private const float ExhibitionPrepSeconds = 95f;
    private const float ExhibitionEventSpacing = 33f;
    private const float ExhibitionResultsSeconds = 420f;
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
        public bool Interrupted;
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
    private bool exhibitionTutorialDismissed;
    private bool exhibitionKitPrompted;
    private bool exhibitionHarvestAssisted;
    private bool exhibitionKitOpen;
    private bool exhibitionKitUsed;
    private int exhibitionSeedTrait = -1;
    private string exhibitionProtectionAtStart;
    private Vector2 exhibitionSummaryScroll;
    private float nextExhibitionCropVisualAt;
    private float nextExhibitionWaterAt;
    private MaterialPropertyBlock exhibitionTint;
    private Rect exhibitionEventRegion;

    private void ResetExhibitionSession()
    {
        exhibitionStart = -1f;
        exhibitionCompletedEvents = exhibitionCropLosses = exhibitionLossesAtStart = 0;
        exhibitionHealthAtStart = exhibitionHarvestHealth = exhibitionObservedSeconds = 0f;
        exhibitionManualWater = exhibitionAssisted = exhibitionKitOpen = exhibitionKitUsed = false;
        exhibitionTutorialDismissed = exhibitionKitPrompted = exhibitionHarvestAssisted = false;
        exhibitionSeedTrait = -1;
        exhibitionProtectionAtStart = null;
        exhibitionSummaryScroll = Vector2.zero;
        exhibitionResults.Clear();
        nextExhibitionCropVisualAt = nextExhibitionWaterAt = 0f;
        exhibitionEventRegion = new Rect();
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

        // Give first-time visitors a guided escape from the exploration phase.
        if (elapsed >= 45f && elapsed < 65f && !exhibitionKitPrompted && !manualRouteSelected && !exhibitionKitUsed && growingCrops.Count == 0 && !HasCollectedSeedPacket())
        {
            exhibitionKitPrompted = true;
            CloseExhibitionMenus();
            exhibitionKitOpen = true;
            driveSpeed = throttleInput = steeringInput = 0f;
        }
        if (activeEvent != WeatherEvent.None)
        {
            // Event instructions stay visible; other windows are for preparation and breaks.
            if (helpOpen || controlsOpen || cropInfoOpen || inventoryOpen || tailorOpen || wifeDialogueLine >= 0) CloseExhibitionMenus();
            float slotEnd = ExhibitionPrepSeconds + (activeEventNumber - 1) * ExhibitionEventSpacing + EventDuration;
            if (elapsed >= slotEnd)
            {
                EndWeatherEvent();
            }
            else
            {
                float visibleStep = Mathf.Min(Time.unscaledDeltaTime, 0.5f);
                if (Application.isFocused && !exhibitionKitOpen && !helpOpen && !controlsOpen && !cropInfoOpen && !inventoryOpen && !tailorOpen && wifeDialogueLine < 0)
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
                        Event = next, Missed = true, Interrupted = true,
                        Explanation = "The session was interrupted. " + GetEventProtectionHint(next)
                    });
                    exhibitionCompletedEvents++;
                    continue;
                }

                CloseExhibitionMenus();
                if (exhibitionCompletedEvents == 0 && growingCrops.Count == 0 && exhibitionKitUsed && !playerWon) ShowNotification("Preparation time ended. We will demonstrate with your chosen kit.");
                if (growingCrops.Count == 0 && !playerWon)
                    PrepareDemonstrationCrop();
                StartWeatherEvent(next, exhibitionCompletedEvents + 1);
                // Shorten an event when the device resumed partway through its window.
                eventEndsAt = Time.time + Mathf.Max(0.1f, start + EventDuration - elapsed);
                break;
            }
        }

        if (elapsed >= ExhibitionResultsSeconds || (playerWon && exhibitionCompletedEvents == ExhibitionEvents.Length))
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
            Missed = exhibitionObservedSeconds <= 0.01f,
            Interrupted = exhibitionObservedSeconds < EventDuration * 0.75f,
            Explanation = explanation
        });
        exhibitionCompletedEvents++;
        float after = ExhibitionAverageHealth();
        string verdict = exhibitionCropLosses > exhibitionLossesAtStart ? "Crop lost. " :
            after < exhibitionHealthAtStart - 5f ? "Your crop was stressed. " : "Well done. ";
        ShowChiefBanner(verdict + explanation, ExhibitionEventSpacing - EventDuration - 0.5f);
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
        Vector3 approach = growingCrops.Count > 0 ? growingCrops[0].Position + Vector3.back * 2.3f : new Vector3(22.4f, 0f, 97.2f);
        approach.y = GetTerrainHeight(approach.x, approach.z) + 0.03f;
        farmer.Root.position = approach;
        farmer.Root.rotation = Quaternion.identity;
        farmerController.enabled = true;
        foundPlot = true;
        tutorialOpen = !exhibitionTutorialDismissed && !exhibitionManualWater;
        tutorialStep = growingCrops.Count == 0 ? 2 : 3;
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
        exhibitionSeedTrait = selectedSeedIndex == 4 ? -1 : selectedSeedIndex;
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
        float y = 112f;
        return new Rect(12f, y, width, 132f);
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
        if (growingCrops.Count == 0 && !exhibitionKitUsed && !manualProtectionChoiceComplete && HasCollectedSeedPacket() && IsNearSouq())
        {
            GUI.Label(new Rect(rect.x + 8f, rect.y + 48f, rect.width - 16f, 22f), "Optional: collect protections", GUI.skin.label);
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 92f, rect.width - 10f, 34f), "HEAD TO FARM"))
            {
                manualProtectionChoiceComplete = true;
                ShowNotification("Leave through the Souq door and follow the farm road.");
            }
        }
        if (growingCrops.Count == 0 && !exhibitionKitUsed && HasCollectedSeedPacket() && HasCollected(FarmItemType.WateringCan))
        {
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 66f, rect.width - 10f, 22f), "SEED INFORMATION"))
            {
                cropInfoOpen = true;
                return;
            }
        }
        GrowingCrop near = ExhibitionNearbyCrop();
        GrowingCrop statusCrop = near ?? (growingCrops.Count > 0 ? growingCrops[0] : null);
        if (statusCrop != null)
        {
            GUI.Label(new Rect(rect.x + 8f, rect.y + 47f, rect.width - 16f, 20f), $"Health {Mathf.RoundToInt(statusCrop.Health)}%  |  Growth {Mathf.RoundToInt(statusCrop.Growth * 100f)}%", GUI.skin.label);
            GUI.Label(new Rect(rect.x + 8f, rect.y + 66f, rect.width - 16f, 20f), $"Moisture {Mathf.RoundToInt(statusCrop.Moisture)}%  |  Salt {Mathf.RoundToInt(statusCrop.Salinity)}%", GUI.skin.label);
        }
        if (growingCrops.Count == 0 && exhibitionKitUsed && !playerWon && gameplayElapsedSeconds < ExhibitionPrepSeconds)
        {
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 92f, rect.width - 10f, 34f), "PLANT SELECTED SEED"))
            {
                FarmItemType seed = CropChoiceSeeds[selectedCropIndex];
                int slot = System.Array.IndexOf(inventory, seed);
                if (slot >= 0)
                {
                    WalkToExhibitionFarm();
                    selectedInventorySlot = slot;
                    PlantCropAt(new Vector3(24f, 0f, 99f), seed, true);
                }
                else ShowNotification("Select a seed from the Souq.");
            }
        }
        if (near == null && growingCrops.Count > 0 && farmer != null && farmer.Root != null
            && HorizontalDistance(farmer.Root.position, growingCrops[0].Position) > 5f)
        {
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 92f, rect.width - 10f, 34f), "RETURN TO FARM")) WalkToExhibitionFarm();
        }
        if (near != null && HasCollected(FarmItemType.WateringCan))
        {
            string label = near.Growth >= 1f ? "HARVEST" : pumpBroken && !pumpRepaired ? "REPAIR PUMP ABOVE" : near.Growth >= GetCropGrowthCap(near) ? "WATER / STAGE LIMIT" : "WATER CROP";
            if (GUI.Button(new Rect(rect.x + 5f, rect.y + 92f, rect.width - 10f, 34f), label))
            {
                if (near.Growth >= 1f) HarvestCrop(near);
                else if (Time.time >= nextExhibitionWaterAt)
                {
                    nextExhibitionWaterAt = Time.time + 0.6f;
                    if (TryIrrigateCrop(near, 0.12f, true))
                    {
                        if (activeEvent == WeatherEvent.SaltyWater) ApplyCropDamage(near, IsSaltTolerant(near) ? 0.2f : 0.55f);
                        ShowNotification("Water applied. Check the soil moisture.");
                    }
                    else if (pumpBroken && !pumpRepaired) ShowNotification("Repair the pump first.");
                    else ShowNotification("Water not needed yet, or the tank is empty.");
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

    // The kit automatically deploys these non-colliding visual aids at sowing.
    private void BuildExhibitionProtections(GrowingCrop crop, Transform world)
    {
        if (!ChoseBiotech(5) && !ChoseBiotech(3) && !ChoseBiotech(1) && !ChoseBiotech(2) && !ChoseBiotech(0) && !ChoseBiotech(4)) return;
        var root = new GameObject("Installed farm protections");
        root.transform.SetParent(world, true);
        root.transform.position = crop.Position;
        crop.Protections = root;
        void Part(string name, Vector3 offset, Vector3 size, Color color)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = offset;
            part.transform.localScale = size;
            part.GetComponent<Collider>().enabled = false;
            ApplyExhibitionTint(part.GetComponent<Renderer>(), color);
        }
        Color wood = new Color(.38f, .22f, .11f);
        if (ChoseBiotech(5))
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int corner = -1; corner <= 1; corner += 2)
                    Part("Fence post", new Vector3(side * 2f, .4f, corner * 2f), new Vector3(.12f, 1.05f, .12f), wood);
                Part("Fence rail", new Vector3(side * 2f, .48f, 0f), new Vector3(.09f, .15f, 4f), wood);
                Part("Fence rail", new Vector3(0f, .48f, side * 2f), new Vector3(4f, .15f, .09f), wood);
            }
        }
        if (ChoseBiotech(3))
        {
            for (int side = -1; side <= 1; side += 2)
                Part("Shade support", new Vector3(side * 1.3f, 1.1f, .7f), new Vector3(.11f, 2.2f, .11f), wood);
            Part("Shade net", new Vector3(0f, 2.2f, .7f), new Vector3(2.8f, .05f, 1.4f), new Color(.14f,.38f,.22f));
        }
        if (ChoseBiotech(0)) Part("Drip line", new Vector3(0f, -.08f, .45f), new Vector3(2.7f, .06f, .07f), new Color(.08f,.20f,.26f));
        if (ChoseBiotech(1)) Part("Mulch layer", new Vector3(0f, -.12f, 0f), new Vector3(1.4f,.045f,1.4f), new Color(.62f,.44f,.23f));
        if (ChoseBiotech(2)) Part("Hydrogel marker", new Vector3(.9f, -.04f, -.8f), new Vector3(.13f,.13f,.13f), new Color(.15f,.67f,.86f));
        if (ChoseBiotech(4)) Part("Biofertilizer marker", new Vector3(-.9f, -.04f, -.8f), new Vector3(.13f,.13f,.13f), new Color(.43f,.78f,.30f));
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
        float scale = Mathf.Min(1f, Mathf.Min((Screen.width - 12f) / 580f, (Screen.height - 12f) / 600f));
        GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        Rect panel = new Rect((Screen.width / scale - 580f) / 2f, (Screen.height / scale - 600f) / 2f, 580f, 600f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 16, panel.y + 8, 548, 38), "Choose your farm kit", titleStyle);
        GUI.Label(new Rect(panel.x + 16, panel.y + 49, 548, 28), "1. Choose a crop", sectionStyle);
        selectedCropIndex = GUI.SelectionGrid(new Rect(panel.x + 16, panel.y + 78, 548, 66), selectedCropIndex, CropChoiceNames, 3);
        GUI.Label(new Rect(panel.x + 16, panel.y + 146, 548, 24), "2. Choose a seed variety (simulation)", sectionStyle);
        selectedSeedIndex = GUI.SelectionGrid(new Rect(panel.x + 16, panel.y + 181, 548, 90), selectedSeedIndex, SeedChoiceNames, 2);
        string[] seedInfo = { "Reduces drought stress.", "Reduces salt stress; does not remove salt.", "Reduces heat stress.", "Broad, weaker tolerance; slightly slower growth.", "Baseline seeds: no extra simulated trait." };
        GUI.Label(new Rect(panel.x + 16, panel.y + 275, 548, 24), seedInfo[selectedSeedIndex], GUI.skin.label);
        GUI.Label(new Rect(panel.x + 16, panel.y + 301, 548, 28), "3. Select up to three protections", sectionStyle);
        int count = 0;
        for (int i = 0; i < selectedBiotech.Length; i++) if (selectedBiotech[i]) count++;
        for (int i = 0; i < selectedBiotech.Length; i++)
        {
            Rect check = new Rect(panel.x + 18 + (i % 2) * 272, panel.y + 333 + (i / 2) * 53, 268, 30);
            bool selected = GUI.Toggle(check, selectedBiotech[i], BiotechChoiceNames[i]);
            string[] tips = { "Efficient water delivery", "Slows soil moisture loss", "Retains soil water", "Reduces heat stress", "Beneficial microbes / nutrients", "Blocks grazing animals" };
            GUI.Label(new Rect(check.x + 17, check.y + 25, check.width - 17, 22), tips[i], GUI.skin.label);
            if (selected != selectedBiotech[i] && (!selected || count < 3))
            {
                selectedBiotech[i] = selected;
                count += selected ? 1 : -1;
            }
        }
        GUI.Label(new Rect(panel.x + 16, panel.y + 495, 548, 32), biotechValidationMessage ?? (count + "/3 protections. Seed traits are simulated; no crop is immune."), GUI.skin.label);
        if (GUI.Button(new Rect(panel.x + 14, panel.y + 540, 150, 44), "KEEP EXPLORING")) { manualRouteSelected = true; exhibitionKitOpen = false; }
        if (GUI.Button(new Rect(panel.x + 176, panel.y + 540, 390, 44), "TAKE KIT AND GO TO FARM")) ApplyExhibitionKit();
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
        int witnessed = 0, partial = 0;
        foreach (ExhibitionResult result in exhibitionResults) { if (!result.Missed && !result.Interrupted) witnessed++; else if (!result.Missed) partial++; }
        GUIStyle header = new GUIStyle(titleStyle) { fontSize = width < 500 ? 20 : 27, wordWrap = true };
        GUIStyle text = new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = width < 500 ? 13 : 17, normal = { textColor = HudCream } };
        GUI.Label(new Rect(panel.x + 14, panel.y + 8, width - 28, 40), "VILLAGE CHIEF | FIELD REPORT", header);
        string outcome = playerWon && !exhibitionHarvestAssisted ? (exhibitionHarvestHealth >= 65f ? "Congratulations! Your family has food." : "Partial harvest — learn from the stress.") : playerWon ? "Demonstration harvest; original crop outcome remains." : "No harvest — every experiment teaches us something.";
        if (exhibitionAssisted) outcome += " (assisted crop)";
        if (exhibitionCropLosses > 0) outcome += " | crops lost: " + exhibitionCropLosses;
        GUI.Label(new Rect(panel.x + 14, panel.y + 55, width - 28, 72),
            outcome + "\nEvents recorded " + exhibitionResults.Count + "/8 | Fully seen " + witnessed + "/8 | Partial " + partial + " | Manual water: " + (exhibitionManualWater ? "yes" : "no") + (playerWon ? " | Harvest health: " + Mathf.RoundToInt(exhibitionHarvestHealth) + "%" : ""), text);
        Rect view = new Rect(panel.x + 12, panel.y + 130, width - 24, Mathf.Max(64f, height - 192f));
        float innerWidth = view.width - 22;
        exhibitionSummaryScroll = GUI.BeginScrollView(view, exhibitionSummaryScroll, new Rect(0, 0, innerWidth, exhibitionResults.Count * 100f + 100f));
        float y = 0f;
        foreach (ExhibitionResult result in exhibitionResults)
        {
            string line = GetEventDisplayName(result.Event) + ": " + (result.Missed ? "Not seen / review lesson" : "Health " + Mathf.RoundToInt(result.Before) + "% to " + Mathf.RoundToInt(result.After) + "%; lost " + result.Losses + (result.Interrupted ? " (partial)" : ""));
            GUI.Label(new Rect(6, y, innerWidth - 12, 28), line, text);
            GUI.Label(new Rect(6, y + 29, innerWidth - 12, 67), result.Explanation, text);
            y += 100f;
        }
        GUI.Label(new Rect(6, y, innerWidth - 12, 100), "Seed traits may be developed by breeding or biotechnology. Irrigation, shade, fencing and mulch are farming practices; biofertilizers use beneficial microbes. This is a learning simulation, not a real yield prediction.", text);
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

#if UNITY_EDITOR
    // Runs on the temporary, unsaved scene built by ValidateSceneGeneration.
    // Direct method calls, not a browser playtest. Artificial age/health fixtures
    // let CI cover the actual event/irrigation/harvest methods without waiting 8 minutes.
    public void ValidateExhibitionGameplayForCI()
    {
        RequireExhibition(exhibitionResults.Count == 0 && growingCrops.Count == 0, "fixture starts clean");
        // Verify the manual path through actual doorway and both market aisles.
        WalkToExhibitionFarm();
        MoveExhibitionFixture(new Vector3(SouqCenterX + 11.2f, 0f, SouqCenterZ - 7f));
        RequireExhibition(GetObjectiveMarkerTarget(out Vector3 door) && objectiveWaypointLabel == "Souq entrance"
            && Mathf.Abs(door.z - SouqCenterZ) < .01f, "manual route guides to door before crossing wall");
        MoveExhibitionFixture(new Vector3(SouqCenterX, 0f, SouqCenterZ));
        RequireExhibition(GetObjectiveMarkerTarget(out Vector3 seedAisle) && seedAisle.z < SouqCenterZ
            && objectiveWaypointLabel == "Seed selection", "manual route leads toward seeds");
        AddExhibitionItem(FarmItemType.BarleySeeds);
        RequireExhibition(GetObjectiveMarkerTarget(out Vector3 biotechAisle) && biotechAisle.z > SouqCenterZ
            && objectiveWaypointLabel == "Optional protections", "manual route leads toward optional protections");
        manualProtectionChoiceComplete = true;
        RequireExhibition(GetObjectiveMarkerTarget(out Vector3 exit) && Mathf.Abs(exit.z - SouqCenterZ) < .01f
            && objectiveWaypointLabel == "Souq exit", "manual return leads through doorway");
        MoveExhibitionFixture(new Vector3(0f, 0f, 120f));
        RequireExhibition(GetObjectiveMarkerTarget(out Vector3 road) && objectiveWaypointLabel == "Farm road"
            && Mathf.Abs(road.z - 99f) < .01f, "manual return leads along farm road");
        RequireExhibition(exhibitionWorldSigns.Length > 10, "world signs cached");
        RequireExhibition(exhibitionSignMaterial != null && exhibitionSignMaterial.shader.name == "JourneyOfDust/ExhibitionWorldText", "world lettering uses depth-tested shader");
        var initiallyDisabled = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer renderer in farmerRenderers) if (!renderer.enabled) initiallyDisabled.Add(renderer);
        firstPersonView = true;
        UpdateFarmerVisibility();
        firstPersonView = false;
        UpdateFarmerVisibility();
        foreach (Renderer renderer in initiallyDisabled)
            RequireExhibition(!renderer.enabled, "camera switching preserves disabled fallback renderer");
        if (farmer.ImportedModel != null)
            foreach (Renderer renderer in farmerRenderers)
                if (!renderer.transform.IsChildOf(farmer.ImportedModel))
                    RequireExhibition(!renderer.enabled, "only one player representation is rendered");

        foreach (TextMesh sign in exhibitionWorldSigns)
        {
            RequireExhibition(sign.transform.localScale == Vector3.one, "sign has no negative scale: " + sign.name);
            if (sign.name == "Omani souq sign") RequireExhibition(Vector3.Dot(-sign.transform.forward, Vector3.right) > .99f, "Souq sign faces road");
            if (sign.name == "Local growers back sign text") RequireExhibition(Vector3.Dot(-sign.transform.forward, Vector3.forward) > .99f, "rear farm sign faces opposite direction");
        }
        foreach (Collider collider in villageChief.Root.GetComponentsInChildren<Collider>(true))
            RequireExhibition(!collider.enabled, "chief and staff cannot trap player");
        Debug.Log("JOURNEY_GAMEPLAY_CI_PASS: doorway route, seeds, optional protections, farm route, positive sign transforms and non-blocking chief.");
        inventory[System.Array.IndexOf(inventory, FarmItemType.BarleySeeds)] = FarmItemType.None;
        manualProtectionChoiceComplete = false;
        selectedCropIndex = 0; // barley
        selectedSeedIndex = 2; // heat tolerant
        selectedBiotech[0] = selectedBiotech[1] = selectedBiotech[5] = true;
        ApplyExhibitionKit();
        RequireExhibition(exhibitionKitUsed && vehicleMode == VehicleMode.OnFoot && HasCollected(FarmItemType.BarleySeeds)
            && HasCollected(FarmItemType.WateringCan) && ChoseBiotech(0) && ChoseBiotech(1) && ChoseBiotech(5), "kit gives selected items and positions farmer");
        int barleyTray = farmPickups.FindIndex(p => p.Type == FarmItemType.BarleySeeds);
        RequireExhibition(barleyTray >= 0, "barley tray exists");
        Vector3 savedPosition = farmer.Root.position;
        // Check the old source of duplicate supplies: a kit plus the actual Souq pickup.
        MoveExhibitionFixture(farmPickups[barleyTray].Position);
        int beforeSeedCount = CountExhibitionItem(FarmItemType.BarleySeeds);
        CollectPickup(barleyTray);
        RequireExhibition(CountExhibitionItem(FarmItemType.BarleySeeds) == beforeSeedCount, "kit plus tray cannot duplicate seed");
        MoveExhibitionFixture(new Vector3(SouqCenterX + 10f, 0f, SouqCenterZ - 8f));
        RequireExhibition(!IsNearSouq(), "outside wall does not count as Souq entry");
        MoveExhibitionFixture(new Vector3(SouqCenterX + 6.5f, 0f, SouqCenterZ));
        RequireExhibition(IsNearSouq(), "inside doorway counts as Souq entry");
        MoveExhibitionFixture(savedPosition);
        // Normal player planting consumes exactly one selected packet.
        RequireExhibition(PlantCropAt(new Vector3(24f, 0f, 99f), FarmItemType.BarleySeeds, true), "valid plot plants one seed");
        RequireExhibition(growingCrops.Count == 1 && !HasCollected(FarmItemType.BarleySeeds), "one planted crop, seed consumed");
        GrowingCrop crop = growingCrops[0];
        RequireExhibition(crop.SeedTrait == 2, "selected trait stored on the crop");
        RequireExhibition(!PlantCropAt(crop.Position, FarmItemType.BarleySeeds, false), "duplicate plot rejected");
        RequireExhibition(!PlantCropAt(new Vector3(0f, 0f, 0f), FarmItemType.BarleySeeds, false), "outside plot rejected");
        RequireExhibition(!HarvestCrop(crop), "immature crop cannot be harvested");
        crop.PlantedAt = Time.realtimeSinceStartup - 100f;
        float waterBefore = waterLitres;
        TryIrrigateCrop(crop, 0.01f, false);
        RequireExhibition(!exhibitionManualWater, "automatic irrigation is not manual watering");
        crop.NextWaterChargeAt = 0f;
        RequireExhibition(TryIrrigateCrop(crop, 0.10f, true) && waterLitres < waterBefore && crop.Growth > 0f, "manual water changes crop and tank");
        float charged = waterLitres;
        TryIrrigateCrop(crop, 0.10f, true);
        RequireExhibition(Mathf.Approximately(waterLitres, charged), "continuous watering does not charge twice in cooldown");
        float preEventCap = GetCropGrowthCap(crop);
        RequireExhibition(preEventCap < 1f, "cannot mature before all event windows");

        for (int i = 0; i < ExhibitionEvents.Length; i++)
        {
            StartWeatherEvent(ExhibitionEvents[i], i + 1);
            float before = ExhibitionAverageHealth();
            if (ExhibitionEvents[i] == WeatherEvent.PumpBroke)
            {
                RequireExhibition(!TryIrrigateCrop(crop, 0.10f, true), "broken pump prevents irrigation");
                RepairPump();
                RequireExhibition(pumpRepaired && !pumpBroken && activeEvent == WeatherEvent.PumpBroke, "repair restores pump without skipping event");
            }
            for (int tick = 0; tick < 48; tick++) { exhibitionObservedSeconds += 0.5f; UpdateActiveEvent(0.5f); }
            if (ExhibitionEvents[i] == WeatherEvent.Goat) RequireExhibition(eventGoatBitten && Mathf.Approximately(before, ExhibitionAverageHealth()), "fence blocks goat damage");
            if (ExhibitionEvents[i] == WeatherEvent.Rain || ExhibitionEvents[i] == WeatherEvent.MorningDew)
            {
                RequireExhibition(ExhibitionAverageHealth() >= before, "positive weather does not harm crop");
                RequireExhibition(ExhibitionAverageHealth() - before <= 12.01f, "weather recovery is bounded");
                RequireExhibition(crop.Health <= 100f - crop.PermanentDamage + 0.01f, "permanent damage cannot heal");
            }
            EndWeatherEvent();
            RequireExhibition(exhibitionCompletedEvents == i + 1 && exhibitionResults[i].Event == ExhibitionEvents[i] && !exhibitionResults[i].Missed, "each event recorded once");
            RequireExhibition(growingCrops.Count == 1, "protected fixture survives this event");
        }
        GrowCrop(crop, 1f);
        RequireExhibition(crop.Growth >= 1f && HarvestCrop(crop), "completed events allow mature harvest");
        RequireExhibition(playerWon && CountExhibitionItem(FarmItemType.BarleyCrop) == 1 && !HarvestCrop(crop), "harvest exactly once");
        Debug.Log("JOURNEY_GAMEPLAY_CI_PASS: kit, Souq boundary, safe planting, water, eight events, pump repair, goat protection and harvest.");

        // Full world reset exercises the same entry point used by desktop restart.
        BuildScene();
        RequireExhibition(exhibitionResults.Count == 0 && exhibitionCompletedEvents == 0 && !playerWon
            && growingCrops.Count == 0 && !HasCollected(FarmItemType.WateringCan) && activeEvent == WeatherEvent.None, "restart clears prior session");
        WalkToExhibitionFarm();
        AddExhibitionItem(FarmItemType.WateringCan);
        AddExhibitionItem(FarmItemType.TomatoSeeds);
        selectedInventorySlot = System.Array.IndexOf(inventory, FarmItemType.TomatoSeeds);
        RequireExhibition(PlantCropAt(new Vector3(24f, 0f, 99f), FarmItemType.TomatoSeeds, true), "second session plant");
        // Deliberately weakened crop: a deterministic, actual loss fixture, not a forecast.
        growingCrops[0].Health = 1f;
        StartWeatherEvent(ExhibitionEvents[0], 1);
        exhibitionObservedSeconds = 24f;
        UpdateActiveEvent(0.5f);
        RequireExhibition(growingCrops.Count == 0 && exhibitionCropLosses == 1 && !gameplayEnded, "loss does not end session");
        EndWeatherEvent();
        RequireExhibition(exhibitionResults[0].Losses == 1, "original loss retained");
        for (int i = 1; i < ExhibitionEvents.Length; i++)
        {
            if (growingCrops.Count == 0) PrepareDemonstrationCrop();
            RequireExhibition(growingCrops.Count > 0, "assisted crop exists for next event");
            StartWeatherEvent(ExhibitionEvents[i], i + 1);
            for (int tick = 0; tick < 48; tick++) { exhibitionObservedSeconds += 0.5f; UpdateActiveEvent(0.5f); }
            EndWeatherEvent();
        }
        RequireExhibition(exhibitionAssisted && exhibitionResults.Count == 8 && exhibitionCropLosses >= 1 && !playerWon, "loss path records all eight; does not invent harvest");
        Debug.Log("JOURNEY_GAMEPLAY_CI_PASS: world reset, loss, assisted recovery, full event sequence and no false success.");
    }

    private int CountExhibitionItem(FarmItemType item)
    {
        int count = 0;
        foreach (FarmItemType candidate in inventory) if (candidate == item) count++;
        return count;
    }

    private void MoveExhibitionFixture(Vector3 position)
    {
        farmerController.enabled = false;
        farmer.Root.position = position;
        farmerController.enabled = true;
    }

    private static void RequireExhibition(bool condition, string label)
    {
        if (!condition) throw new System.InvalidOperationException("Exhibition gameplay CI failed: " + label);
    }
#endif

}
