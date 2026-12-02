using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Editor
{
    /// <summary>
    /// Layer2 白盒原型资产与场景一键生成器：
    /// 程序化生成贴图、WAV 音效、URP Lit/Unlit 材质、角色与交互物 Prefab、HUD UI Prefab 及白盒测试场景，
    /// 无需外部美术资产即可完整运行纯 ECS 俯视角移动与交互闭环。
    /// </summary>
    public static class PrototypeAssetGenerator
    {
        private const string TexturesDir = "Assets/Resources/Textures";
        private const string AudioDir = "Assets/Resources/Audio";
        private const string MaterialsDir = "Assets/Resources/Materials";
        private const string PrefabsDir = "Assets/Resources/Prefabs";
        private const string UiPrefabsDir = "Assets/Resources/Prefabs/UI";
        private const string ScenesDir = "Assets/Scenes";

        private const string BootScenePath = "Assets/Scenes/Boot.unity";
        private const string WhiteboxScenePath = "Assets/Scenes/Raid_Whitebox.unity";

        private sealed class MaterialBundle
        {
            public Material GridFloor;
            public Material Wall;
            public Material Cover;
            public Material PlayerBody;
            public Material PlayerVisor;
            public Material Crate;
            public Material CrateLid;
            public Material Terminal;
            public Material TerminalOff;
            public Material TerminalOn;
            public Material Pickup;
            public Material Highlight;
            public Material RingVfx;
        }

        /// <summary>
        /// 编辑器菜单与命令行统一入口：生成 Layer2 全部白盒原型资源与场景。
        /// </summary>
        [MenuItem("Game/Generate/Layer2 Whitebox Assets")]
        public static void GeneratePrototypeAssets()
        {
            Debug.Log("[PrototypeAssetGenerator] 开始生成 Layer2 白盒原型资源与测试场景");

            EnsureDirectory(TexturesDir);
            EnsureDirectory(AudioDir);
            EnsureDirectory(MaterialsDir);
            EnsureDirectory(PrefabsDir);
            EnsureDirectory(UiPrefabsDir);
            EnsureDirectory(ScenesDir);

            // 1. 程序化生成贴图与纯白 UI Sprite
            Texture2D gridTex = GenerateGridFloorTexture($"{TexturesDir}/GridFloor.png");
            Texture2D ringTex = GenerateRingTexture($"{TexturesDir}/RingIcon.png");
            Sprite uiWhiteSprite = GenerateUiWhiteSprite($"{TexturesDir}/UIWhite.png");

            // 2. 程序化生成 3 个轻量 WAV 提示音效
            GenerateWavFile($"{AudioDir}/sfx_interact_ok.wav", 0.22f, t =>
            {
                float freq = t < 0.10f ? 523.25f : 783.99f;
                float env = Mathf.Clamp01(1f - t / 0.22f) * Mathf.Clamp01(t / 0.01f);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.45f * env;
            });
            GenerateWavFile($"{AudioDir}/sfx_pickup.wav", 0.18f, t =>
            {
                float freq = t < 0.06f ? 659.25f : (t < 0.12f ? 880f : 1046.5f);
                float env = Mathf.Clamp01(1f - t / 0.18f) * Mathf.Clamp01(t / 0.008f);
                return (Mathf.Sin(2f * Mathf.PI * freq * t) + 0.25f * Mathf.Sin(4f * Mathf.PI * freq * t)) * 0.38f * env;
            });
            GenerateWavFile($"{AudioDir}/sfx_switch.wav", 0.14f, t =>
            {
                float freq = t < 0.05f ? 320f : 620f;
                float env = Mathf.Exp(-t * 18f);
                return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freq * t)) * 0.30f * env;
            });

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // 3. 创建或更新 URP 材质
            MaterialBundle mats = CreateMaterials(gridTex, ringTex);

            // 4. 创建实体与特效 Prefabs
            CreatePlayerPrefab(mats);
            CreateCratePrefab(mats);
            CreateTerminalPrefab(mats);
            CreatePickupPrefab(mats);
            CreateVfxInteractPingPrefab(mats);

            // 5. 创建 HUD UI Prefab
            CreateInteractHudPrefab(uiWhiteSprite);

            // 6. 创建白盒测试场景并配置 BuildSettings
            CreateWhiteboxScene(mats);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[PrototypeAssetGenerator] Layer2 白盒原型资源与场景生成完成");
        }

        // =========================================================================
        // 1. 贴图生成
        // =========================================================================

        private static Texture2D GenerateGridFloorTexture(string assetPath)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var bg = new Color32(46, 52, 62, 255);
            var subGrid = new Color32(62, 70, 82, 255);
            var mainGrid = new Color32(92, 106, 124, 255);

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                bool isMainY = y < 3 || y >= size - 2;
                bool isSubY = (y % 64) == 0;
                for (int x = 0; x < size; x++)
                {
                    bool isMainX = x < 3 || x >= size - 2;
                    bool isSubX = (x % 64) == 0;

                    Color32 c = bg;
                    if (isMainX || isMainY)
                    {
                        c = mainGrid;
                    }
                    else if (isSubX || isSubY)
                    {
                        c = subGrid;
                    }

                    pixels[y * size + x] = c;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Trilinear;
                importer.anisoLevel = 4;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Texture2D GenerateRingTexture(string assetPath)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            float center = (size - 1) * 0.5f;
            float outerRadius = size * 0.45f;
            float innerRadius = size * 0.34f;
            const float feather = 3.0f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    float outerAlpha = Mathf.Clamp01((outerRadius - dist) / feather);
                    float innerAlpha = Mathf.Clamp01((dist - innerRadius) / feather);
                    float alpha = outerAlpha * innerAlpha;

                    byte a = (byte)Mathf.RoundToInt(alpha * 255f);
                    pixels[y * size + x] = new Color32(255, 255, 255, a);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Sprite GenerateUiWhiteSprite(string assetPath)
        {
            const int size = 8;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color32(255, 255, 255, 255);
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        // =========================================================================
        // 2. 轻量 16-bit PCM WAV 音效合成
        // =========================================================================

        private static void GenerateWavFile(string assetPath, float durationSeconds, Func<float, float> sampleFunc)
        {
            const int sampleRate = 44100;
            const short channels = 1;
            const short bitsPerSample = 16;
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * durationSeconds));
            int dataByteCount = sampleCount * channels * (bitsPerSample / 8);

            using (var fs = new FileStream(assetPath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataByteCount);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write(channels);
                bw.Write(sampleRate);
                bw.Write(sampleRate * channels * (bitsPerSample / 8));
                bw.Write((short)(channels * (bitsPerSample / 8)));
                bw.Write(bitsPerSample);
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataByteCount);

                for (int i = 0; i < sampleCount; i++)
                {
                    float t = i / (float)sampleRate;
                    float sample = Mathf.Clamp(sampleFunc(t), -1f, 1f);
                    bw.Write((short)Mathf.RoundToInt(sample * short.MaxValue));
                }
            }
        }

        // =========================================================================
        // 3. URP 材质生成
        // =========================================================================

        private static MaterialBundle CreateMaterials(Texture2D gridTex, Texture2D ringTex)
        {
            var bundle = new MaterialBundle
            {
                GridFloor = SaveLitMaterial($"{MaterialsDir}/Mat_GridFloor.mat", Color.white, 0.15f, 0f, gridTex, new Vector2(20f, 20f)),
                Wall = SaveLitMaterial($"{MaterialsDir}/Mat_Wall.mat", new Color(0.24f, 0.27f, 0.32f), 0.2f, 0.05f),
                Cover = SaveLitMaterial($"{MaterialsDir}/Mat_Cover.mat", new Color(0.36f, 0.40f, 0.46f), 0.25f, 0.1f),
                PlayerBody = SaveLitMaterial($"{MaterialsDir}/Mat_PlayerBody.mat", new Color(0.20f, 0.56f, 0.85f), 0.4f, 0.15f),
                PlayerVisor = SaveLitMaterial($"{MaterialsDir}/Mat_PlayerVisor.mat", new Color(0.95f, 0.82f, 0.20f), 0.7f, 0.2f, emissionColor: new Color(0.6f, 0.48f, 0.08f)),
                Crate = SaveLitMaterial($"{MaterialsDir}/Mat_Crate.mat", new Color(0.58f, 0.42f, 0.22f), 0.25f, 0.1f),
                CrateLid = SaveLitMaterial($"{MaterialsDir}/Mat_CrateLid.mat", new Color(0.45f, 0.31f, 0.16f), 0.3f, 0.15f),
                Terminal = SaveLitMaterial($"{MaterialsDir}/Mat_Terminal.mat", new Color(0.22f, 0.28f, 0.34f), 0.5f, 0.4f),
                TerminalOff = SaveLitMaterial($"{MaterialsDir}/Mat_TerminalOff.mat", new Color(0.88f, 0.20f, 0.20f), 0.6f, 0f, emissionColor: new Color(0.9f, 0.12f, 0.12f)),
                TerminalOn = SaveLitMaterial($"{MaterialsDir}/Mat_TerminalOn.mat", new Color(0.18f, 0.90f, 0.42f), 0.6f, 0f, emissionColor: new Color(0.12f, 0.95f, 0.38f)),
                Pickup = SaveLitMaterial($"{MaterialsDir}/Mat_Pickup.mat", new Color(0.20f, 0.86f, 0.88f), 0.65f, 0.2f, emissionColor: new Color(0.08f, 0.45f, 0.50f)),
                Highlight = SaveLitMaterial($"{MaterialsDir}/Mat_Highlight.mat", new Color(1.0f, 0.88f, 0.35f), 0.55f, 0.1f, emissionColor: new Color(0.85f, 0.65f, 0.12f)),
                RingVfx = SaveTransparentUnlitMaterial($"{MaterialsDir}/Mat_RingVfx.mat", new Color(0.30f, 0.95f, 1.0f, 0.92f), ringTex)
            };
            return bundle;
        }

        private static Material SaveLitMaterial(
            string assetPath,
            Color baseColor,
            float smoothness,
            float metallic,
            Texture2D baseMap = null,
            Vector2? tiling = null,
            Color? emissionColor = null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            bool isNew = mat == null;
            if (isNew)
            {
                mat = new Material(shader);
            }
            else
            {
                mat.shader = shader;
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.color = baseColor;
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);

            if (baseMap != null)
            {
                mat.SetTexture("_BaseMap", baseMap);
                mat.mainTexture = baseMap;
                if (tiling.HasValue)
                {
                    mat.SetTextureScale("_BaseMap", tiling.Value);
                    mat.mainTextureScale = tiling.Value;
                }
            }

            if (emissionColor.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor.Value);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }

            if (isNew)
            {
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                EditorUtility.SetDirty(mat);
            }

            return mat;
        }

        private static Material SaveTransparentUnlitMaterial(string assetPath, Color baseColor, Texture2D baseMap)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Transparent");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            bool isNew = mat == null;
            if (isNew)
            {
                mat = new Material(shader);
            }
            else
            {
                mat.shader = shader;
            }

            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;

            mat.SetColor("_BaseColor", baseColor);
            mat.color = baseColor;
            if (baseMap != null)
            {
                mat.SetTexture("_BaseMap", baseMap);
                mat.mainTexture = baseMap;
            }

            if (isNew)
            {
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                EditorUtility.SetDirty(mat);
            }

            return mat;
        }

        // =========================================================================
        // 4. 实体与特效 Prefab 生成
        // =========================================================================

        private static void CreatePlayerPrefab(MaterialBundle mats)
        {
            var root = new GameObject("Player_Scout");
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.42f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;
            cc.slopeLimit = 45f;

            GameObject body = CreateVisualPrimitive(PrimitiveType.Capsule, "Body", root.transform, new Vector3(0f, 0.9f, 0f), new Vector3(0.8f, 0.9f, 0.8f), mats.PlayerBody);
            CreateVisualPrimitive(PrimitiveType.Cube, "Visor", root.transform, new Vector3(0f, 1.38f, 0.30f), new Vector3(0.52f, 0.18f, 0.24f), mats.PlayerVisor);

            EntityView view = root.AddComponent<EntityView>();
            view.ConfigureVisuals(
                cc,
                new[] { body.GetComponent<Renderer>() },
                mats.Highlight,
                null,
                null);

            SavePrefabAndDestroy(root, $"{PrefabsDir}/Player_Scout.prefab");
        }

        private static void CreateCratePrefab(MaterialBundle mats)
        {
            var root = new GameObject("Interact_Crate");
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(1.25f, 0.85f, 0.85f);
            col.center = new Vector3(0f, 0.425f, 0f);

            GameObject baseBox = CreateVisualPrimitive(PrimitiveType.Cube, "Base", root.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.2f, 0.68f, 0.8f), mats.Crate);

            // 状态节点：关闭态箱盖
            var stateClosed = new GameObject("State_Closed");
            stateClosed.transform.SetParent(root.transform, false);
            GameObject closedLid = CreateVisualPrimitive(PrimitiveType.Cube, "LidClosed", stateClosed.transform, new Vector3(0f, 0.74f, 0f), new Vector3(1.26f, 0.14f, 0.86f), mats.CrateLid);

            // 状态节点：开启态掀起箱盖
            var stateOpened = new GameObject("State_Opened");
            stateOpened.transform.SetParent(root.transform, false);
            GameObject openedLid = CreateVisualPrimitive(PrimitiveType.Cube, "LidOpened", stateOpened.transform, new Vector3(0f, 1.02f, -0.44f), new Vector3(1.26f, 0.14f, 0.86f), mats.CrateLid);
            openedLid.transform.localRotation = Quaternion.Euler(-72f, 0f, 0f);
            stateOpened.SetActive(false);

            GameObject ring = CreateHighlightRing(root.transform, 1.85f, mats.RingVfx);

            EntityView view = root.AddComponent<EntityView>();
            view.ConfigureVisuals(
                null,
                new[] { baseBox.GetComponent<Renderer>(), closedLid.GetComponent<Renderer>(), openedLid.GetComponent<Renderer>() },
                mats.Highlight,
                ring,
                new List<EntityView.VisualStateEntry>
                {
                    new EntityView.VisualStateEntry { stateName = "closed", target = stateClosed },
                    new EntityView.VisualStateEntry { stateName = "opened", target = stateOpened },
                });

            SavePrefabAndDestroy(root, $"{PrefabsDir}/Interact_Crate.prefab");
        }

        private static void CreateTerminalPrefab(MaterialBundle mats)
        {
            var root = new GameObject("Interact_Terminal");
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.95f, 1.65f, 0.75f);
            col.center = new Vector3(0f, 0.825f, 0f);

            GameObject pillar = CreateVisualPrimitive(PrimitiveType.Cube, "ConsoleBody", root.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.85f, 1.5f, 0.62f), mats.Terminal);
            GameObject screen = CreateVisualPrimitive(PrimitiveType.Cube, "Screen", root.transform, new Vector3(0f, 1.15f, 0.32f), new Vector3(0.65f, 0.42f, 0.06f), mats.Cover);

            var stateOff = new GameObject("State_Off");
            stateOff.transform.SetParent(root.transform, false);
            CreateVisualPrimitive(PrimitiveType.Sphere, "BeaconOff", stateOff.transform, new Vector3(0f, 1.66f, 0f), new Vector3(0.28f, 0.28f, 0.28f), mats.TerminalOff);

            var stateOn = new GameObject("State_On");
            stateOn.transform.SetParent(root.transform, false);
            CreateVisualPrimitive(PrimitiveType.Sphere, "BeaconOn", stateOn.transform, new Vector3(0f, 1.66f, 0f), new Vector3(0.28f, 0.28f, 0.28f), mats.TerminalOn);
            stateOn.SetActive(false);

            GameObject ring = CreateHighlightRing(root.transform, 1.65f, mats.RingVfx);

            EntityView view = root.AddComponent<EntityView>();
            view.ConfigureVisuals(
                null,
                new[] { pillar.GetComponent<Renderer>(), screen.GetComponent<Renderer>() },
                mats.Highlight,
                ring,
                new List<EntityView.VisualStateEntry>
                {
                    new EntityView.VisualStateEntry { stateName = "off", target = stateOff },
                    new EntityView.VisualStateEntry { stateName = "on", target = stateOn },
                });

            SavePrefabAndDestroy(root, $"{PrefabsDir}/Interact_Terminal.prefab");
        }

        private static void CreatePickupPrefab(MaterialBundle mats)
        {
            var root = new GameObject("Interact_Pickup");

            var stateActive = new GameObject("State_Active");
            stateActive.transform.SetParent(root.transform, false);
            GameObject core = CreateVisualPrimitive(PrimitiveType.Cube, "ItemMesh", stateActive.transform, new Vector3(0f, 0.35f, 0f), new Vector3(0.45f, 0.26f, 0.58f), mats.Pickup);
            core.transform.localRotation = Quaternion.Euler(0f, 25f, 0f);

            var stateCollected = new GameObject("State_Collected");
            stateCollected.transform.SetParent(root.transform, false);
            stateCollected.SetActive(false);

            GameObject ring = CreateHighlightRing(root.transform, 1.25f, mats.RingVfx);

            EntityView view = root.AddComponent<EntityView>();
            view.ConfigureVisuals(
                null,
                new[] { core.GetComponent<Renderer>() },
                mats.Highlight,
                ring,
                new List<EntityView.VisualStateEntry>
                {
                    new EntityView.VisualStateEntry { stateName = "active", target = stateActive },
                    new EntityView.VisualStateEntry { stateName = "collected", target = stateCollected },
                });

            SavePrefabAndDestroy(root, $"{PrefabsDir}/Interact_Pickup.prefab");
        }

        private static void CreateVfxInteractPingPrefab(MaterialBundle mats)
        {
            var root = new GameObject("Vfx_InteractPing");
            ParticleSystem ps = root.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.duration = 0.55f;
            main.loop = false;
            main.playOnAwake = true;
            main.startLifetime = 0.45f;
            main.startSpeed = 0f;
            main.startSize = 0.85f;
            main.startColor = new Color(0.30f, 0.95f, 1.0f, 0.95f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

            var shape = ps.shape;
            shape.enabled = false;

            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 2.6f));

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.35f, 0.95f, 1f), 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = grad;

            var psRenderer = root.GetComponent<ParticleSystemRenderer>();
            psRenderer.renderMode = ParticleSystemRenderMode.HorizontalBillboard;
            psRenderer.sharedMaterial = mats.RingVfx;

            SavePrefabAndDestroy(root, $"{PrefabsDir}/Vfx_InteractPing.prefab");
        }

        // =========================================================================
        // 5. HUD UI Prefab 生成
        // =========================================================================

        private static void CreateInteractHudPrefab(Sprite whiteSprite)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            var root = new GameObject("UI_InteractHud", typeof(RectTransform));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            StretchFull(rootRect);

            var entries = new List<UIViewBinder.Entry>();

            // --- 交互提示卡片（屏幕中下方） ---
            GameObject promptRoot = CreatePanelBox("PromptRoot", root.transform, whiteSprite, new Color(0.08f, 0.11f, 0.15f, 0.86f));
            RectTransform promptRect = promptRoot.GetComponent<RectTransform>();
            promptRect.anchorMin = new Vector2(0.5f, 0.20f);
            promptRect.anchorMax = new Vector2(0.5f, 0.20f);
            promptRect.pivot = new Vector2(0.5f, 0.5f);
            promptRect.sizeDelta = new Vector2(360f, 82f);
            promptRect.anchoredPosition = Vector2.zero;

            GameObject keyBadge = CreatePanelBox("KeyBadge", promptRoot.transform, whiteSprite, new Color(0.95f, 0.78f, 0.18f, 1f));
            RectTransform keyBadgeRect = keyBadge.GetComponent<RectTransform>();
            keyBadgeRect.anchorMin = new Vector2(0f, 0.5f);
            keyBadgeRect.anchorMax = new Vector2(0f, 0.5f);
            keyBadgeRect.pivot = new Vector2(0f, 0.5f);
            keyBadgeRect.sizeDelta = new Vector2(52f, 44f);
            keyBadgeRect.anchoredPosition = new Vector2(18f, 6f);

            Text promptKeyText = CreateUiText("PromptKeyText", keyBadge.transform, font, "F", 24, TextAnchor.MiddleCenter, new Color(0.08f, 0.10f, 0.12f, 1f));
            StretchFull(promptKeyText.rectTransform);

            Text promptLabelText = CreateUiText("PromptLabelText", promptRoot.transform, font, "交互目标", 22, TextAnchor.MiddleLeft, Color.white);
            promptLabelText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            promptLabelText.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            promptLabelText.rectTransform.pivot = new Vector2(0f, 0.5f);
            promptLabelText.rectTransform.offsetMin = new Vector2(84f, -14f);
            promptLabelText.rectTransform.offsetMax = new Vector2(-16f, 26f);

            GameObject progressRoot = CreatePanelBox("ProgressRoot", promptRoot.transform, whiteSprite, new Color(0.20f, 0.24f, 0.30f, 0.95f));
            RectTransform progressRootRect = progressRoot.GetComponent<RectTransform>();
            progressRootRect.anchorMin = new Vector2(0f, 0f);
            progressRootRect.anchorMax = new Vector2(1f, 0f);
            progressRootRect.pivot = new Vector2(0.5f, 0f);
            progressRootRect.offsetMin = new Vector2(18f, 10f);
            progressRootRect.offsetMax = new Vector2(-18f, 22f);

            Image progressFill = CreateFilledBar("ProgressFill", progressRoot.transform, whiteSprite, new Color(0.26f, 0.88f, 0.96f, 1f));
            progressFill.fillAmount = 0f;
            progressRoot.SetActive(false);
            promptRoot.SetActive(false);

            // --- 体力条（屏幕左下角） ---
            GameObject staminaRoot = CreatePanelBox("StaminaRoot", root.transform, whiteSprite, new Color(0.08f, 0.11f, 0.15f, 0.82f));
            RectTransform staminaRect = staminaRoot.GetComponent<RectTransform>();
            staminaRect.anchorMin = new Vector2(0f, 0f);
            staminaRect.anchorMax = new Vector2(0f, 0f);
            staminaRect.pivot = new Vector2(0f, 0f);
            staminaRect.sizeDelta = new Vector2(280f, 54f);
            staminaRect.anchoredPosition = new Vector2(36f, 36f);

            Text staminaText = CreateUiText("StaminaText", staminaRoot.transform, font, "体力 100 / 100", 16, TextAnchor.MiddleLeft, new Color(0.90f, 0.94f, 0.98f, 1f));
            staminaText.rectTransform.anchorMin = new Vector2(0f, 1f);
            staminaText.rectTransform.anchorMax = new Vector2(1f, 1f);
            staminaText.rectTransform.pivot = new Vector2(0.5f, 1f);
            staminaText.rectTransform.offsetMin = new Vector2(14f, -26f);
            staminaText.rectTransform.offsetMax = new Vector2(-14f, -4f);

            GameObject staminaBg = CreatePanelBox("StaminaBarBg", staminaRoot.transform, whiteSprite, new Color(0.20f, 0.24f, 0.30f, 0.95f));
            RectTransform staminaBgRect = staminaBg.GetComponent<RectTransform>();
            staminaBgRect.anchorMin = new Vector2(0f, 0f);
            staminaBgRect.anchorMax = new Vector2(1f, 0f);
            staminaBgRect.pivot = new Vector2(0.5f, 0f);
            staminaBgRect.offsetMin = new Vector2(14f, 10f);
            staminaBgRect.offsetMax = new Vector2(-14f, 22f);

            Image staminaFill = CreateFilledBar("StaminaFill", staminaBg.transform, whiteSprite, new Color(0.24f, 0.84f, 0.48f, 1f));
            staminaFill.fillAmount = 1f;

            // --- 顶部 Toast 反馈提示条 ---
            GameObject toastRoot = CreatePanelBox("ToastRoot", root.transform, whiteSprite, new Color(0.08f, 0.14f, 0.18f, 0.88f));
            RectTransform toastRect = toastRoot.GetComponent<RectTransform>();
            toastRect.anchorMin = new Vector2(0.5f, 1f);
            toastRect.anchorMax = new Vector2(0.5f, 1f);
            toastRect.pivot = new Vector2(0.5f, 1f);
            toastRect.sizeDelta = new Vector2(520f, 48f);
            toastRect.anchoredPosition = new Vector2(0f, -34f);

            Text toastText = CreateUiText("ToastText", toastRoot.transform, font, "", 20, TextAnchor.MiddleCenter, new Color(0.86f, 0.98f, 1f, 1f));
            StretchFull(toastText.rectTransform);
            toastRoot.SetActive(false);

            // 绑定控件到 UIViewBinder
            entries.Add(new UIViewBinder.Entry { key = "PromptRoot", target = promptRoot });
            entries.Add(new UIViewBinder.Entry { key = "PromptKeyText", target = promptKeyText });
            entries.Add(new UIViewBinder.Entry { key = "PromptLabelText", target = promptLabelText });
            entries.Add(new UIViewBinder.Entry { key = "ProgressRoot", target = progressRoot });
            entries.Add(new UIViewBinder.Entry { key = "ProgressFill", target = progressFill });
            entries.Add(new UIViewBinder.Entry { key = "StaminaRoot", target = staminaRoot });
            entries.Add(new UIViewBinder.Entry { key = "StaminaFill", target = staminaFill });
            entries.Add(new UIViewBinder.Entry { key = "StaminaText", target = staminaText });
            entries.Add(new UIViewBinder.Entry { key = "ToastRoot", target = toastRoot });
            entries.Add(new UIViewBinder.Entry { key = "ToastText", target = toastText });

            UIViewBinder binder = root.AddComponent<UIViewBinder>();
            binder.SetEntries(entries);

            SavePrefabAndDestroy(root, $"{UiPrefabsDir}/UI_InteractHud.prefab");
        }

        // =========================================================================
        // 6. 白盒测试场景生成
        // =========================================================================

        private static void CreateWhiteboxScene(MaterialBundle mats)
        {
            string previousScenePath = SceneManager.GetActiveScene().path;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 主相机（2.5D 俯视角初始位姿）
            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            Camera cam = cameraGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.13f, 0.17f, 1f);
            cam.fieldOfView = 45f;
            cameraGo.AddComponent<AudioListener>();
            cameraGo.transform.position = new Vector3(0f, 14f, -10f);
            cameraGo.transform.LookAt(Vector3.zero);

            // 主平行光
            var lightGo = new GameObject("Directional Light");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1.0f, 0.96f, 0.90f);
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var arenaRoot = new GameObject("[ArenaWhitebox]");

            // 40m x 40m 网格地面
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground_40x40";
            ground.transform.SetParent(arenaRoot.transform, false);
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(4f, 1f, 4f);
            ground.GetComponent<Renderer>().sharedMaterial = mats.GridFloor;

            // 四周 40m 围墙
            CreateArenaCube("Wall_North", arenaRoot.transform, new Vector3(0f, 1.5f, 20f), new Vector3(41f, 3f, 1f), mats.Wall);
            CreateArenaCube("Wall_South", arenaRoot.transform, new Vector3(0f, 1.5f, -20f), new Vector3(41f, 3f, 1f), mats.Wall);
            CreateArenaCube("Wall_East", arenaRoot.transform, new Vector3(20f, 1.5f, 0f), new Vector3(1f, 3f, 40f), mats.Wall);
            CreateArenaCube("Wall_West", arenaRoot.transform, new Vector3(-20f, 1.5f, 0f), new Vector3(1f, 3f, 40f), mats.Wall);

            // 掩体柱（避开玩家出生点 (0,0,0) 与 whitebox_level_config.lua 中交互物坐标）
            CreateArenaCube("Cover_NW", arenaRoot.transform, new Vector3(-7f, 1.0f, 7f), new Vector3(3.0f, 2.0f, 1.2f), mats.Cover);
            CreateArenaCube("Cover_NE", arenaRoot.transform, new Vector3(7f, 1.0f, 7f), new Vector3(3.0f, 2.0f, 1.2f), mats.Cover);
            CreateArenaCube("Cover_SW", arenaRoot.transform, new Vector3(-7f, 1.0f, -7f), new Vector3(1.2f, 2.0f, 3.0f), mats.Cover);
            CreateArenaCube("Cover_SE", arenaRoot.transform, new Vector3(7f, 1.0f, -7f), new Vector3(1.2f, 2.0f, 3.0f), mats.Cover);
            CreateArenaCube("Cover_North", arenaRoot.transform, new Vector3(0f, 1.0f, 12f), new Vector3(5.0f, 2.0f, 1.2f), mats.Cover);
            CreateArenaCube("Cover_West", arenaRoot.transform, new Vector3(-12f, 1.0f, 0f), new Vector3(1.2f, 2.0f, 5.0f), mats.Cover);
            CreateArenaCube("Cover_East", arenaRoot.transform, new Vector3(12f, 1.0f, 0f), new Vector3(1.2f, 2.0f, 5.0f), mats.Cover);

            EditorSceneManager.SaveScene(scene, WhiteboxScenePath);

            // 将 Boot.unity 与 Raid_Whitebox.unity 同步写入 EditorBuildSettings.scenes
            var buildScenes = new List<EditorBuildSettingsScene>();
            if (File.Exists(BootScenePath))
            {
                buildScenes.Add(new EditorBuildSettingsScene(BootScenePath, true));
            }
            buildScenes.Add(new EditorBuildSettingsScene(WhiteboxScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();

            // 交互式编辑器下恢复生成前已打开的场景，减少对工作流的干扰
            if (!Application.isBatchMode && !string.IsNullOrEmpty(previousScenePath) && File.Exists(previousScenePath) && previousScenePath != WhiteboxScenePath)
            {
                EditorSceneManager.OpenScene(previousScenePath, OpenSceneMode.Single);
            }
        }

        // =========================================================================
        // 辅助方法
        // =========================================================================

        private static GameObject CreateVisualPrimitive(
            PrimitiveType type,
            string name,
            Transform parent,
            Vector3 localPos,
            Vector3 localScale,
            Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;

            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                UnityEngine.Object.DestroyImmediate(col);
            }

            Renderer rend = go.GetComponent<Renderer>();
            if (rend != null && material != null)
            {
                rend.sharedMaterial = material;
            }

            return go;
        }

        private static GameObject CreateHighlightRing(Transform parent, float diameter, Material ringMat)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            ring.name = "HighlightRing";
            ring.transform.SetParent(parent, false);
            ring.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ring.transform.localScale = new Vector3(diameter, diameter, 1f);

            Collider col = ring.GetComponent<Collider>();
            if (col != null)
            {
                UnityEngine.Object.DestroyImmediate(col);
            }

            Renderer rend = ring.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.sharedMaterial = ringMat;
                rend.shadowCastingMode = ShadowCastingMode.Off;
                rend.receiveShadows = false;
            }

            ring.SetActive(false);
            return ring;
        }

        private static void CreateArenaCube(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.isStatic = true;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static GameObject CreatePanelBox(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return go;
        }

        private static Image CreateFilledBar(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Text CreateUiText(string name, Transform parent, Font font, string content, int fontSize, TextAnchor align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text txt = go.GetComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.color = color;
            txt.raycastTarget = false;
            return txt;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SavePrefabAndDestroy(GameObject root, string assetPath)
        {
            PrefabUtility.SaveAsPrefabAsset(root, assetPath);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void EnsureDirectory(string assetPath)
        {
            if (!Directory.Exists(assetPath))
            {
                Directory.CreateDirectory(assetPath);
            }
        }
    }
}
