using System.Collections.Generic;
using System.Reflection;
using PS1HorrorPrototype;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PS1HorrorPrototype.EditorTools
{
    public static class PS1HorrorPrototypeBuilder
    {
        private const string RootPath = "Assets/PS1HorrorPrototype";
        private const string MaterialPath = RootPath + "/Materials";
        private const string PrefabPath = RootPath + "/Prefabs";
        private const string TexturePath = RootPath + "/Textures";
        private const string ScenePath = RootPath + "/Scenes/PS1HorrorPrototype.unity";
        private const int StageCount = 3;

        private enum PixelPattern
        {
            Flat,
            Grass,
            DarkGrass,
            Dirt,
            Metal,
            Wood,
            Leaves,
            Lamp,
            Black
        }

        [MenuItem("Tools/PS1 Horror Prototype/Build Prototype Scene")]
        public static void BuildPrototypeScene()
        {
            EnsureFolders();

            Material groundMat = CreateMaterial("MAT_PS1_Ground", new Color(0.58f, 0.72f, 0.38f), PixelPattern.Grass, new Vector2(18f, 18f));
            Material grassAccentMat = CreateMaterial("MAT_PS1_GrassAccent", new Color(0.42f, 0.62f, 0.28f), PixelPattern.DarkGrass, new Vector2(6f, 5f));
            Material dirtMat = CreateMaterial("MAT_PS1_Dirt", new Color(0.72f, 0.56f, 0.36f), PixelPattern.Dirt, new Vector2(7f, 6f));
            Material woodchipMat = CreateMaterial("MAT_PS1_Woodchips", new Color(0.84f, 0.68f, 0.45f), PixelPattern.Dirt, new Vector2(14f, 12f));
            Material greenPlasticMat = CreateMaterial("MAT_PS1_GreenPlastic", new Color(0.06f, 0.56f, 0.04f), PixelPattern.DarkGrass, new Vector2(3f, 3f));
            Material redPlasticMat = CreateMaterial("MAT_PS1_RedTubeSlide", new Color(0.78f, 0.22f, 0.15f), PixelPattern.Metal, new Vector2(3f, 2f));
            Material metalMat = CreateMaterial("MAT_PS1_DullMetal", new Color(0.78f, 0.78f, 0.68f), PixelPattern.Metal, new Vector2(3f, 3f));
            Material darkMat = CreateMaterial("MAT_PS1_AlmostBlack", new Color(0.015f, 0.015f, 0.017f), PixelPattern.Black, Vector2.one);
            Material woodMat = CreateMaterial("MAT_PS1_DeadWood", new Color(0.42f, 0.27f, 0.15f), PixelPattern.Wood, new Vector2(4f, 3f));
            Material treeMat = CreateMaterial("MAT_PS1_TreeGreen", new Color(0.32f, 0.50f, 0.31f), PixelPattern.Leaves, new Vector2(4f, 4f));
            Material lampMat = CreateMaterial("MAT_PS1_LampGlass", new Color(0.90f, 0.78f, 0.43f), PixelPattern.Lamp, new Vector2(2f, 2f));
            Material flashlightGlowMat = CreateUnlitMaterial("MAT_PS1_FlashlightGlow", new Color(0.12f, 0.62f, 1.0f));
            Material compositeMat = CreateCompositeMaterial();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.70f, 0.84f, 1.00f);
            RenderSettings.fogDensity = 0.0045f;
            RenderSettings.ambientLight = new Color(0.92f, 0.95f, 0.86f);

            GameObject environmentRoot = new GameObject("Prototype Environment");
            GameObject stageRoot = new GameObject("Stage System");
            GameObject audioRoot = new GameObject("Audio");
            Light moonLight = BuildMoonLight();

            CreatePrimitive("Grass Perimeter", PrimitiveType.Cube, new Vector3(0f, -0.12f, 0f), Quaternion.identity, new Vector3(58f, 0.12f, 58f), groundMat, environmentRoot.transform);
            CreatePrimitive("Woodchip Play Area", PrimitiveType.Cube, new Vector3(0f, -0.04f, -0.5f), Quaternion.identity, new Vector3(31f, 0.10f, 25f), woodchipMat, environmentRoot.transform);
            BuildGroundDetails(environmentRoot.transform, dirtMat, grassAccentMat);
            BuildBoundaryFence(environmentRoot.transform, woodMat);
            GameObject exitRoot = BuildExit(environmentRoot.transform, metalMat);
            GameObject exitFogWall = CreatePrimitive("Exit Fog Wall", PrimitiveType.Cube, new Vector3(0f, 1.8f, 15.8f), Quaternion.identity, new Vector3(6.8f, 3.4f, 0.28f), darkMat, environmentRoot.transform);
            exitFogWall.SetActive(false);

            GameObject slideRoot = BuildSlide(environmentRoot.transform, woodMat, greenPlasticMat, redPlasticMat, darkMat, out Transform[] slidePath, out Transform slideExitPoint, out Renderer slideUnderside);
            GameObject bench = BuildBench(environmentRoot.transform, woodMat);
            List<GameObject> trees = BuildTrees(environmentRoot.transform, woodMat, treeMat);
            GameObject swingRoot = BuildSwing(environmentRoot.transform, metalMat, woodMat, out Transform swingSeat);
            List<Light> lamps = BuildLamps(environmentRoot.transform, metalMat, lampMat);
            BuildBushes(environmentRoot.transform, treeMat);
            BuildBackgroundTreeLine(environmentRoot.transform, woodMat, treeMat);
            lamps.Insert(0, moonLight);
            GameObject silhouette = CreatePrimitive("Far Almost-Silhouette", PrimitiveType.Cube, new Vector3(-8.2f, 1.05f, 13.2f), Quaternion.identity, new Vector3(0.45f, 2.1f, 0.24f), darkMat, environmentRoot.transform);
            silhouette.SetActive(false);

            GameObject passageRoot = BuildPassage(environmentRoot.transform, darkMat, out BoxCollider endingTrigger);
            passageRoot.SetActive(false);

            GameObject player = BuildPlayer(compositeMat, out Camera playerCamera, out Text promptText, out Image fadeImage, out Text endingText, out FlashlightPickupModal flashlightModal, out FlashlightController playerFlashlight);
            player.transform.position = new Vector3(0f, 1.05f, -8.2f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            GameObject flashlightPickup = BuildFlashlightPickup(environmentRoot.transform, metalMat, flashlightGlowMat, playerFlashlight, flashlightModal);

            HorrorStageManager stageManager = stageRoot.AddComponent<HorrorStageManager>();
            LightingStageController lighting = stageRoot.AddComponent<LightingStageController>();
            FogStageController fog = stageRoot.AddComponent<FogStageController>();
            AmbientAudioManager audio = stageRoot.AddComponent<AmbientAudioManager>();
            EnvironmentShiftManager shifts = stageRoot.AddComponent<EnvironmentShiftManager>();
            SlideAudioStageController slideAudio = stageRoot.AddComponent<SlideAudioStageController>();
            ObjectActivationStageEvent activation = stageRoot.AddComponent<ObjectActivationStageEvent>();
            SwingStageController swing = stageRoot.AddComponent<SwingStageController>();
            PassageStageController passage = stageRoot.AddComponent<PassageStageController>();
            RetroMaterialController retroMaterials = stageRoot.AddComponent<RetroMaterialController>();

            BuildAudioSources(audioRoot.transform, out AudioSource wind, out AudioSource hum, out AudioSource laugh, out AudioSource footsteps, out AudioSource slideSource);

            SlideController slideController = slideRoot.AddComponent<SlideController>();
            SetField(slideController, "stageManager", stageManager);
            SetField(slideController, "slidePath", slidePath);
            SetField(slideController, "slideExitPoint", slideExitPoint);
            SetField(slideController, "slideAudioSource", slideSource);
            SetField(slideController, "slideDuration", 4.8f);
            SetField(slideController, "stageAdvanceProgress", 0.48f);
            SetField(slideController, "pathSamplesPerSegment", 22);

            InteractionPrompt prompt = player.GetComponent<InteractionPrompt>();
            SetField(prompt, "viewCamera", playerCamera);
            SetField(prompt, "promptLabel", promptText);
            SetField(playerCamera.GetComponent<CameraNoiseController>(), "stageManager", stageManager);

            EndingTunnelController ending = endingTrigger.gameObject.AddComponent<EndingTunnelController>();
            SetField(ending, "stageManager", stageManager);
            SetField(ending, "audioSource", footsteps);
            SetField(ending, "fadeImage", fadeImage);
            SetField(ending, "endingText", endingText);

            ConfigureLighting(lighting, lamps);
            ConfigureFog(fog, playerCamera);
            ConfigureAudio(audio, wind, hum, laugh, footsteps);
            ConfigureShifts(shifts, bench.transform, trees, exitRoot.transform);
            ConfigureSlideAudio(slideAudio, slideController);
            ConfigureActivation(activation, silhouette, exitFogWall, flashlightPickup);
            ConfigureSwing(swing, swingSeat);
            ConfigurePassage(passage, passageRoot, slideUnderside);
            ConfigureRetroMaterials(retroMaterials, new List<Material> { groundMat, grassAccentMat, dirtMat, woodchipMat, greenPlasticMat, redPlasticMat, metalMat, darkMat, woodMat, treeMat, lampMat });
            ConfigureStages(stageManager, lighting, fog, audio, shifts, slideAudio, activation, swing, passage, retroMaterials);

            SavePrefab(player, PrefabPath + "/PF_Player_FirstPerson.prefab");
            SavePrefab(slideRoot, PrefabPath + "/PF_Playground_Slide.prefab");
            SavePrefab(bench, PrefabPath + "/PF_Bench.prefab");
            SavePrefab(swingRoot, PrefabPath + "/PF_Swing.prefab");
            SavePrefab(passageRoot, PrefabPath + "/PF_DarkPassage.prefab");
            SavePrefab(exitRoot, PrefabPath + "/PF_ExitGate.prefab");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"PS1 horror prototype scene built: {ScenePath}");
        }

        private static GameObject BuildPlayer(Material compositeMat, out Camera camera, out Text prompt, out Image fade, out Text endingText, out FlashlightPickupModal flashlightModal, out FlashlightController flashlightController)
        {
            GameObject player = new GameObject("Player");
            CharacterController characterController = player.AddComponent<CharacterController>();
            characterController.height = 1.75f;
            characterController.radius = 0.28f;
            characterController.center = new Vector3(0f, 0.875f, 0f);
            characterController.slopeLimit = 72f;
            characterController.stepOffset = 0.35f;

            FirstPersonController controller = player.AddComponent<FirstPersonController>();
            player.AddComponent<InteractionPrompt>();

            GameObject cameraObject = new GameObject("PS1 Camera");
            cameraObject.transform.SetParent(player.transform);
            cameraObject.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.03f;
            camera.farClipPlane = 82f;
            camera.fieldOfView = 62f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.70f, 0.84f, 1.00f);
            cameraObject.AddComponent<AudioListener>();
            Light flashlight = cameraObject.AddComponent<Light>();
            flashlight.enabled = false;
            flashlight.type = LightType.Spot;
            flashlight.range = 23f;
            flashlight.spotAngle = 56f;
            flashlight.innerSpotAngle = 56f;
            flashlight.intensity = 0f;
            flashlight.color = new Color(0.62f, 0.76f, 0.52f);
            flashlightController = cameraObject.AddComponent<FlashlightController>();
            SetField(flashlightController, "spotLight", flashlight);
            SetField(flashlightController, "flashlightEnabled", false);
            SetField(flashlightController, "range", 23f);
            SetField(flashlightController, "coneAngle", 56f);
            SetField(flashlightController, "coreAngle", 22f);
            SetField(flashlightController, "intensity", 0.08f);
            SetField(flashlightController, "spillIntensity", 0.16f);
            SetField(flashlightController, "distanceFalloff", 0.7f);
            SetField(flashlightController, "edgeSoftness", 1.15f);
            SetField(flashlightController, "color", new Color(0.62f, 0.76f, 0.52f));

            RetroRenderController retro = cameraObject.AddComponent<RetroRenderController>();
            SetField(retro, "compositeMaterial", compositeMat);
            SetField(retro, "ditheringStrength", 0.02f);
            SetField(retro, "scanlineStrength", 0.005f);
            SetField(retro, "colorSteps", 32);
            cameraObject.AddComponent<CameraNoiseController>();

            SetField(controller, "viewCamera", camera);

            GameObject ui = new GameObject("Prototype UI");
            Canvas canvas = ui.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            CanvasScaler scaler = ui.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            ui.AddComponent<GraphicRaycaster>();
            GameObject eventSystemObject = new GameObject("Prototype UI EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();

            prompt = CreateText("Interaction Prompt", ui.transform, new Vector2(0.5f, 0.16f), new Vector2(0f, 0f), "E - 상호작용", 24, TextAnchor.MiddleCenter);
            prompt.enabled = false;

            GameObject fadeObject = new GameObject("Fade To Black");
            fadeObject.transform.SetParent(ui.transform, false);
            fade = fadeObject.AddComponent<Image>();
            fade.color = new Color(0f, 0f, 0f, 0f);
            RectTransform fadeRect = fade.rectTransform;
            fadeRect.anchorMin = Vector2.zero;
            fadeRect.anchorMax = Vector2.one;
            fadeRect.offsetMin = Vector2.zero;
            fadeRect.offsetMax = Vector2.zero;

            endingText = CreateText("Ending Text", ui.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), "", 34, TextAnchor.MiddleCenter);
            endingText.enabled = false;
            flashlightModal = BuildFlashlightModal(ui.transform);

            return player;
        }

        private static FlashlightPickupModal BuildFlashlightModal(Transform uiRoot)
        {
            GameObject controllerObject = new GameObject("Flashlight Pickup Modal Controller");
            controllerObject.transform.SetParent(uiRoot, false);

            GameObject modalObject = new GameObject("Flashlight Pickup Modal Panel");
            modalObject.transform.SetParent(controllerObject.transform, false);
            Image backdrop = modalObject.AddComponent<Image>();
            backdrop.color = new Color(0f, 0f, 0f, 0.92f);
            RectTransform backdropRect = backdrop.rectTransform;
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            Text body = CreateText("Flashlight Body Text", modalObject.transform, new Vector2(0.18f, 0.66f), Vector2.zero, "A lost flashlight, luckily it still has some battery left.", 30, TextAnchor.MiddleLeft);
            body.rectTransform.sizeDelta = new Vector2(560f, 150f);
            body.color = new Color(0.86f, 0.88f, 0.82f);

            Text itemName = CreateText("Flashlight Item Name", modalObject.transform, new Vector2(0.77f, 0.20f), Vector2.zero, "Flashlight", 44, TextAnchor.MiddleCenter);
            itemName.rectTransform.sizeDelta = new Vector2(360f, 70f);
            itemName.color = Color.white;

            GameObject closeObject = new GameObject("Flashlight Close Button");
            closeObject.transform.SetParent(modalObject.transform, false);
            Image closeImage = closeObject.AddComponent<Image>();
            closeImage.color = new Color(0f, 0f, 0f, 0.08f);
            Button closeButton = closeObject.AddComponent<Button>();
            RectTransform closeRect = closeImage.rectTransform;
            closeRect.anchorMin = new Vector2(0.77f, 0.10f);
            closeRect.anchorMax = new Vector2(0.77f, 0.10f);
            closeRect.anchoredPosition = Vector2.zero;
            closeRect.sizeDelta = new Vector2(240f, 64f);

            Text closeText = CreateText("Close Label", closeObject.transform, new Vector2(0.5f, 0.5f), Vector2.zero, "Close", 36, TextAnchor.MiddleCenter);
            closeText.rectTransform.sizeDelta = new Vector2(240f, 64f);
            closeText.color = Color.white;

            BuildFlashlightUiIllustration(modalObject.transform);

            FlashlightPickupModal modal = controllerObject.AddComponent<FlashlightPickupModal>();
            SetField(modal, "panelRoot", modalObject);
            SetField(modal, "bodyLabel", body);
            SetField(modal, "itemNameLabel", itemName);
            SetField(modal, "closeLabel", closeText);
            SetField(modal, "closeButton", closeButton);
            SetField(modal, "bodyText", "A lost flashlight, luckily it still has some battery left.");
            SetField(modal, "itemName", "Flashlight");
            SetField(modal, "closeText", "Close");
            modalObject.SetActive(false);
            return modal;
        }

        private static void BuildFlashlightUiIllustration(Transform modalRoot)
        {
            GameObject body = new GameObject("Flashlight UI Body");
            body.transform.SetParent(modalRoot, false);
            Image bodyImage = body.AddComponent<Image>();
            bodyImage.color = new Color(0.18f, 0.20f, 0.20f, 0.94f);
            RectTransform bodyRect = bodyImage.rectTransform;
            bodyRect.anchorMin = new Vector2(0.68f, 0.45f);
            bodyRect.anchorMax = new Vector2(0.68f, 0.45f);
            bodyRect.anchoredPosition = Vector2.zero;
            bodyRect.sizeDelta = new Vector2(430f, 74f);
            bodyRect.localRotation = Quaternion.Euler(0f, 0f, -24f);

            GameObject head = new GameObject("Flashlight UI Head");
            head.transform.SetParent(modalRoot, false);
            Image headImage = head.AddComponent<Image>();
            headImage.color = new Color(0.32f, 0.34f, 0.34f, 0.96f);
            RectTransform headRect = headImage.rectTransform;
            headRect.anchorMin = new Vector2(0.56f, 0.55f);
            headRect.anchorMax = new Vector2(0.56f, 0.55f);
            headRect.anchoredPosition = Vector2.zero;
            headRect.sizeDelta = new Vector2(112f, 112f);
            headRect.localRotation = Quaternion.Euler(0f, 0f, -24f);
        }

        private static GameObject BuildFlashlightPickup(Transform parent, Material metalMat, Material glowMat, FlashlightController playerFlashlight, FlashlightPickupModal modal)
        {
            GameObject root = new GameObject("Dropped Flashlight Pickup");
            root.transform.SetParent(parent);
            root.transform.localPosition = new Vector3(-1.65f, 0.16f, -5.65f);
            root.transform.localRotation = Quaternion.Euler(0f, -28f, 86f);

            GameObject visibleRoot = new GameObject("Dropped Flashlight Visible");
            visibleRoot.transform.SetParent(root.transform, false);

            CreatePrimitive("Flashlight Body", PrimitiveType.Cylinder, Vector3.zero, Quaternion.identity, new Vector3(0.18f, 0.62f, 0.18f), metalMat, visibleRoot.transform);
            CreatePrimitive("Flashlight Head", PrimitiveType.Cylinder, new Vector3(0f, 0.62f, 0f), Quaternion.identity, new Vector3(0.27f, 0.18f, 0.27f), metalMat, visibleRoot.transform);
            CreatePrimitive("Flashlight Lens", PrimitiveType.Cylinder, new Vector3(0f, 0.82f, 0f), Quaternion.identity, new Vector3(0.21f, 0.035f, 0.21f), glowMat, visibleRoot.transform);

            Light glow = root.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(0.44f, 0.74f, 1.0f);
            glow.intensity = 0.65f;
            glow.range = 2.2f;

            SphereCollider trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 1.15f;

            FlashlightPickup pickup = root.AddComponent<FlashlightPickup>();
            SetField(pickup, "playerFlashlight", playerFlashlight);
            SetField(pickup, "pickupModal", modal);
            SetField(pickup, "visibleRoot", visibleRoot);
            SetField(pickup, "pickupOnProximity", true);
            root.SetActive(false);
            return root;
        }

        private static GameObject BuildSlide(Transform parent, Material woodMat, Material greenMat, Material redMat, Material darkMat, out Transform[] path, out Transform exitPoint, out Renderer undersideRenderer)
        {
            GameObject root = new GameObject("Slide");
            root.transform.SetParent(parent);

            CreatePrimitive("Green Upper Platform", PrimitiveType.Cube, new Vector3(0f, 2.56f, 0.75f), Quaternion.identity, new Vector3(2.35f, 0.18f, 4.0f), greenMat, root.transform);

            GameObject ramp = CreatePrimitive("Green Entry Ramp", PrimitiveType.Cube, new Vector3(0f, 1.42f, -3.05f), Quaternion.Euler(-38f, 0f, 0f), new Vector3(2.45f, 0.16f, 4.7f), greenMat, root.transform);
            undersideRenderer = ramp.GetComponent<Renderer>();

            CreatePrimitive("Ramp Left Green Lip", PrimitiveType.Cube, new Vector3(-1.36f, 1.54f, -3.05f), Quaternion.Euler(-38f, 0f, 0f), new Vector3(0.13f, 0.28f, 4.7f), greenMat, root.transform);
            CreatePrimitive("Ramp Right Green Lip", PrimitiveType.Cube, new Vector3(1.36f, 1.54f, -3.05f), Quaternion.Euler(-38f, 0f, 0f), new Vector3(0.13f, 0.28f, 4.7f), greenMat, root.transform);

            CreatePrimitive("Platform Grid Dark A", PrimitiveType.Cube, new Vector3(0f, 2.665f, 1.0f), Quaternion.identity, new Vector3(1.4f, 0.035f, 0.08f), darkMat, root.transform);
            for (int i = 0; i < 7; i++)
            {
                CreatePrimitive($"Platform Grid Slot {i + 1}", PrimitiveType.Cube, new Vector3(-0.62f + i * 0.2f, 2.68f, 1.0f), Quaternion.identity, new Vector3(0.07f, 0.035f, 2.45f), darkMat, root.transform);
            }

            Vector3[] postPositions =
            {
                new Vector3(-1.48f, 0f, -0.45f), new Vector3(1.48f, 0f, -0.45f),
                new Vector3(-1.48f, 0f, 0.65f), new Vector3(1.48f, 0f, 0.65f),
                new Vector3(-1.48f, 0f, 1.75f), new Vector3(1.48f, 0f, 1.75f),
                new Vector3(-1.48f, 0f, 2.65f), new Vector3(1.48f, 0f, 2.65f)
            };

            for (int i = 0; i < postPositions.Length; i++)
            {
                CreatePrimitive($"Grounded Wood Post {i + 1}", PrimitiveType.Cylinder, postPositions[i] + new Vector3(0f, 1.75f, 0f), Quaternion.identity, new Vector3(0.18f, 1.75f, 0.18f), woodMat, root.transform);
            }

            CreatePrimitive("Grounded Ramp Support Left A", PrimitiveType.Cylinder, new Vector3(-1.08f, 0.78f, -4.25f), Quaternion.identity, new Vector3(0.14f, 0.78f, 0.14f), woodMat, root.transform);
            CreatePrimitive("Grounded Ramp Support Right A", PrimitiveType.Cylinder, new Vector3(1.08f, 0.78f, -4.25f), Quaternion.identity, new Vector3(0.14f, 0.78f, 0.14f), woodMat, root.transform);
            CreatePrimitive("Grounded Ramp Support Left B", PrimitiveType.Cylinder, new Vector3(-1.08f, 1.28f, -2.65f), Quaternion.identity, new Vector3(0.14f, 1.28f, 0.14f), woodMat, root.transform);
            CreatePrimitive("Grounded Ramp Support Right B", PrimitiveType.Cylinder, new Vector3(1.08f, 1.28f, -2.65f), Quaternion.identity, new Vector3(0.14f, 1.28f, 0.14f), woodMat, root.transform);

            CreateCylinderBetween("Ramp Left Handrail", new Vector3(-1.58f, 1.04f, -5.05f), new Vector3(-1.58f, 3.15f, -0.78f), 0.07f, woodMat, root.transform);
            CreateCylinderBetween("Ramp Right Handrail", new Vector3(1.58f, 1.04f, -5.05f), new Vector3(1.58f, 3.15f, -0.78f), 0.07f, woodMat, root.transform);
            CreateCylinderBetween("Left Platform Top Rail", new Vector3(-1.48f, 3.35f, -0.45f), new Vector3(-1.48f, 3.35f, 2.65f), 0.08f, woodMat, root.transform);
            CreateCylinderBetween("Right Platform Top Rail", new Vector3(1.48f, 3.35f, -0.45f), new Vector3(1.48f, 3.35f, 2.65f), 0.08f, woodMat, root.transform);

            for (int i = 0; i < 8; i++)
            {
                float z = -0.12f + i * 0.38f;
                CreatePrimitive($"Left Platform Rail Slat {i + 1}", PrimitiveType.Cylinder, new Vector3(-1.48f, 2.90f, z), Quaternion.identity, new Vector3(0.08f, 0.55f, 0.08f), woodMat, root.transform);
                CreatePrimitive($"Right Platform Rail Slat {i + 1}", PrimitiveType.Cylinder, new Vector3(1.48f, 2.90f, z), Quaternion.identity, new Vector3(0.08f, 0.55f, 0.08f), woodMat, root.transform);
            }

            Vector3 tubeEntry = new Vector3(0f, 3.95f, 2.38f);
            Vector3 tubeBendA = new Vector3(0.12f, 3.82f, 3.18f);
            Vector3 tubeBendB = new Vector3(1.25f, 3.36f, 3.88f);
            Vector3 tubeBendC = new Vector3(2.15f, 2.86f, 5.18f);
            Vector3 tubeBendD = new Vector3(0.92f, 2.38f, 6.48f);
            Vector3 tubeBendE = new Vector3(-0.92f, 1.92f, 6.05f);
            Vector3 tubeBendF = new Vector3(-1.82f, 1.38f, 4.62f);
            Vector3 tubeBendG = new Vector3(-0.72f, 1.03f, 3.36f);
            Vector3 tubeExit = new Vector3(0.90f, 0.84f, 3.72f);
            Vector3[] tubePath = { tubeEntry, tubeBendA, tubeBendB, tubeBendC, tubeBendD, tubeBendE, tubeBendF, tubeBendG, tubeExit };
            const float tubeOuterRadius = 0.82f;
            const float tubeInnerRadius = 0.64f;

            CreateTubeBetween("Red Tube Mouth Rim", tubeEntry + new Vector3(0f, 0.02f, -0.18f), tubeEntry + new Vector3(0f, -0.02f, 0.22f), tubeOuterRadius + 0.12f, tubeInnerRadius, redMat, root.transform);
            CreateTubeAlongPath("Red Tube Continuous Body", CreateSmoothPath(tubePath, 8), tubeOuterRadius, tubeInnerRadius, redMat, root.transform);

            GameObject interactZone = CreatePrimitive("Slide Entry Trigger", PrimitiveType.Cube, new Vector3(0f, 3.12f, 2.12f), Quaternion.identity, new Vector3(1.35f, 1.10f, 0.82f), darkMat, root.transform);
            interactZone.GetComponent<Renderer>().enabled = false;
            interactZone.GetComponent<Collider>().isTrigger = true;
            interactZone.AddComponent<SlideEntryTrigger>();

            string[] pathNames =
            {
                "Slide Camera Path 0 Tube Entry",
                "Slide Camera Path 1 Mouth Curve",
                "Slide Camera Path 2 Right Curl",
                "Slide Camera Path 3 Far Blind Bend",
                "Slide Camera Path 4 Hidden Switchback",
                "Slide Camera Path 5 Left Return",
                "Slide Camera Path 6 Low Reverse Bend",
                "Slide Camera Path 7 Exit Turn",
                "Slide Camera Path 8 Exit"
            };
            path = new Transform[tubePath.Length];

            for (int i = 0; i < tubePath.Length; i++)
            {
                path[i] = CreateMarker(pathNames[i], root.transform, tubePath[i]);
            }

            exitPoint = CreateMarker("Slide Exit Stand Point", root.transform, new Vector3(1.18f, 0.06f, 4.02f));
            return root;
        }

        private static void BuildGroundDetails(Transform parent, Material dirtMat, Material grassAccentMat)
        {
            GameObject root = new GameObject("Grass And Dirt Layout");
            root.transform.SetParent(parent);

            CreatePrimitive("Main Dirt Walkway", PrimitiveType.Cube, new Vector3(0f, 0.02f, -3.0f), Quaternion.Euler(0f, 2f, 0f), new Vector3(3.9f, 0.04f, 12.5f), dirtMat, root.transform);
            CreatePrimitive("Slide Worn Dirt", PrimitiveType.Cube, new Vector3(0f, 0.04f, -1.7f), Quaternion.Euler(0f, -8f, 0f), new Vector3(6.0f, 0.04f, 4.2f), dirtMat, root.transform);
            CreatePrimitive("Swing Dirt Patch", PrimitiveType.Cube, new Vector3(-8.6f, 0.04f, 3.9f), Quaternion.Euler(0f, 7f, 0f), new Vector3(4.8f, 0.04f, 3.7f), dirtMat, root.transform);
            CreatePrimitive("Bench Dirt Patch", PrimitiveType.Cube, new Vector3(5.6f, 0.04f, 3.3f), Quaternion.Euler(0f, -18f, 0f), new Vector3(3.6f, 0.04f, 2.25f), dirtMat, root.transform);
            CreatePrimitive("Exit Dirt Path", PrimitiveType.Cube, new Vector3(0f, 0.05f, 10.2f), Quaternion.Euler(0f, -1f, 0f), new Vector3(3.2f, 0.04f, 7.2f), dirtMat, root.transform);

            Vector3[] grassClumps =
            {
                new Vector3(-7.8f, 0.06f, -7.6f), new Vector3(-3.2f, 0.06f, -8.4f),
                new Vector3(4.8f, 0.06f, -8.2f), new Vector3(8.4f, 0.06f, -5.2f),
                new Vector3(-8.6f, 0.06f, 0.4f), new Vector3(8.3f, 0.06f, 1.0f),
                new Vector3(-6.7f, 0.06f, 8.2f), new Vector3(6.5f, 0.06f, 8.8f),
                new Vector3(-1.4f, 0.06f, 10.7f), new Vector3(2.4f, 0.06f, 10.1f)
            };

            for (int i = 0; i < grassClumps.Length; i++)
            {
                float width = 1.15f + (i % 3) * 0.35f;
                float depth = 0.7f + (i % 4) * 0.22f;
                CreatePrimitive($"Darker Grass Patch {i + 1}", PrimitiveType.Cube, grassClumps[i], Quaternion.Euler(0f, i * 23f, 0f), new Vector3(width, 0.035f, depth), grassAccentMat, root.transform);
            }
        }

        private static void BuildBoundaryFence(Transform parent, Material woodMat)
        {
            GameObject root = new GameObject("Low Poly Park Fence");
            root.transform.SetParent(parent);

            for (int i = 0; i < 13; i++)
            {
                float x = -15f + i * 2.5f;
                BuildFencePost(root.transform, woodMat, new Vector3(x, 0f, -15.5f));
                BuildFencePost(root.transform, woodMat, new Vector3(x, 0f, 15.5f));

                if (i < 12)
                {
                    CreatePrimitive($"Back Rail {i + 1}", PrimitiveType.Cube, new Vector3(x + 1.25f, 0.85f, -15.5f), Quaternion.identity, new Vector3(2.2f, 0.14f, 0.12f), woodMat, root.transform);
                    CreatePrimitive($"Back Lower Rail {i + 1}", PrimitiveType.Cube, new Vector3(x + 1.25f, 0.42f, -15.5f), Quaternion.identity, new Vector3(2.2f, 0.11f, 0.10f), woodMat, root.transform);
                    CreatePrimitive($"Front Rail {i + 1}", PrimitiveType.Cube, new Vector3(x + 1.25f, 0.85f, 15.5f), Quaternion.identity, new Vector3(2.2f, 0.14f, 0.12f), woodMat, root.transform);
                    CreatePrimitive($"Front Lower Rail {i + 1}", PrimitiveType.Cube, new Vector3(x + 1.25f, 0.42f, 15.5f), Quaternion.identity, new Vector3(2.2f, 0.11f, 0.10f), woodMat, root.transform);
                }
            }

            for (int i = 0; i < 11; i++)
            {
                float z = -12.8f + i * 2.55f;
                BuildFencePost(root.transform, woodMat, new Vector3(-15.5f, 0f, z));
                BuildFencePost(root.transform, woodMat, new Vector3(15.5f, 0f, z));

                if (i < 10)
                {
                    CreatePrimitive($"Left Rail {i + 1}", PrimitiveType.Cube, new Vector3(-15.5f, 0.85f, z + 1.27f), Quaternion.identity, new Vector3(0.12f, 0.14f, 2.25f), woodMat, root.transform);
                    CreatePrimitive($"Left Lower Rail {i + 1}", PrimitiveType.Cube, new Vector3(-15.5f, 0.42f, z + 1.27f), Quaternion.identity, new Vector3(0.10f, 0.11f, 2.25f), woodMat, root.transform);
                    CreatePrimitive($"Right Rail {i + 1}", PrimitiveType.Cube, new Vector3(15.5f, 0.85f, z + 1.27f), Quaternion.identity, new Vector3(0.12f, 0.14f, 2.25f), woodMat, root.transform);
                    CreatePrimitive($"Right Lower Rail {i + 1}", PrimitiveType.Cube, new Vector3(15.5f, 0.42f, z + 1.27f), Quaternion.identity, new Vector3(0.10f, 0.11f, 2.25f), woodMat, root.transform);
                }
            }
        }

        private static void BuildFencePost(Transform parent, Material material, Vector3 position)
        {
            CreatePrimitive("Fence Post", PrimitiveType.Cube, position + new Vector3(0f, 0.58f, 0f), Quaternion.identity, new Vector3(0.18f, 1.16f, 0.18f), material, parent);
        }

        private static GameObject BuildBench(Transform parent, Material woodMat)
        {
            GameObject root = new GameObject("Bench");
            root.transform.SetParent(parent);
            root.transform.position = new Vector3(5.7f, 0f, 3.4f);
            root.transform.rotation = Quaternion.Euler(0f, -24f, 0f);
            CreatePrimitive("Seat", PrimitiveType.Cube, Vector3.up * 0.55f, Quaternion.identity, new Vector3(2.3f, 0.18f, 0.7f), woodMat, root.transform);
            CreatePrimitive("Back", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.35f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(2.3f, 0.18f, 0.75f), woodMat, root.transform);
            CreatePrimitive("Left Leg", PrimitiveType.Cube, new Vector3(-0.85f, 0.25f, -0.2f), Quaternion.identity, new Vector3(0.16f, 0.5f, 0.16f), woodMat, root.transform);
            CreatePrimitive("Right Leg", PrimitiveType.Cube, new Vector3(0.85f, 0.25f, -0.2f), Quaternion.identity, new Vector3(0.16f, 0.5f, 0.16f), woodMat, root.transform);
            return root;
        }

        private static List<GameObject> BuildTrees(Transform parent, Material woodMat, Material treeMat)
        {
            Vector3[] positions =
            {
                new Vector3(-7.2f, 0f, 4.8f),
                new Vector3(7.5f, 0f, 8.7f),
                new Vector3(-9.4f, 0f, -4.8f),
                new Vector3(8.8f, 0f, -5.6f),
                new Vector3(-12.4f, 0f, 8.8f),
                new Vector3(12.2f, 0f, 6.0f),
                new Vector3(-12.8f, 0f, -8.2f),
                new Vector3(12.4f, 0f, -9.4f),
                new Vector3(-4.3f, 0f, 12.5f),
                new Vector3(4.0f, 0f, 13.0f),
                new Vector3(-13.4f, 0f, 0.5f),
                new Vector3(13.1f, 0f, 0.2f),
                new Vector3(-2.2f, 0f, -12.6f),
                new Vector3(3.1f, 0f, -12.9f),
                new Vector3(-10.5f, 0f, 12.7f),
                new Vector3(10.8f, 0f, 12.1f)
            };

            List<GameObject> trees = new List<GameObject>();
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject root = new GameObject($"Tree {i + 1}");
                root.transform.SetParent(parent);
                root.transform.position = positions[i];
                CreatePrimitive("Trunk", PrimitiveType.Cube, new Vector3(0f, 1.0f, 0f), Quaternion.identity, new Vector3(0.42f, 2.0f, 0.42f), woodMat, root.transform);
                CreatePrimitive("Blocky Crown Low", PrimitiveType.Cube, new Vector3(0f, 2.25f, 0f), Quaternion.Euler(0f, 18f, 0f), new Vector3(1.55f, 1.0f, 1.55f), treeMat, root.transform);
                CreatePrimitive("Blocky Crown High", PrimitiveType.Cube, new Vector3(0f, 2.95f, 0f), Quaternion.Euler(0f, -13f, 0f), new Vector3(1.05f, 0.85f, 1.05f), treeMat, root.transform);
                trees.Add(root);
            }

            return trees;
        }

        private static void BuildBushes(Transform parent, Material treeMat)
        {
            GameObject root = new GameObject("Chunky Bush Clusters");
            root.transform.SetParent(parent);

            Vector3[] positions =
            {
                new Vector3(-11.7f, 0f, -11.0f), new Vector3(-9.0f, 0f, -13.1f),
                new Vector3(9.5f, 0f, -12.2f), new Vector3(12.4f, 0f, -8.9f),
                new Vector3(-12.5f, 0f, 5.6f), new Vector3(12.8f, 0f, 4.8f),
                new Vector3(-7.0f, 0f, 14.0f), new Vector3(7.2f, 0f, 14.2f),
                new Vector3(-13.5f, 0f, -1.8f), new Vector3(13.7f, 0f, -1.6f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject cluster = new GameObject($"Bush Cluster {i + 1}");
                cluster.transform.SetParent(root.transform);
                cluster.transform.position = positions[i];

                CreatePrimitive("Bush Block A", PrimitiveType.Cube, new Vector3(-0.25f, 0.35f, 0f), Quaternion.Euler(0f, i * 19f, 0f), new Vector3(0.95f, 0.7f, 0.8f), treeMat, cluster.transform);
                CreatePrimitive("Bush Block B", PrimitiveType.Cube, new Vector3(0.35f, 0.42f, 0.18f), Quaternion.Euler(0f, i * -13f, 0f), new Vector3(0.8f, 0.85f, 0.72f), treeMat, cluster.transform);
                CreatePrimitive("Bush Block C", PrimitiveType.Cube, new Vector3(0.05f, 0.65f, -0.25f), Quaternion.Euler(0f, i * 31f, 0f), new Vector3(0.62f, 0.6f, 0.6f), treeMat, cluster.transform);
            }
        }

        private static void BuildBackgroundTreeLine(Transform parent, Material woodMat, Material leafMat)
        {
            GameObject root = new GameObject("Foggy Billboard Tree Line");
            root.transform.SetParent(parent);

            for (int i = 0; i < 42; i++)
            {
                float angle = i / 42f * Mathf.PI * 2f;
                float radius = 20f + (i % 5) * 1.6f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                float height = 4.4f + (i % 4) * 0.8f;
                float width = 2.0f + (i % 5) * 0.35f;

                GameObject tree = new GameObject($"Fog Tree {i + 1}");
                tree.transform.SetParent(root.transform);
                tree.transform.position = position;
                tree.transform.rotation = Quaternion.LookRotation((Vector3.zero - position).normalized, Vector3.up);

                CreatePrimitive("Thin Trunk", PrimitiveType.Cube, new Vector3(0f, height * 0.28f, 0f), Quaternion.identity, new Vector3(0.28f, height * 0.56f, 0.22f), woodMat, tree.transform);
                CreateJaggedCrown("Jagged Crown", tree.transform, leafMat, new Vector3(0f, height * 0.78f, 0f), width, height * 0.78f, i * 53);
            }
        }

        private static void CreateJaggedCrown(string name, Transform parent, Material material, Vector3 localPosition, float width, float height, int seed)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = localPosition;

            List<Vector3> vertices = new List<Vector3> { Vector3.zero };
            List<int> triangles = new List<int>();
            const int count = 24;

            for (int i = 0; i < count; i++)
            {
                float a = i / (float)count * Mathf.PI * 2f;
                int h = Hash(i, seed, 19);
                float noise = 0.72f + ((h & 255) / 255f) * 0.38f;
                float x = Mathf.Cos(a) * width * 0.5f * noise;
                float y = Mathf.Sin(a) * height * 0.5f * noise;
                vertices.Add(new Vector3(x, y, 0f));
            }

            for (int i = 1; i <= count; i++)
            {
                triangles.Add(0);
                triangles.Add(i);
                triangles.Add(i == count ? 1 : i + 1);
            }

            Mesh mesh = new Mesh
            {
                name = $"{name}_Mesh"
            };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
        }

        private static List<Light> BuildLamps(Transform parent, Material metalMat, Material lampMat)
        {
            Vector3[] positions =
            {
                new Vector3(-5.5f, 0f, -4.5f),
                new Vector3(5.5f, 0f, -3.9f),
                new Vector3(-4.8f, 0f, 8.2f),
                new Vector3(4.8f, 0f, 9.1f)
            };

            List<Light> lights = new List<Light>();
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject root = new GameObject($"Lamp {i + 1}");
                root.transform.SetParent(parent);
                root.transform.position = positions[i];
                CreatePrimitive("Pole", PrimitiveType.Cube, new Vector3(0f, 1.6f, 0f), Quaternion.identity, new Vector3(0.16f, 3.2f, 0.16f), metalMat, root.transform);
                CreatePrimitive("Head", PrimitiveType.Cube, new Vector3(0f, 3.28f, 0f), Quaternion.identity, new Vector3(0.55f, 0.28f, 0.55f), lampMat, root.transform);

                GameObject lightObject = new GameObject("Light");
                lightObject.transform.SetParent(root.transform);
                lightObject.transform.localPosition = new Vector3(0f, 3.1f, 0f);
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 7.5f;
                light.intensity = 1.15f;
                light.color = new Color(1f, 0.78f, 0.45f);
                light.shadows = LightShadows.None;
                lights.Add(light);
            }

            return lights;
        }

        private static GameObject BuildSwing(Transform parent, Material metalMat, Material woodMat, out Transform swingSeat)
        {
            GameObject root = new GameObject("Swing");
            root.transform.SetParent(parent);
            root.transform.position = new Vector3(-8.6f, 0f, 3.9f);
            CreatePrimitive("Top Bar", PrimitiveType.Cube, new Vector3(0f, 2.6f, 0f), Quaternion.identity, new Vector3(2.8f, 0.12f, 0.12f), metalMat, root.transform);
            CreatePrimitive("Left Post", PrimitiveType.Cube, new Vector3(-1.25f, 1.3f, 0f), Quaternion.Euler(0f, 0f, -8f), new Vector3(0.12f, 2.7f, 0.12f), metalMat, root.transform);
            CreatePrimitive("Right Post", PrimitiveType.Cube, new Vector3(1.25f, 1.3f, 0f), Quaternion.Euler(0f, 0f, 8f), new Vector3(0.12f, 2.7f, 0.12f), metalMat, root.transform);
            CreatePrimitive("Left Chain", PrimitiveType.Cube, new Vector3(-0.42f, 1.7f, 0f), Quaternion.identity, new Vector3(0.05f, 1.55f, 0.05f), metalMat, root.transform);
            CreatePrimitive("Right Chain", PrimitiveType.Cube, new Vector3(0.42f, 1.7f, 0f), Quaternion.identity, new Vector3(0.05f, 1.55f, 0.05f), metalMat, root.transform);
            GameObject seat = CreatePrimitive("Seat", PrimitiveType.Cube, new Vector3(0f, 0.9f, 0f), Quaternion.identity, new Vector3(1.05f, 0.12f, 0.42f), woodMat, root.transform);
            swingSeat = seat.transform;
            return root;
        }

        private static GameObject BuildExit(Transform parent, Material metalMat)
        {
            GameObject root = new GameObject("Exit Gate");
            root.transform.SetParent(parent);
            root.transform.position = new Vector3(0f, 0f, 15.3f);
            CreatePrimitive("Left Post", PrimitiveType.Cube, new Vector3(-2.1f, 1.2f, 0f), Quaternion.identity, new Vector3(0.18f, 2.4f, 0.18f), metalMat, root.transform);
            CreatePrimitive("Right Post", PrimitiveType.Cube, new Vector3(2.1f, 1.2f, 0f), Quaternion.identity, new Vector3(0.18f, 2.4f, 0.18f), metalMat, root.transform);
            CreatePrimitive("Top Bar", PrimitiveType.Cube, new Vector3(0f, 2.35f, 0f), Quaternion.identity, new Vector3(4.35f, 0.18f, 0.18f), metalMat, root.transform);
            return root;
        }

        private static Light BuildMoonLight()
        {
            GameObject moon = new GameObject("Main Moon Light");
            moon.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
            Light light = moon.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.85f;
            light.color = new Color(0.96f, 1.00f, 0.90f);
            light.shadows = LightShadows.None;
            return light;
        }

        private static GameObject BuildPassage(Transform parent, Material darkMat, out BoxCollider endingTrigger)
        {
            GameObject root = new GameObject("Dark Passage Under Slide");
            root.transform.SetParent(parent);
            root.transform.position = new Vector3(0f, 0f, -3.5f);
            CreatePrimitive("Floor", PrimitiveType.Cube, new Vector3(0f, -0.03f, -2.1f), Quaternion.identity, new Vector3(2.1f, 0.08f, 6.0f), darkMat, root.transform);
            CreatePrimitive("Ceiling", PrimitiveType.Cube, new Vector3(0f, 1.55f, -2.1f), Quaternion.identity, new Vector3(2.1f, 0.08f, 6.0f), darkMat, root.transform);
            CreatePrimitive("Left Wall", PrimitiveType.Cube, new Vector3(-1.05f, 0.75f, -2.1f), Quaternion.identity, new Vector3(0.08f, 1.55f, 6.0f), darkMat, root.transform);
            CreatePrimitive("Right Wall", PrimitiveType.Cube, new Vector3(1.05f, 0.75f, -2.1f), Quaternion.identity, new Vector3(0.08f, 1.55f, 6.0f), darkMat, root.transform);

            GameObject trigger = new GameObject("Ending Trigger");
            trigger.transform.SetParent(root.transform);
            trigger.transform.localPosition = new Vector3(0f, 0.75f, -4.7f);
            endingTrigger = trigger.AddComponent<BoxCollider>();
            endingTrigger.isTrigger = true;
            endingTrigger.size = new Vector3(1.6f, 1.6f, 0.65f);
            return root;
        }

        private static void BuildAudioSources(Transform parent, out AudioSource wind, out AudioSource hum, out AudioSource laugh, out AudioSource footsteps, out AudioSource slide)
        {
            wind = CreateAudioSource("Wind Source", parent, true);
            hum = CreateAudioSource("Low Hum Source", parent, true);
            laugh = CreateAudioSource("Child Laugh Source", parent, false);
            footsteps = CreateAudioSource("Footsteps Source", parent, false);
            slide = CreateAudioSource("Slide Metal Source", parent, false);
        }

        private static void ConfigureStages(HorrorStageManager manager, params HorrorStageEventBase[] events)
        {
            string[] names =
            {
                "0 - 평범한 밤의 놀이터",
                "1 - 짙어진 어둠과 안개",
                "2 - 손전등"
            };

            string[] descriptions =
            {
                "기본 야간 공원. 아직 거의 정상으로 보인다.",
                "기존 5단계 정도의 어두운 배경과 안개.",
                "나무 실루엣만 보이는 캄캄한 상태. 바닥 손전등을 주우면 안내 UI와 플레이어 손전등이 켜진다."
            };

            List<HorrorStageManager.HorrorStage> stages = new List<HorrorStageManager.HorrorStage>();
            for (int i = 0; i < names.Length; i++)
            {
                stages.Add(new HorrorStageManager.HorrorStage
                {
                    stageName = names[i],
                    description = descriptions[i],
                    events = new List<HorrorStageEventBase>(events)
                });
            }

            SetField(manager, "stages", stages);
        }

        private static void ConfigureLighting(LightingStageController controller, List<Light> lamps)
        {
            List<LightingStageController.LightingStage> stages = new List<LightingStageController.LightingStage>();
            for (int stageIndex = 0; stageIndex < StageCount; stageIndex++)
            {
                int oldStageIndex = stageIndex == 0 ? 0 : (stageIndex == 1 ? 4 : 7);
                float oldT = oldStageIndex / 7f;
                LightingStageController.LightingStage stage = new LightingStageController.LightingStage
                {
                    ambientColor = stageIndex == 2
                        ? new Color(0.0015f, 0.0015f, 0.002f)
                        : Color.Lerp(new Color(0.90f, 0.94f, 0.84f), new Color(0.004f, 0.004f, 0.006f), oldT)
                };

                for (int i = 0; i < lamps.Count; i++)
                {
                    bool isDirectional = lamps[i] != null && lamps[i].type == LightType.Directional;
                    stage.lights.Add(new LightingStageController.LightBinding
                    {
                        light = lamps[i],
                        enabled = stageIndex == 2 ? isDirectional : (isDirectional || stageIndex == 0 || i < 3),
                        intensity = stageIndex == 2 ? (isDirectional ? 0.015f : 0f) : (isDirectional ? Mathf.Lerp(1.85f, 0.08f, oldT) : Mathf.Lerp(1.55f, 0.28f, oldT)),
                        color = isDirectional ? new Color(0.96f, 1.00f, 0.90f) : new Color(1f, 0.78f, 0.48f),
                        flicker = !isDirectional && stageIndex == 1,
                        flickerAmount = Mathf.Lerp(0.04f, 0.55f, oldT),
                        flickerSpeed = 8f + stageIndex * 2f
                    });
                }

                stages.Add(stage);
            }

            SetField(controller, "transitionDuration", 2.6f);
            SetField(controller, "stages", stages);
        }

        private static void ConfigureFog(FogStageController controller, Camera camera)
        {
            List<FogStageController.FogStage> stages = new List<FogStageController.FogStage>();
            for (int i = 0; i < StageCount; i++)
            {
                float t = i == 0 ? 0f : (i == 1 ? 4f / 7f : 1f);
                stages.Add(new FogStageController.FogStage
                {
                    fogColor = i == 2 ? new Color(0.001f, 0.001f, 0.0014f) : Color.Lerp(new Color(0.70f, 0.84f, 1.00f), new Color(0.005f, 0.006f, 0.008f), t),
                    fogMode = FogMode.ExponentialSquared,
                    fogDensity = i == 2 ? 0.105f : Mathf.Lerp(0.0045f, 0.145f, t),
                    cameraFarClip = i == 2 ? 34f : Mathf.Lerp(82f, 14f, t),
                    sceneDarkness = i == 0 ? 0f : (i == 1 ? 0.46f : 0.985f)
                });
            }

            SetField(controller, "targetCamera", camera);
            SetField(controller, "transitionDuration", 2.6f);
            SetField(controller, "stages", stages);
        }

        private static void ConfigureAudio(AmbientAudioManager controller, AudioSource wind, AudioSource hum, AudioSource laugh, AudioSource footsteps)
        {
            List<AmbientAudioManager.AudioStage> stages = new List<AmbientAudioManager.AudioStage>();
            for (int i = 0; i < StageCount; i++)
            {
                float t = i == 0 ? 0f : (i == 1 ? 4f / 7f : 1f);
                AmbientAudioManager.AudioStage stage = new AmbientAudioManager.AudioStage();
                stage.layers.Add(new AmbientAudioManager.StageAudioLayer
                {
                    source = wind,
                    proceduralFallback = ProceduralAudioType.Wind,
                    volume = Mathf.Lerp(0.08f, 0.42f, t),
                    pitch = Mathf.Lerp(0.95f, 0.72f, t),
                    loop = true
                });

                if (i >= 1)
                {
                    stage.layers.Add(new AmbientAudioManager.StageAudioLayer
                    {
                        source = hum,
                        proceduralFallback = ProceduralAudioType.LowHum,
                        volume = i == 2 ? 0.22f : 0.12f,
                        pitch = 0.75f,
                        loop = true
                    });
                }

                stages.Add(stage);
            }

            SetField(controller, "stages", stages);
        }

        private static void ConfigureShifts(EnvironmentShiftManager controller, Transform bench, List<GameObject> trees, Transform exit)
        {
            List<EnvironmentShiftManager.ShiftStage> stages = new List<EnvironmentShiftManager.ShiftStage>();
            for (int i = 0; i < StageCount; i++)
            {
                EnvironmentShiftManager.ShiftStage stage = new EnvironmentShiftManager.ShiftStage();
                stages.Add(stage);
            }

            SetField(controller, "stages", stages);
        }

        private static void ConfigureSlideAudio(SlideAudioStageController controller, SlideController slide)
        {
            List<SlideAudioStageController.SlideAudioStage> stages = new List<SlideAudioStageController.SlideAudioStage>();
            for (int i = 0; i < StageCount; i++)
            {
                float t = i == 0 ? 0f : (i == 1 ? 4f / 7f : 1f);
                stages.Add(new SlideAudioStageController.SlideAudioStage
                {
                    volume = Mathf.Lerp(0.42f, 0.8f, t),
                    pitch = Mathf.Lerp(1.05f, 0.43f, t),
                    fallbackSound = ProceduralAudioType.SlideMetal
                });
            }

            SetField(controller, "slideController", slide);
            SetField(controller, "stages", stages);
        }

        private static void ConfigureActivation(ObjectActivationStageEvent controller, GameObject silhouette, GameObject exitFogWall, GameObject flashlightPickup)
        {
            List<ObjectActivationStageEvent.ActivationStage> stages = new List<ObjectActivationStageEvent.ActivationStage>();
            for (int i = 0; i < StageCount; i++)
            {
                ObjectActivationStageEvent.ActivationStage stage = new ObjectActivationStageEvent.ActivationStage();
                stage.entries.Add(new ObjectActivationStageEvent.ActivationEntry { target = silhouette, active = false });
                stage.entries.Add(new ObjectActivationStageEvent.ActivationEntry { target = exitFogWall, active = false });
                stage.entries.Add(new ObjectActivationStageEvent.ActivationEntry { target = flashlightPickup, active = i == 2 });
                stages.Add(stage);
            }

            SetField(controller, "stages", stages);
        }

        private static void ConfigureSwing(SwingStageController controller, Transform seat)
        {
            List<SwingStageController.SwingStage> stages = new List<SwingStageController.SwingStage>();
            for (int i = 0; i < StageCount; i++)
            {
                stages.Add(new SwingStageController.SwingStage
                {
                    moving = false,
                    amplitude = 0f,
                    speed = 0f
                });
            }

            SetField(controller, "swingSeat", seat);
            SetField(controller, "stages", stages);
        }

        private static void ConfigurePassage(PassageStageController controller, GameObject passageRoot, Renderer underside)
        {
            List<PassageStageController.PassageStage> stages = new List<PassageStageController.PassageStage>();
            for (int i = 0; i < StageCount; i++)
            {
                bool entranceOpening = false;
                stages.Add(new PassageStageController.PassageStage
                {
                    passageActive = entranceOpening,
                    undersideColor = entranceOpening ? Color.Lerp(new Color(0.32f, 0.32f, 0.30f), Color.black, (i - 6f) / 1f) : Color.white,
                    undersideIntensity = entranceOpening ? Mathf.Lerp(0.45f, 0.18f, (i - 6f) / 1f) : 1f
                });
            }

            SetField(controller, "passageRoot", passageRoot);
            SetField(controller, "slideUndersideRenderer", underside);
            SetField(controller, "stages", stages);
        }

        private static void ConfigureRetroMaterials(RetroMaterialController controller, List<Material> materials)
        {
            SetField(controller, "targetMaterials", materials);
        }

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = localRotation;
            go.transform.localScale = localScale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private static GameObject CreateCylinderBetween(string name, Vector3 from, Vector3 to, float radius, Material material, Transform parent)
        {
            Vector3 direction = to - from;
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = (from + to) * 0.5f;
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
            go.transform.localScale = new Vector3(radius * 2f, direction.magnitude * 0.5f, radius * 2f);

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private static GameObject CreateTubeBetween(string name, Vector3 from, Vector3 to, float outerRadius, float innerRadius, Material material, Transform parent)
        {
            const int radialSegments = 18;
            Vector3 direction = to - from;
            float length = direction.magnitude;

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = (from + to) * 0.5f;
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.forward, direction.normalized);

            Mesh mesh = new Mesh
            {
                name = $"{name} Mesh"
            };

            List<Vector3> vertices = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> triangles = new List<int>();
            float halfLength = length * 0.5f;

            for (int i = 0; i <= radialSegments; i++)
            {
                float angle = i / (float)radialSegments * Mathf.PI * 2f;
                float x = Mathf.Cos(angle);
                float y = Mathf.Sin(angle);

                vertices.Add(new Vector3(x * outerRadius, y * outerRadius, -halfLength));
                vertices.Add(new Vector3(x * outerRadius, y * outerRadius, halfLength));
                vertices.Add(new Vector3(x * innerRadius, y * innerRadius, -halfLength));
                vertices.Add(new Vector3(x * innerRadius, y * innerRadius, halfLength));

                float u = i / (float)radialSegments;
                uvs.Add(new Vector2(u, 0f));
                uvs.Add(new Vector2(u, 1f));
                uvs.Add(new Vector2(u, 0f));
                uvs.Add(new Vector2(u, 1f));
            }

            for (int i = 0; i < radialSegments; i++)
            {
                int a = i * 4;
                int b = (i + 1) * 4;

                AddQuad(triangles, a, b, b + 1, a + 1);
                AddQuad(triangles, a + 2, a + 3, b + 3, b + 2);
                AddQuad(triangles, a, a + 2, b + 2, b);
                AddQuad(triangles, a + 1, b + 1, b + 3, a + 3);
            }

            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;

            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;

            MeshCollider collider = go.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            collider.convex = false;

            return go;
        }

        private static GameObject CreateTubeAlongPath(string name, Vector3[] points, float outerRadius, float innerRadius, Material material, Transform parent)
        {
            const int radialSegments = 18;
            const int verticesPerRing = (radialSegments + 1) * 2;

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            Mesh mesh = new Mesh
            {
                name = $"{name} Mesh"
            };

            List<Vector3> vertices = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> triangles = new List<int>();
            float totalLength = GetPathLength(points);
            float travelled = 0f;
            Vector3 previousNormal = Vector3.zero;

            for (int ring = 0; ring < points.Length; ring++)
            {
                Vector3 tangent = GetPathTangent(points, ring);
                Vector3 normal;
                if (ring == 0)
                {
                    Vector3 referenceUp = Mathf.Abs(Vector3.Dot(tangent, Vector3.up)) > 0.92f ? Vector3.right : Vector3.up;
                    normal = Vector3.Cross(referenceUp, tangent).normalized;
                }
                else
                {
                    travelled += Vector3.Distance(points[ring - 1], points[ring]);
                    normal = previousNormal - tangent * Vector3.Dot(previousNormal, tangent);
                    if (normal.sqrMagnitude < 0.0001f)
                    {
                        Vector3 referenceUp = Mathf.Abs(Vector3.Dot(tangent, Vector3.up)) > 0.92f ? Vector3.right : Vector3.up;
                        normal = Vector3.Cross(referenceUp, tangent);
                    }

                    normal.Normalize();
                }

                Vector3 binormal = Vector3.Cross(tangent, normal).normalized;
                previousNormal = normal;
                float v = totalLength > 0.0001f ? travelled / totalLength : 0f;

                for (int i = 0; i <= radialSegments; i++)
                {
                    float angle = i / (float)radialSegments * Mathf.PI * 2f;
                    Vector3 radial = normal * Mathf.Cos(angle) + binormal * Mathf.Sin(angle);
                    float u = i / (float)radialSegments;

                    vertices.Add(points[ring] + radial * outerRadius);
                    vertices.Add(points[ring] + radial * innerRadius);
                    uvs.Add(new Vector2(u, v));
                    uvs.Add(new Vector2(u, v));
                }
            }

            for (int ring = 0; ring < points.Length - 1; ring++)
            {
                int currentRing = ring * verticesPerRing;
                int nextRing = (ring + 1) * verticesPerRing;

                for (int i = 0; i < radialSegments; i++)
                {
                    int outerCurrent = currentRing + i * 2;
                    int innerCurrent = outerCurrent + 1;
                    int outerCurrentNext = currentRing + (i + 1) * 2;
                    int innerCurrentNext = outerCurrentNext + 1;
                    int outerNext = nextRing + i * 2;
                    int innerNext = outerNext + 1;
                    int outerNextNext = nextRing + (i + 1) * 2;
                    int innerNextNext = outerNextNext + 1;

                    AddQuad(triangles, outerCurrent, outerCurrentNext, outerNextNext, outerNext);
                    AddQuad(triangles, innerCurrent, innerNext, innerNextNext, innerCurrentNext);
                }
            }

            AddTubeCap(triangles, 0, radialSegments, true);
            AddTubeCap(triangles, (points.Length - 1) * verticesPerRing, radialSegments, false);

            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;

            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;

            MeshCollider collider = go.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            collider.convex = false;

            return go;
        }

        private static Vector3[] CreateSmoothPath(Vector3[] controlPoints, int samplesPerSegment)
        {
            List<Vector3> points = new List<Vector3>();
            int samples = Mathf.Max(2, samplesPerSegment);

            for (int segment = 0; segment < controlPoints.Length - 1; segment++)
            {
                for (int sample = 0; sample <= samples; sample++)
                {
                    if (segment > 0 && sample == 0)
                    {
                        continue;
                    }

                    float t = sample / (float)samples;
                    points.Add(EvaluateCatmullRom(controlPoints, segment, t));
                }
            }

            return points.ToArray();
        }

        private static Vector3 EvaluateCatmullRom(Vector3[] points, int segment, float t)
        {
            Vector3 p0 = points[Mathf.Clamp(segment - 1, 0, points.Length - 1)];
            Vector3 p1 = points[Mathf.Clamp(segment, 0, points.Length - 1)];
            Vector3 p2 = points[Mathf.Clamp(segment + 1, 0, points.Length - 1)];
            Vector3 p3 = points[Mathf.Clamp(segment + 2, 0, points.Length - 1)];
            float t2 = t * t;
            float t3 = t2 * t;

            return 0.5f * (
                2f * p1
                + (-p0 + p2) * t
                + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        private static float GetPathLength(Vector3[] points)
        {
            float length = 0f;
            for (int i = 1; i < points.Length; i++)
            {
                length += Vector3.Distance(points[i - 1], points[i]);
            }

            return length;
        }

        private static Vector3 GetPathTangent(Vector3[] points, int index)
        {
            if (index == 0)
            {
                return (points[1] - points[0]).normalized;
            }

            if (index == points.Length - 1)
            {
                return (points[index] - points[index - 1]).normalized;
            }

            return (points[index + 1] - points[index - 1]).normalized;
        }

        private static void AddTubeCap(List<int> triangles, int ringStart, int radialSegments, bool startCap)
        {
            for (int i = 0; i < radialSegments; i++)
            {
                int outerCurrent = ringStart + i * 2;
                int innerCurrent = outerCurrent + 1;
                int outerNext = ringStart + (i + 1) * 2;
                int innerNext = outerNext + 1;

                if (startCap)
                {
                    AddQuad(triangles, outerCurrent, innerCurrent, innerNext, outerNext);
                }
                else
                {
                    AddQuad(triangles, outerCurrent, outerNext, innerNext, innerCurrent);
                }
            }
        }

        private static void AddQuad(List<int> triangles, int a, int b, int c, int d)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
            triangles.Add(a);
            triangles.Add(c);
            triangles.Add(d);
        }

        private static Transform CreateMarker(string name, Transform parent, Vector3 position)
        {
            GameObject marker = new GameObject(name);
            marker.transform.SetParent(parent);
            marker.transform.position = position;
            return marker.transform;
        }

        private static AudioSource CreateAudioSource(string name, Transform parent, bool loop)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0.2f;
            source.dopplerLevel = 0f;
            return source;
        }

        private static Text CreateText(string name, Transform parent, Vector2 anchor, Vector2 position, string value, int size, TextAnchor alignment)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.text = value;
            text.font = GetBuiltinFont();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = new Color(0.72f, 0.78f, 0.68f);

            RectTransform rect = text.rectTransform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(560f, 80f);
            return text;
        }

        private static Font GetBuiltinFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static Material CreateMaterial(string name, Color color, PixelPattern pattern = PixelPattern.Flat, Vector2? textureScale = null)
        {
            string path = $"{MaterialPath}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("PS1Horror/Vertex Jitter Unlit");
                if (shader == null)
                {
                    shader = Shader.Find("Universal Render Pipeline/Unlit");
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else
            {
                material.color = color;
            }

            if (material.HasProperty("_JitterGrid"))
            {
                material.SetFloat("_JitterGrid", 0.045f);
            }

            if (material.HasProperty("_ColorSteps"))
            {
                material.SetFloat("_ColorSteps", 18f);
            }

            if (material.HasProperty("_MainTex"))
            {
                Texture2D texture = CreatePixelTexture(name, color, pattern);
                material.SetTexture("_MainTex", texture);
                material.SetTextureScale("_MainTex", textureScale ?? Vector2.one);

                if (material.HasProperty("_BaseColor"))
                {
                    material.SetColor("_BaseColor", Color.white);
                }
            }

            return material;
        }

        private static Material CreateUnlitMaterial(string name, Color color)
        {
            string path = $"{MaterialPath}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null)
                {
                    shader = Shader.Find("Unlit/Color");
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else
            {
                material.color = color;
            }

            return material;
        }

        private static Texture2D CreatePixelTexture(string materialName, Color baseColor, PixelPattern pattern)
        {
            string path = $"{TexturePath}/{materialName}_TEX.asset";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                texture = new Texture2D(32, 32, TextureFormat.RGBA32, false)
                {
                    name = $"{materialName}_TEX",
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Repeat
                };
                AssetDatabase.CreateAsset(texture, path);
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Repeat;

            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    texture.SetPixel(x, y, PickPixelColor(baseColor, pattern, x, y));
                }
            }

            texture.Apply(false, false);
            EditorUtility.SetDirty(texture);
            return texture;
        }

        private static Color PickPixelColor(Color baseColor, PixelPattern pattern, int x, int y)
        {
            int hash = Hash(x, y, (int)pattern * 97);
            float n = (hash & 255) / 255f;
            float block = (((x / 4) + (y / 4)) % 2 == 0) ? 1f : -1f;

            switch (pattern)
            {
                case PixelPattern.Grass:
                    return Adjust(baseColor, -0.06f + n * 0.16f + block * 0.02f);
                case PixelPattern.DarkGrass:
                    return Adjust(baseColor, -0.06f + n * 0.14f + (x % 7 == 0 ? 0.06f : 0f));
                case PixelPattern.Dirt:
                    return Adjust(baseColor, -0.08f + n * 0.20f + ((x + y) % 9 == 0 ? 0.08f : 0f));
                case PixelPattern.Metal:
                    return Adjust(baseColor, -0.06f + n * 0.13f + (y % 6 == 0 ? 0.08f : 0f));
                case PixelPattern.Wood:
                    return Adjust(baseColor, -0.06f + n * 0.14f + (x % 5 == 0 ? 0.06f : 0f));
                case PixelPattern.Leaves:
                    return Adjust(baseColor, -0.08f + n * 0.18f + (((x / 3 + y / 5) % 3 == 0) ? 0.06f : 0f));
                case PixelPattern.Lamp:
                    return Adjust(baseColor, -0.08f + n * 0.20f + ((x - 16) * (x - 16) + (y - 16) * (y - 16) < 80 ? 0.18f : 0f));
                case PixelPattern.Black:
                    return Adjust(baseColor, n * 0.025f);
                default:
                    return baseColor;
            }
        }

        private static Color Adjust(Color color, float amount)
        {
            return new Color(
                Mathf.Clamp01(color.r + amount),
                Mathf.Clamp01(color.g + amount),
                Mathf.Clamp01(color.b + amount),
                color.a);
        }

        private static int Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = seed;
                h = h * 73856093 ^ x * 19349663;
                h = h * 83492791 ^ y * 297121507;
                h ^= h >> 13;
                return h;
            }
        }

        private static Material CreateCompositeMaterial()
        {
            string path = $"{MaterialPath}/MAT_LowResComposite.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("PS1Horror/Low Res Composite");
                if (shader == null)
                {
                    shader = Shader.Find("UI/Default");
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            if (material.HasProperty("_DitherStrength"))
            {
                material.SetFloat("_DitherStrength", 0.02f);
            }

            if (material.HasProperty("_ScanlineStrength"))
            {
                material.SetFloat("_ScanlineStrength", 0.005f);
            }

            if (material.HasProperty("_ColorSteps"))
            {
                material.SetFloat("_ColorSteps", 32f);
            }

            return material;
        }

        private static void SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }

        private static void EnsureFolders()
        {
            CreateFolder(RootPath + "/Scenes");
            CreateFolder(MaterialPath);
            CreateFolder(PrefabPath);
            CreateFolder(TexturePath);
        }

        private static void CreateFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folder = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                CreateFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folder);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            if (target == null)
            {
                Debug.LogWarning($"Could not set field {fieldName}; target is null.");
                return;
            }

            FieldInfo field = null;
            System.Type type = target.GetType();
            while (type != null)
            {
                field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (field != null)
                {
                    break;
                }

                type = type.BaseType;
            }

            if (field == null)
            {
                Debug.LogWarning($"Could not find field {fieldName} on {target}.");
                return;
            }

            field.SetValue(target, value);
            EditorUtility.SetDirty((Object)target);
        }
    }
}
