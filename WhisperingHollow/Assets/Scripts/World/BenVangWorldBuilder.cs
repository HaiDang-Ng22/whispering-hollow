using System.Collections.Generic;
using UnityEngine;
using BenVang.Core;
using BenVang.Interaction;
using BenVang.Player;
using BenVang.Gameplay;
using BenVang.AI;

namespace BenVang.World
{
    public sealed class BenVangWorldBuilder : MonoBehaviour
    {
        public bool IsDoorOpen { get; private set; }
        public bool AreStationLightsOn { get; private set; } = true;

        private Material wood, darkWood, waterMat, reedMat, wallMat, plankLight, zincMat, paperMat, enamelMat, redPaint, warmMat, coldMat, clothMat;
        private readonly List<Light> stationLights = new List<Light>();
        private Transform doorHinge;
        private Coroutine doorRoutine;

        public Transform WaterMeshTransform { get; private set; }
        public Transform WallGaugeMarker { get; private set; }
        public BoatController Boat { get; private set; }
        public EntityAIController Entity { get; private set; }

        public void BuildWorld(PlayerInteractor interactor, WaterLevelController waterController)
        {
            BuildMaterials();
            SetupEnvironment();
            BuildTerrainAndCanal();
            BuildStationInterior(interactor);
            BuildOldPierAndKiosk(interactor, waterController);
            BuildSecondaryPierAndSluice(interactor, waterController);
            BuildRachTramAndAbandonedHut(interactor, waterController);
            BuildDeepFloodedForest(interactor);
            BuildFinalLanding(interactor);
            BuildBoat();
            BuildEntity();
        }

        private void BuildMaterials()
        {
            wood = Mat("Gỗ ngâm", new Color(0.19f, 0.13f, 0.09f));
            darkWood = Mat("Gỗ đen", new Color(0.075f, 0.065f, 0.055f));
            waterMat = Mat("Nước kênh phản ánh trăng", new Color(0.045f, 0.12f, 0.14f));
            waterMat.SetFloat("_Metallic", 0.42f);
            waterMat.SetFloat("_Glossiness", 0.88f);
            reedMat = Mat("Lau sậy", new Color(0.11f, 0.19f, 0.13f));
            wallMat = Mat("Vách gỗ", new Color(0.22f, 0.18f, 0.13f));
            plankLight = Mat("Ván dầu mật ong", new Color(0.30f, 0.205f, 0.125f));
            zincMat = Mat("Tôn cũ", new Color(0.19f, 0.235f, 0.22f));
            zincMat.SetFloat("_Metallic", 0.28f);
            paperMat = Mat("Giấy ngà", new Color(0.65f, 0.53f, 0.35f));
            enamelMat = Mat("Men trắng ngà", new Color(0.62f, 0.67f, 0.61f));
            redPaint = Mat("Sơn đỏ phai", new Color(0.36f, 0.12f, 0.075f));
            warmMat = Mat("Đèn dầu", new Color(1f, 0.76f, 0.52f), true);
            coldMat = Mat("Ánh trăng", new Color(0.15f, 0.35f, 0.42f), true);
            clothMat = Mat("Áo bà ba", new Color(0.065f, 0.075f, 0.071f));

            var grain = MakeWoodGrain();
            wood.mainTexture = grain;
            darkWood.mainTexture = grain;
            wallMat.mainTexture = grain;
            plankLight.mainTexture = grain;
        }

        private Material Mat(string n, Color c, bool glow = false)
        {
            var s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            var m = new Material(s) { name = n, color = c };
            if (glow)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * 1.35f);
            }
            return m;
        }

        private Texture2D MakeWoodGrain()
        {
            const int w = 128, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false)
            {
                name = "Vân gỗ",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float grain = Mathf.Sin(y * 0.92f + Mathf.Sin(y * 0.21f) * 1.6f) * 0.075f + Mathf.Sin(y * 2.9f + x * 0.025f) * 0.025f;
                    float knot = Mathf.Exp(-Mathf.Pow((x - 82f) / 8f, 2) - Mathf.Pow((y - 31f) / 5f, 2)) * 0.11f;
                    float n = 0.88f + grain - knot + Mathf.PerlinNoise(x * 0.12f, y * 0.18f) * 0.055f;
                    tex.SetPixel(x, y, new Color(n, n * 0.99f, n * 0.96f, 1f));
                }
            }
            tex.Apply(false, true);
            return tex;
        }

        private void SetupEnvironment()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.038f, 0.058f, 0.065f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.018f, 0.034f, 0.038f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.024f;

            var sun = new GameObject("Trăng sau mây").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(0.34f, 0.46f, 0.52f);
            sun.intensity = 0.20f;
            sun.transform.rotation = Quaternion.Euler(34f, -28f, 0f);

            var sky = Shader.Find("Skybox/Procedural");
            if (sky != null)
            {
                RenderSettings.skybox = new Material(sky);
                RenderSettings.skybox.SetColor("_SkyTint", new Color(0.10f, 0.15f, 0.22f));
                RenderSettings.skybox.SetColor("_GroundColor", new Color(0.025f, 0.04f, 0.055f));
                RenderSettings.skybox.SetFloat("_AtmosphereThickness", 1.15f);
                RenderSettings.skybox.SetFloat("_Exposure", 0.55f);
            }

            var moon = Sphere("Trăng khuya", new Vector3(-12f, 32f, 82f), 9f, coldMat);
            var mm = Mat("Mặt trăng ngà", new Color(0.62f, 0.69f, 0.72f), true);
            mm.SetColor("_EmissionColor", new Color(0.26f, 0.31f, 0.34f));
            moon.GetComponent<Renderer>().material = mm;

            var ml = new GameObject("Quầng trăng").AddComponent<Light>();
            ml.type = LightType.Point;
            ml.color = new Color(0.34f, 0.45f, 0.56f);
            ml.intensity = 1.2f;
            ml.range = 60f;
            ml.transform.position = moon.transform.position;

            var clouds = new GameObject("Mây thấp trôi qua trăng").transform;
            var cloudMat = Mat("Mây bạc mờ", new Color(0.24f, 0.30f, 0.37f));
            for (int i = 0; i < 8; i++)
            {
                var c = Sphere("Dải mây", new Vector3(-18f + i * 5.5f, 22f + Random.Range(-2f, 3f), 32f + i * 7f), 1f, cloudMat);
                c.transform.localScale = new Vector3(11f, 1.0f, 3.2f);
                c.transform.SetParent(clouds, true);
                Destroy(c.GetComponent<Collider>());
            }
            clouds.gameObject.AddComponent<CloudDrift>();
        }

        private void BuildTerrainAndCanal()
        {
            // Mud bed spanning full 7-zone length (-6 to 78)
            Box("Nền bùn Đồng Tháp Mười", new Vector3(0f, -0.82f, 36f), new Vector3(32f, 0.55f, 88f), darkWood);

            // Animated water plane
            const int nx = 44, nz = 150;
            var mesh = new Mesh { name = "Mặt nước rạch đêm" };
            var v = new Vector3[(nx + 1) * (nz + 1)];
            var uv = new Vector2[v.Length];
            var ix = new int[nx * nz * 6];
            for (int z = 0; z <= nz; z++)
            {
                for (int x = 0; x <= nx; x++)
                {
                    int i = z * (nx + 1) + x;
                    v[i] = new Vector3(-9.5f + 19f * x / nx, 0f, -4f + 82f * z / nz);
                    uv[i] = new Vector2(x / (float)nx * 4f, z / (float)nz * 18f);
                }
            }
            int t = 0;
            for (int z = 0; z < nz; z++)
            {
                for (int x = 0; x < nx; x++)
                {
                    int a = z * (nx + 1) + x;
                    ix[t++] = a; ix[t++] = a + nx + 1; ix[t++] = a + 1;
                    ix[t++] = a + 1; ix[t++] = a + nx + 1; ix[t++] = a + nx + 2;
                }
            }
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.triangles = ix;
            mesh.RecalculateNormals();

            var waterGo = new GameObject("Mặt nước gợn và phản chiếu trăng");
            waterGo.transform.position = new Vector3(0f, -0.24f, 0f);
            waterGo.AddComponent<MeshFilter>().sharedMesh = mesh;
            waterGo.AddComponent<MeshRenderer>().sharedMaterial = waterMat;
            waterGo.AddComponent<WaterSurface>();
            WaterMeshTransform = waterGo.transform;

            // Riverbanks & melaleuca trees along both sides
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 23; i++)
                {
                    float z = -2f + i * 3.4f;
                    float x = side * Random.Range(6.4f, 10.6f);
                    var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.name = "Tràm ven rạch";
                    trunk.transform.position = new Vector3(x, Random.Range(2.4f, 4.0f), z);
                    trunk.transform.localScale = new Vector3(0.23f, Random.Range(2.4f, 4.1f), 0.23f);
                    trunk.GetComponent<Renderer>().material = darkWood;
                    for (int b = 0; b < 2; b++)
                    {
                        var branch = Box("Cành tràm",
                            new Vector3(x + Random.Range(-0.7f, 0.7f), trunk.transform.position.y + Random.Range(0.4f, 1.8f), z + Random.Range(-0.4f, 0.4f)),
                            new Vector3(0.08f, 0.08f, Random.Range(1.1f, 1.8f)), wood);
                        branch.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 180f), Random.Range(-32f, 32f));
                        Destroy(branch.GetComponent<Collider>());
                    }
                }
            }

            // Scatter non-colliding reed stalks along banks
            for (int x = -11; x <= 11; x += 2)
            {
                if (Mathf.Abs(x) < 5) continue;
                for (int z = -2; z < 72; z += 3)
                {
                    if (Random.value > 0.25f)
                    {
                        SpawnReed(new Vector3(x + Random.Range(-0.4f, 0.4f), -0.15f, z + Random.Range(-0.9f, 0.9f)));
                    }
                }
            }
        }

        private void BuildStationInterior(PlayerInteractor interactor)
        {
            // Raised floor & stilts
            Box("Sàn gỗ trạm", new Vector3(0f, 0f, -1f), new Vector3(7f, 0.3f, 6f), darkWood);
            for (int i = -7; i <= 7; i++)
                Box("Ván sàn xẻ", new Vector3(i * 0.43f, 0.17f, -1f), new Vector3(0.405f, 0.035f, 5.72f), i % 3 == 0 ? plankLight : wood);
            foreach (float x in new[] { -3.05f, 3.05f })
                foreach (float z in new[] { -3.35f, 1.35f })
                    Box("Cột kê sàn", new Vector3(x, -0.31f, z), new Vector3(0.24f, 0.86f, 0.24f), darkWood);

            // Plank walls
            for (int row = 0; row < 12; row++)
            {
                float y = 0.29f + row * 0.235f;
                Material m = row % 3 == 0 ? plankLight : wallMat;
                Box("Ván vách sau", new Vector3(0f, y, -3.82f), new Vector3(6.82f, 0.22f, 0.15f), m);
                Box("Ván vách trái", new Vector3(-3.4f, y, -1.05f), new Vector3(0.15f, 0.22f, 5.35f), m);
                if (y < 1.12f || y > 2.46f)
                    Box("Ván vách cửa sổ", new Vector3(3.4f, y, -1.05f), new Vector3(0.15f, 0.22f, 5.35f), m);
            }
            foreach (float x in new[] { -3.38f, 3.38f }) Box("Trụ góc nhà", new Vector3(x, 1.68f, -3.78f), new Vector3(0.24f, 3.15f, 0.24f), darkWood);
            foreach (float z in new[] { -3.72f, 1.55f }) Box("Trụ hiên", new Vector3(-3.38f, 1.6f, z), new Vector3(0.24f, 3f, 0.24f), darkWood);
            Box("Đà ngang sau", new Vector3(0f, 3.08f, -3.77f), new Vector3(7f, 0.2f, 0.25f), darkWood);
            Box("Đà ngang hiên", new Vector3(0f, 2.96f, 1.58f), new Vector3(7f, 0.22f, 0.25f), darkWood);

            // Louvered side window
            float wx = 3.31f, wz = -1.03f;
            Box("Bậu cửa sổ", new Vector3(wx, 1.17f, wz), new Vector3(0.28f, 0.12f, 2.05f), plankLight);
            Box("Thanh trên cửa sổ", new Vector3(wx, 2.46f, wz), new Vector3(0.28f, 0.12f, 2.05f), plankLight);
            for (int i = -3; i <= 3; i++) Box("Chấn song cửa", new Vector3(3.24f, 1.82f, wz + i * 0.25f), new Vector3(0.08f, 1.12f, 0.055f), wood);

            // Pitched zinc roof
            var leftRoof = Box("Mái tôn trái", new Vector3(-1.83f, 3.39f, -1.05f), new Vector3(4.02f, 0.12f, 6.65f), zincMat);
            leftRoof.transform.rotation = Quaternion.Euler(0f, 0f, 10f);
            var rightRoof = Box("Mái tôn phải", new Vector3(1.83f, 3.39f, -1.05f), new Vector3(4.02f, 0.12f, 6.65f), zincMat);
            rightRoof.transform.rotation = Quaternion.Euler(0f, 0f, -10f);
            Box("Đòn nóc", new Vector3(0f, 3.73f, -1.05f), new Vector3(0.2f, 0.2f, 6.5f), darkWood);

            // Duty desk + props
            Vector3 desk = new Vector3(-1.05f, 0f, -2.32f);
            Box("Mặt bàn trực", desk + new Vector3(0f, 0.79f, 0f), new Vector3(2.55f, 0.14f, 1.18f), plankLight);
            foreach (float x in new[] { -1.08f, 1.08f })
                foreach (float z in new[] { -0.43f, 0.43f })
                    Box("Chân bàn", desk + new Vector3(x, 0.40f, z), new Vector3(0.13f, 0.76f, 0.13f), darkWood);

            Vector3 radioPos = new Vector3(-1.05f, 1.17f, -2.32f);
            var radioBody = Box("Vỏ máy radio gỗ", radioPos, new Vector3(0.92f, 0.55f, 0.53f), darkWood);
            Box("Mặt máy radio", radioPos + new Vector3(0f, 0f, -0.274f), new Vector3(0.82f, 0.43f, 0.025f), redPaint);
            Box("Kính tần số", radioPos + new Vector3(-0.13f, 0.10f, -0.306f), new Vector3(0.31f, 0.055f, 0.01f), warmMat);
            for (int i = 0; i < 7; i++) Box("Lưới loa", radioPos + new Vector3(-0.33f + i * 0.055f, -0.105f, -0.305f), new Vector3(0.018f, 0.15f, 0.014f), plankLight);
            var aerial = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            aerial.name = "Ăng-ten radio";
            aerial.transform.position = radioPos + new Vector3(0.35f, 0.39f, 0.08f);
            aerial.transform.localScale = new Vector3(0.018f, 0.33f, 0.018f);
            aerial.GetComponent<Renderer>().material = plankLight;

            var logObj = Box("Sổ bìa đỏ", desk + new Vector3(0.42f, 0.89f, 0.06f), new Vector3(0.57f, 0.07f, 0.42f), redPaint);
            Box("Trang sổ mở", desk + new Vector3(0.42f, 0.93f, 0.06f), new Vector3(0.52f, 0.018f, 0.37f), paperMat);
            var mapObj = Box("Bản đồ rạch", desk + new Vector3(1.0f, 0.88f, 0.27f), new Vector3(0.72f, 0.025f, 0.47f), paperMat);

            var cup = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cup.name = "Ca men trà";
            cup.transform.position = desk + new Vector3(-0.05f, 0.94f, -0.17f);
            cup.transform.localScale = new Vector3(0.18f, 0.13f, 0.18f);
            cup.GetComponent<Renderer>().material = enamelMat;

            var thermos = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            thermos.name = "Bình thủy";
            thermos.transform.position = desk + new Vector3(0.92f, 1.08f, -0.2f);
            thermos.transform.localScale = new Vector3(0.17f, 0.29f, 0.17f);
            thermos.GetComponent<Renderer>().material = redPaint;

            // Stool, mat & basket
            Vector3 stool = new Vector3(1.8f, 0f, -1.75f);
            Box("Mặt ghế đẩu", stool + new Vector3(0f, 0.62f, 0f), new Vector3(0.72f, 0.13f, 0.65f), plankLight);
            foreach (float x in new[] { -0.25f, 0.25f })
                foreach (float z in new[] { -0.21f, 0.21f })
                    Box("Chân ghế đẩu", stool + new Vector3(x, 0.31f, z), new Vector3(0.09f, 0.61f, 0.09f), darkWood);
            Box("Chiếu lát", new Vector3(2.35f, 0.19f, -3.05f), new Vector3(1.4f, 0.025f, 1.05f), paperMat);

            // Water gauge board on back wall with live marker
            Box("Bảng mực nước", new Vector3(1.75f, 1.95f, -3.68f), new Vector3(1.42f, 1.08f, 0.08f), darkWood);
            Box("Giấy ghi mực nước", new Vector3(1.75f, 1.95f, -3.625f), new Vector3(1.28f, 0.94f, 0.025f), paperMat);
            var marker = Box("Kim đo mực nước", new Vector3(1.35f, 1.94f, -3.59f), new Vector3(0.32f, 0.045f, 0.025f), redPaint);
            WallGaugeMarker = marker.transform;

            // Station lamps
            var wallLamp = Sphere("Đèn treo vách", new Vector3(0f, 2.47f, -3.35f), 0.13f, warmMat);
            AddToggleLight(wallLamp, warmMat.color, 6.0f, 2.1f);
            var deskLamp = Sphere("Đèn dầu bàn trực", new Vector3(-0.10f, 1.19f, -2.52f), 0.11f, warmMat);
            AddToggleLight(deskLamp, warmMat.color, 4.5f, 1.3f);

            // Swinging door
            doorHinge = new GameObject("Bản lề cửa nhà").transform;
            doorHinge.position = new Vector3(-1.35f, 0.15f, 1.7f);
            var doorLeaf = Box("Cửa gỗ ghép ván", doorHinge.position + new Vector3(1.0f, 0.95f, 0f), new Vector3(2f, 1.9f, 0.09f), wood);
            doorLeaf.transform.SetParent(doorHinge, true);
            var doorKnob = Sphere("Nắm cửa đồng", doorHinge.position + new Vector3(1.72f, 0.95f, -0.09f), 0.11f, warmMat);
            doorKnob.transform.SetParent(doorHinge, true);

            // Station lamp switch
            var switchBox = Box("Công tắc đèn", new Vector3(-2.95f, 1.35f, 1.47f), new Vector3(0.14f, 0.24f, 0.1f), enamelMat);

            // Wire IInteractable targets in Station
            AddInteractable(radioBody, interactor, "[E] Dò sóng vô tuyến", _ =>
            {
                GameManager.Instance.Radio.OpenRadioTuner();
            });

            AddInteractable(logObj, interactor, "[E] Đọc sổ trực mực nước", _ =>
            {
                GameManager.Instance.Journal.AddClue("clue_duty_log");
                GameEvents.RaiseNotification("SỔ TRỰC · 1998", "Ghi chú cũ bên lề: 'Đừng trả lời sóng 5.84 MHz sau nửa đêm.'", 5.2f);
            });

            AddInteractable(mapObj, interactor, "[E] Xem bản đồ Rạch Tràm", _ =>
            {
                GameManager.Instance.Journal.AddClue("clue_canal_map");
                GameManager.Instance.SetFlag("InspectedCanalMap");
                GameEvents.RaiseNotification("BẢN ĐỒ RẠCH TRÀM", "Có một nhánh rạch dẫn vào rừng tràm bị gạch bỏ bằng bút chì.", 5.2f);
            });

            AddInteractable(doorLeaf, interactor, "[E] Mở cửa trạm", _ =>
            {
                ToggleDoor();
            }, dynamicPrompt: () => IsDoorOpen ? "[E] Đóng cửa trạm" : "[E] Mở cửa trạm");

            AddInteractable(switchBox, interactor, "[E] Tắt đèn trạm", _ =>
            {
                SetStationLights(!AreStationLightsOn);
            }, dynamicPrompt: () => AreStationLightsOn ? "[E] Tắt đèn trạm" : "[E] Bật đèn trạm");
        }

        private void BuildOldPierAndKiosk(PlayerInteractor interactor, WaterLevelController waterController)
        {
            // Main pier planks (z = 2..12)
            for (int z = 2; z <= 12; z += 2)
                Box("Ván bến cũ", new Vector3(0f, -0.02f, z), new Vector3(4f, 0.2f, 1.8f), wood);
            for (int x = -2; x <= 2; x += 4)
                for (int z = 2; z < 13; z += 2)
                    Box("Cọc bến", new Vector3(x, -0.1f, z), new Vector3(0.22f, 1.3f, 0.22f), darkWood);

            // Low-lying mud plank path along pier edge (submerged during High Water!)
            var lowPath = Box("Lối bùn ven bến (ngập khi nước lớn)", new Vector3(-3.3f, -0.25f, 8.5f), new Vector3(2.2f, 0.14f, 7.5f), wood);
            waterController.RegisterHighWaterFloodedObject(lowPath);

            // Sunken luggage tag revealed ONLY when water is Low!
            var sunkenCrate = Box("Thẻ hành lý số 09 (dưới bậc bến)", new Vector3(-2.65f, -0.44f, 11.0f), new Vector3(0.45f, 0.22f, 0.45f), redPaint);
            waterController.RegisterLowWaterReveal(sunkenCrate);
            AddInteractable(sunkenCrate, interactor, "[E] Nhặt thẻ hành lý số 09", _ =>
            {
                GameManager.Instance.Journal.AddClue("clue_sunken_tag");
                sunkenCrate.SetActive(false);
            });

            // File box with Chuyến 17 Manifest
            var fileBox = Box("Hộp hồ sơ Chuyến 17", new Vector3(-1.7f, 0.48f, 8f), new Vector3(0.65f, 0.75f, 0.55f), darkWood);
            AddInteractable(fileBox, interactor, "[E] Đối chiếu danh sách Chuyến 17", _ =>
            {
                var gm = GameManager.Instance;
                gm.Journal.AddClue("clue_manifest_1988");
                gm.Journal.AddItem("item_manifest");
                gm.SetFlag("FoundManifest_1988");
                gm.RegisterCheckpoint("pier_manifest", new Vector3(-0.8f, 0.2f, 8.2f), 90f);
            });

            // Bà Sáu riverside kiosk (x = 6, z = 5)
            Box("Cầu ván sang hàng nước", new Vector3(2.9f, 0.02f, 5f), new Vector3(2.2f, 0.16f, 2.2f), wood);
            Box("Sàn hàng nước", new Vector3(6f, 0f, 5f), new Vector3(5f, 0.25f, 5f), wood);
            Box("Vách hàng nước", new Vector3(6f, 1.35f, 7.35f), new Vector3(5f, 2.7f, 0.2f), wallMat);
            Box("Mái hàng nước", new Vector3(6f, 2.85f, 5.8f), new Vector3(5.5f, 0.25f, 3.5f), darkWood);
            Box("Quầy hàng nước", new Vector3(5.1f, 0.8f, 5.6f), new Vector3(2.4f, 0.8f, 0.65f), wood);
            var kioskLamp = Sphere("Đèn dầu hàng nước", new Vector3(4.5f, 1.35f, 5.6f), 0.12f, warmMat);
            AddLight(kioskLamp, warmMat.color, 5.5f, 1.4f);

            var baSau = Capsule("Bà Sáu", new Vector3(6.4f, 0.9f, 4.4f), clothMat);
            Sphere("Khăn bà Sáu", new Vector3(6.4f, 1.75f, 4.4f), 0.26f, paperMat).transform.SetParent(baSau.transform, true);
            AddInteractable(baSau, interactor, "[E] Hỏi chuyện Bà Sáu", _ =>
            {
                GameManager.Instance.Dialogue.StartDialogue("dlg_basau_intro");
            });

            // Ông Tư Lẫm waiting by the side mooring post (x = -4.2, z = 11.2)
            Box("Sàn cọc Ông Tư Lẫm", new Vector3(-3.8f, -0.02f, 11.2f), new Vector3(2.6f, 0.2f, 2.6f), wood);
            var ongTu = Capsule("Ông Tư Lẫm", new Vector3(-4.1f, 0.9f, 11.5f), clothMat);
            Sphere("Nón lá Ông Tư", new Vector3(-4.1f, 1.8f, 11.5f), 0.34f, paperMat).transform.SetParent(ongTu.transform, true);
            var ongTuLamp = Sphere("Đèn bão Ông Tư", new Vector3(-3.5f, 0.95f, 11.2f), 0.11f, warmMat);
            AddLight(ongTuLamp, warmMat.color, 4.5f, 1.1f);
            AddInteractable(ongTu, interactor, "[E] Nói chuyện với Ông Tư Lẫm", _ =>
            {
                GameManager.Instance.Dialogue.StartDialogue("dlg_ongtu_intro");
            });
        }

        private void BuildSecondaryPierAndSluice(PlayerInteractor interactor, WaterLevelController waterController)
        {
            // Bến phụ Rạch Tràm (x = -4.5, z = 20.5)
            Box("Sàn Bến phụ", new Vector3(-4.2f, 0f, 20.5f), new Vector3(3.6f, 0.24f, 4.4f), wood);
            Box("Cọc bến phụ", new Vector3(-2.6f, 0.45f, 20.5f), new Vector3(0.22f, 1.5f, 0.22f), darkWood);
            var lantern = Sphere("Đèn cọc bến phụ", new Vector3(-2.6f, 1.25f, 20.5f), 0.12f, warmMat);
            AddLight(lantern, warmMat.color, 5f, 1.2f);

            // Water Sluice Valve (requires Hold E!) to cycle Low / Normal / High water
            var sluiceWheel = Box("Van điều tiết mực nước", new Vector3(-5.2f, 0.95f, 21.8f), new Vector3(0.55f, 0.95f, 0.55f), redPaint);
            AddInteractable(sluiceWheel, interactor, "[Giữ E] Xoay van mực nước", _ =>
            {
                waterController.CycleWaterLevelManual();
            }, hold: true, holdTime: 0.7f);

            // Hiding Reeds near secondary pier
            CreateHidingReedPatch("Bụi sậy ẩn nấp Bến phụ", new Vector3(-5.1f, 0.2f, 18.8f));
        }

        private void BuildRachTramAndAbandonedHut(PlayerInteractor interactor, WaterLevelController waterController)
        {
            // Channel markers
            for (int z = 16; z <= 58; z += 4)
            {
                Box("Cọc luồng trái", new Vector3(-3.8f, 0.25f, z), new Vector3(0.14f, 1.2f, 0.14f), wood);
                Box("Cọc luồng phải", new Vector3(3.8f, 0.25f, z), new Vector3(0.14f, 1.2f, 0.14f), wood);
            }

            // Abandoned Watchhouse in Rạch Tràm (x = +4.8, z = 34.5)
            Box("Sàn nhà bỏ hoang", new Vector3(5.0f, 0f, 34.5f), new Vector3(4.5f, 0.25f, 4.8f), darkWood);
            Box("Vách sau nhà bỏ hoang", new Vector3(7.1f, 1.35f, 34.5f), new Vector3(0.18f, 2.5f, 4.6f), wallMat);
            Box("Vách bên nhà bỏ hoang", new Vector3(5.0f, 1.35f, 36.7f), new Vector3(4.3f, 2.5f, 0.18f), wallMat);
            Box("Mái nhà bỏ hoang", new Vector3(5.0f, 2.7f, 34.5f), new Vector3(4.9f, 0.2f, 5.2f), darkWood);
            var hutLightObj = Sphere("Đèn le lói nhà hoang", new Vector3(4.2f, 1.4f, 33.2f), 0.10f, warmMat);
            AddLight(hutLightObj, warmMat.color, 4.5f, 0.9f);

            // Keeper's Diary (1988)
            var diaryObj = Box("Nhật ký người giữ trạm 1988", new Vector3(5.2f, 0.65f, 34.5f), new Vector3(0.55f, 0.55f, 0.45f), redPaint);
            AddInteractable(diaryObj, interactor, "[E] Đọc nhật ký người giữ trạm (1988)", _ =>
            {
                var gm = GameManager.Instance;
                gm.Journal.AddClue("clue_keeper_diary");
                gm.SetFlag("FoundKeeperDiary");
                gm.RegisterCheckpoint("rach_tram_hut", new Vector3(4.2f, 0.25f, 34.2f), 270f);
                GameEvents.RaiseNotification("NHẬT KÝ 1988", "“Tôi đã kéo thằng bé lên bờ, nhưng tên nó vẫn nằm trên sổ chuyến 17…”", 6f);
            });

            // Safe reed hiding patches in Rạch Tràm
            CreateHidingReedPatch("Bụi sậy Rạch Tràm 1", new Vector3(4.2f, 0.2f, 32.5f));
            CreateHidingReedPatch("Bụi sậy Rạch Tràm 2", new Vector3(-4.2f, 0.2f, 41.0f));

            // Walkable submerged plank path along canal edge (only open in Normal/Low water)
            var midPath = Box("Cầu ván thấp ven Rạch Tràm", new Vector3(4.4f, -0.16f, 27.5f), new Vector3(1.5f, 0.14f, 11f), wood);
            waterController.RegisterHighWaterFloodedObject(midPath);
        }

        private void BuildDeepFloodedForest(PlayerInteractor interactor)
        {
            // Small islet dock at Vùng ngập sâu (x = -4.6, z = 51.5)
            Box("Gò đất rừng tràm ngập", new Vector3(-4.8f, 0f, 51.5f), new Vector3(3.6f, 0.3f, 4.5f), darkWood);
            CreateHidingReedPatch("Bụi sậy Vùng ngập sâu", new Vector3(-5.2f, 0.2f, 53.2f));

            // Childhood sandal evidence (Memory clue)
            var sandalObj = Box("Chiếc dép trẻ con 1988", new Vector3(-4.7f, 0.26f, 51.2f), new Vector3(0.32f, 0.12f, 0.22f), redPaint);
            AddInteractable(sandalObj, interactor, "[E] Nhặt chiếc dép trẻ con", _ =>
            {
                var gm = GameManager.Instance;
                gm.Journal.AddClue("clue_child_sandal");
                gm.Journal.AddItem("item_child_sandal");
                gm.SetFlag("FoundChildToken");
                gm.RegisterCheckpoint("flooded_grove", new Vector3(-4.2f, 0.25f, 51.5f), 90f);
                GameEvents.RaiseNotification("KÝ ỨC ĐỨT ĐOẠN", "Vừa chạm vào chiếc dép, Phúc nhớ lại tiếng nước lạnh và bàn tay giữ chặt cổ tay mình năm 1988.", 6.5f);
            });
        }

        private void BuildFinalLanding(PlayerInteractor interactor)
        {
            // Bến cuối (z = 62..72)
            for (int z = 63; z <= 71; z += 2)
                Box("Ván Bến cuối", new Vector3(0f, -0.02f, z), new Vector3(5.2f, 0.25f, 1.9f), wood);

            Box("Miếu nhỏ Bến cuối", new Vector3(-3.8f, 1.5f, 68f), new Vector3(3f, 3f, 0.3f), wallMat);
            Box("Mái miếu", new Vector3(-3.8f, 3.1f, 68f), new Vector3(3.5f, 0.3f, 2.3f), darkWood);

            var endLamp = Sphere("Đèn dầu Bến cuối", new Vector3(2.1f, 2.0f, 68f), 0.19f, warmMat);
            AddLight(endLamp, warmMat.color, 8f, 2.2f);

            // Spectral Chuyến 17 Ferry waiting off the final pier
            var ghostFerry = Box("Chuyến đò số 17 (Bến cuối)", new Vector3(3.5f, -0.1f, 71.5f), new Vector3(2.2f, 0.5f, 4.6f), darkWood);
            var ferryLantern = Sphere("Đèn mũi Chuyến 17", new Vector3(3.5f, 0.55f, 69.5f), 0.15f, warmMat);
            AddLight(ferryLantern, warmMat.color, 5.5f, 1.3f);
            ferryLantern.transform.SetParent(ghostFerry.transform, true);

            var altar = Box("Bệ sổ chuyến cuối", new Vector3(0f, 0.65f, 70.5f), new Vector3(1.1f, 0.9f, 0.7f), darkWood);
            AddInteractable(altar, interactor, "[E] Đối diện Bến cuối · Chọn kết thúc", _ =>
            {
                var gm = GameManager.Instance;
                gm.SetChapter(ChapterId.Chapter6_BenCuoi);
                gm.SetState(GameState.Ending);
            });
        }

        private void BuildBoat()
        {
            var b = new GameObject("Xuồng ba lá · Chuyến 17");
            b.transform.position = new Vector3(0f, -0.2f, 13.3f);

            var hull = Box("Thân xuồng", b.transform.position + new Vector3(0f, 0.12f, 0f), new Vector3(1.45f, 0.36f, 3.2f), wood);
            hull.transform.SetParent(b.transform, true);
            var rim = Box("Mạn xuồng", b.transform.position + new Vector3(0f, 0.34f, -0.15f), new Vector3(1.75f, 0.14f, 2.6f), darkWood);
            rim.transform.SetParent(b.transform, true);
            var seat = Box("Ghế xuồng", b.transform.position + new Vector3(0f, 0.38f, -0.45f), new Vector3(1.1f, 0.12f, 0.3f), plankLight);
            seat.transform.SetParent(b.transform, true);

            var bowLamp = Sphere("Đèn mũi xuồng", b.transform.position + new Vector3(0f, 0.52f, 1.35f), 0.11f, warmMat);
            bowLamp.transform.SetParent(b.transform, true);
            var light = bowLamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = warmMat.color;
            light.range = 8.5f;
            light.intensity = 1.6f;

            Boat = b.AddComponent<BoatController>();
            Boat.Initialize(light);

            var boatProp = b.AddComponent<InteractableProp>();
            boatProp.Configure("[E] Lên xuồng ba lá", _ =>
            {
                var gm = GameManager.Instance;
                if (!gm.HasFlag("HeardSignal_2347"))
                {
                    GameEvents.RaiseNotification("CHƯA RỜI BẾN", "Hãy kiểm tra máy vô tuyến (5.84 MHz) trong trạm trước khi chèo xuồng.", 4f);
                    return;
                }
                gm.Player.BoardBoat(Boat);
                gm.RegisterCheckpoint("boarded_boat", new Vector3(0f, 0.25f, 11.4f), 0f, autosave: false);
            }, canInteract: _ => GameManager.Instance != null && !GameManager.Instance.Player.IsInBoat);

            var interactor = GameManager.Instance != null && GameManager.Instance.Player != null
                ? GameManager.Instance.Player.GetComponent<PlayerInteractor>()
                : FindFirstObjectByType<PlayerInteractor>();
            if (interactor != null) interactor.RegisterProp(boatProp);
        }

        private void BuildEntity()
        {
            var figure = Capsule("Người Đứng Mũi Ghe", new Vector3(0f, 0f, 38f), clothMat);
            figure.transform.localScale = new Vector3(0.75f, 1.15f, 0.75f);
            var head = Sphere("Đầu không rõ mặt", figure.transform.position + new Vector3(0f, 1.12f, 0f), 0.27f, clothMat);
            head.transform.SetParent(figure.transform, true);
            Destroy(head.GetComponent<Collider>());

            var aura = figure.AddComponent<Light>();
            aura.type = LightType.Point;
            aura.color = new Color(0.28f, 0.52f, 0.54f);
            aura.range = 6f;
            aura.intensity = 0.85f;

            Entity = figure.AddComponent<EntityAIController>();
            Entity.Initialize(aura);
        }

        private void CreateHidingReedPatch(string name, Vector3 pos)
        {
            var root = new GameObject(name);
            root.transform.position = pos;
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(2.2f, 2.2f, 2.2f);
            root.AddComponent<HidingSpot>();

            for (int i = 0; i < 9; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.85f, 0.85f), 0.65f, Random.Range(-0.85f, 0.85f));
                var stalk = Box("Sậy che", pos + offset, new Vector3(0.12f, 1.65f, 0.12f), reedMat);
                stalk.transform.rotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 180f), Random.Range(-10f, 10f));
                stalk.transform.SetParent(root.transform, true);
                Destroy(stalk.GetComponent<Collider>());
            }
        }

        private void SpawnReed(Vector3 p)
        {
            var g = Box("Bụi sậy", p + Vector3.up * 0.65f, new Vector3(0.13f, 1.3f, 0.13f), reedMat);
            g.transform.rotation = Quaternion.Euler(Random.Range(-8f, 8f), Random.Range(0f, 180f), Random.Range(-12f, 12f));
            Destroy(g.GetComponent<Collider>());
        }

        public void ToggleDoor()
        {
            IsDoorOpen = !IsDoorOpen;
            if (doorRoutine != null) StopCoroutine(doorRoutine);
            doorRoutine = StartCoroutine(AnimateDoor());
            if (GameManager.Instance != null && GameManager.Instance.Audio != null)
            {
                GameManager.Instance.Audio.PlayDoorCue();
            }
        }

        public void SetStationLights(bool on, bool silent = false)
        {
            AreStationLightsOn = on;
            foreach (var l in stationLights)
            {
                if (l != null) l.enabled = on;
            }
            if (!silent && GameManager.Instance != null && GameManager.Instance.Audio != null)
            {
                GameManager.Instance.Audio.PlaySwitchCue();
            }
        }

        public void ResetWorldInteractiveState()
        {
            IsDoorOpen = false;
            if (doorHinge != null) doorHinge.localRotation = Quaternion.identity;
            SetStationLights(true, silent: true);
        }

        public void RestoreInteractiveState(bool doorOpen, bool lightsOn)
        {
            IsDoorOpen = doorOpen;
            if (doorHinge != null)
                doorHinge.localRotation = Quaternion.Euler(0f, doorOpen ? -105f : 0f, 0f);
            SetStationLights(lightsOn, silent: true);
        }

        private System.Collections.IEnumerator AnimateDoor()
        {
            if (doorHinge == null) yield break;
            Quaternion from = doorHinge.localRotation;
            Quaternion to = Quaternion.Euler(0f, IsDoorOpen ? -105f : 0f, 0f);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 1.8f;
                doorHinge.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
        }

        private void AddInteractable(
            GameObject host,
            PlayerInteractor interactor,
            string prompt,
            System.Action<GameObject> callback,
            System.Func<string> dynamicPrompt = null,
            bool hold = false,
            float holdTime = 0.65f)
        {
            var prop = host.AddComponent<InteractableProp>();
            prop.Configure(prompt, callback, dynamicPromptCallback: dynamicPrompt, hold: hold, holdTime: holdTime);
            if (interactor != null) interactor.RegisterProp(prop);
        }

        private void AddToggleLight(GameObject host, Color c, float range, float intensity)
        {
            var l = host.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = c;
            l.range = range;
            l.intensity = intensity;
            stationLights.Add(l);
        }

        private void AddLight(GameObject host, Color c, float range, float intensity)
        {
            var l = host.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = c;
            l.range = range;
            l.intensity = intensity;
        }

        private GameObject Box(string n, Vector3 p, Vector3 s, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n;
            g.transform.position = p;
            g.transform.localScale = s;
            g.GetComponent<Renderer>().material = m;
            return g;
        }

        private GameObject Sphere(string n, Vector3 p, float s, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.name = n;
            g.transform.position = p;
            g.transform.localScale = Vector3.one * s;
            g.GetComponent<Renderer>().material = m;
            return g;
        }

        private GameObject Capsule(string n, Vector3 p, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            g.name = n;
            g.transform.position = p;
            g.GetComponent<Renderer>().material = m;
            return g;
        }
    }
}
