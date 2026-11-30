using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Procedural, self-contained vertical slice for the Ben Vang prototype.</summary>
public sealed class BenVangPlaytest : MonoBehaviour
{
    Material wood, darkWood, water, reed, wall, warm, cold, cloth, plankLight, zinc, paper, enamel, redPaint;
    CharacterController motor;
    Camera view;
    Transform playerRoot;
    readonly List<PlaytestObject> targets = new List<PlaytestObject>();
    string objective = "Kiểm tra máy vô tuyến trong ca trực đêm.";
    string message = "MỘC HÓA · 1998     |     CA TRỰC 23:47\nMột đêm nước lớn. Một tín hiệu không có trong sổ.";
    string prompt = "";
    float messageUntil, boatProgress, lookX, lookY;
    bool radioHeard, manifestFound, baSauHeard, childTokenFound, boatStarted, entitySeen, journal, ended, cursorLocked, ignoreFirstMouseDelta;
    Vector3 playerStart = new Vector3(-1.05f, .15f, .72f);
    Transform boat;
    readonly List<Light> toggleLights = new List<Light>();
    AudioSource ambience, effects;
    AudioClip doorSound, switchSound, staticSound;
    Transform doorHinge, clouds;
    bool doorOpen, lightsOn = true;

    void Awake()
    {
        BuildMaterials(); BuildWorld(); BuildPlayer(); BuildAudio();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void BuildMaterials()
    {
        wood = Mat("Gỗ ngâm", new Color(.19f,.13f,.09f)); darkWood = Mat("Gỗ đen", new Color(.075f,.065f,.055f));
        water = Mat("Nước kênh phản ánh trăng", new Color(.045f,.12f,.14f));
        water.SetFloat("_Metallic",.42f); water.SetFloat("_Glossiness",.88f);
        reed = Mat("Lau sậy", new Color(.11f,.19f,.13f));
        wall = Mat("Vách gỗ", new Color(.22f,.18f,.13f)); plankLight = Mat("Ván dầu mật ong", new Color(.30f,.205f,.125f));
        zinc = Mat("Tôn cũ", new Color(.19f,.235f,.22f)); zinc.SetFloat("_Metallic",.28f);
        paper = Mat("Giấy ngà", new Color(.65f,.53f,.35f)); enamel = Mat("Men trắng ngà", new Color(.62f,.67f,.61f));
        redPaint = Mat("Sơn đỏ phai", new Color(.36f,.12f,.075f)); warm = Mat("Đèn dầu", new Color(1f,.76f,.52f), true);
        cold = Mat("Ánh trăng", new Color(.15f,.35f,.42f), true); cloth = Mat("Áo bà ba", new Color(.065f,.075f,.071f));
        var grain=MakeWoodGrain();wood.mainTexture=grain;darkWood.mainTexture=grain;wall.mainTexture=grain;plankLight.mainTexture=grain;
    }
    Material Mat(string n, Color c, bool glow=false)
    {
        var s=Shader.Find("Universal Render Pipeline/Lit"); if(s==null)s=Shader.Find("Standard");
        var m=new Material(s){name=n,color=c}; if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*1.35f);} return m;
    }
    Texture2D MakeWoodGrain()
    {
        const int w=128,h=64;var tex=new Texture2D(w,h,TextureFormat.RGB24,false){name="Vân gỗ xước tay",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            float grain=Mathf.Sin(y*.92f+Mathf.Sin(y*.21f)*1.6f)*.075f+Mathf.Sin(y*2.9f+x*.025f)*.025f;
            float knot=Mathf.Exp(-Mathf.Pow((x-82f)/8f,2)-Mathf.Pow((y-31f)/5f,2))*.11f;
            float n=.88f+grain-knot+Mathf.PerlinNoise(x*.12f,y*.18f)*.055f;
            tex.SetPixel(x,y,new Color(n,n*.99f,n*.96f,1));
        }
        tex.Apply(false,true);return tex;
    }
    void BuildWorld()
    {
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight=new Color(.035f,.055f,.06f);
        RenderSettings.fog=true; RenderSettings.fogColor=new Color(.018f,.034f,.038f); RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.026f;
        var sun=new GameObject("Trăng sau mây").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(.34f,.46f,.51f);sun.intensity=.18f;sun.transform.rotation=Quaternion.Euler(34,-28,0);
        var sky=Shader.Find("Skybox/Procedural"); if(sky!=null){RenderSettings.skybox=new Material(sky);RenderSettings.skybox.SetColor("_SkyTint",new Color(.10f,.15f,.22f));RenderSettings.skybox.SetColor("_GroundColor",new Color(.025f,.04f,.055f));RenderSettings.skybox.SetFloat("_AtmosphereThickness",1.15f);RenderSettings.skybox.SetFloat("_Exposure",.55f);}
        MakeMoonAndClouds();
        Box("Nền bùn",new Vector3(0,-.65f,13),new Vector3(30,.7f,52),darkWood);
        CreateWater();
        for(int x=-13;x<=13;x+=2){if(Mathf.Abs(x)<6)continue; for(int z=-5;z<39;z+=3){if(Random.value>.2f) Plant(new Vector3(x+Random.Range(-.5f,.5f),0,z+Random.Range(-1f,1f)));}}
        BuildRiverbank();
        BuildStationInterior();
        // Old pier and a narrow plank path.
        for(int z=2;z<=12;z+=2) Box("Ván bến",new Vector3(0,-.02f,z),new Vector3(4,.2f,1.8f),wood);
        for(int x=-2;x<=2;x+=4)for(int z=2;z<13;z+=2)Box("Cọc bến",new Vector3(x,-.1f,z),new Vector3(.22f,1.3f,.22f),darkWood);
        // A lived-in riverside kiosk and the witness, Ba Sau.
        Box("Sàn hàng nước",new Vector3(6,0,5),new Vector3(5,.25f,5),wood);
        Box("Vách hàng nước",new Vector3(6,1.35f,7.35f),new Vector3(5,2.7f,.2f),wall);
        Box("Mái hàng nước",new Vector3(6,2.85f,5.8f),new Vector3(5.5f,.25f,3.5f),darkWood);
        Box("Quầy",new Vector3(5.1f,.8f,5.6f),new Vector3(2.4f,.8f,.65f),wood);
        Capsule("Bà Sáu",new Vector3(6.6f,0,4.4f),cloth); Sphere("Khăn bà Sáu",new Vector3(6.6f,1.67f,4.4f),.26f,wood);
        AddTarget("Bà Sáu", "E · Hỏi chuyện Bà Sáu", new Vector3(6.6f,1f,3.7f),1.3f,ActionKind.Witness);
        // Floating skiff between the pier and the last landing.
        boat=MakeBoat(new Vector3(0,-.05f,13.3f));
        AddTarget("Xuồng ba lá", "E · Lên xuồng", new Vector3(0,.75f,13.2f),1.8f,ActionKind.Boat);
        // A dark silhouette waits at the vanishing point, revealed only after evidence.
        var figure=Capsule("Người Đứng Mũi Ghe",new Vector3(0,0,29),cloth); figure.transform.localScale=new Vector3(.72f,1.1f,.72f);
        var facelessHead=Sphere("Đầu không rõ mặt",new Vector3(0,2.05f,29),.27f,cloth); facelessHead.transform.SetParent(figure.transform,true); figure.SetActive(false);
        // Final landing: lantern, old manifest, and three deliberately legible choices.
        for(int z=31;z<=37;z+=2)Box("Bến cuối",new Vector3(0,-.02f,z),new Vector3(5,.25f,1.9f),wood);
        Box("Miếu nhỏ",new Vector3(-4,1.5f,36),new Vector3(3,3,.3f),wall); Box("Mái miếu",new Vector3(-4,3.1f,36),new Vector3(3.5f,.3f,2.3f),darkWood);
        var endLamp=Sphere("Đèn bến cuối",new Vector3(2,2,36),.19f,warm); AddLight(endLamp,warm.color,7,8);
        AddTarget("Bến cuối", "E · Chọn số phận", new Vector3(0,1,37),2.3f,ActionKind.Ending);
        AddTarget("Vật kỷ niệm", "E · Nhặt chiếc dép trẻ con", new Vector3(-2.7f,.7f,35.2f),1.2f,ActionKind.Token);
        // Clue marker near the old pier.
        Box("Hộp hồ sơ",new Vector3(-2,.48f,8),new Vector3(.65f,.75f,.55f),darkWood);
        AddTarget("Danh sách chuyến 17", "E · Đối chiếu danh sách",new Vector3(-2,.9f,8),1.25f,ActionKind.Manifest);
        // Broken route markers and reeds make the edge of the walkable scene readable.
        for(int z=14;z<31;z+=3){Box("Cọc luồng",new Vector3(-5.7f,.25f,z),new Vector3(.12f,.8f,.12f),wood);}
    }
    void BuildStationInterior()
    {
        // A modest riverside signal hut: raised timber floor, broad shaded eaves,
        // weathered plank walls and a practical zinc roof, rather than a temple set.
        Box("Sàn gỗ trạm",new Vector3(0,0,-1),new Vector3(7,.3f,6),darkWood);
        for(int i=-7;i<=7;i++)Box("Ván sàn xẻ",new Vector3(i*.43f,.17f,-1),new Vector3(.405f,.035f,5.72f),i%3==0?plankLight:wood);
        foreach(float x in new[]{-3.05f,3.05f})foreach(float z in new[]{-3.35f,1.35f})Box("Cột kê sàn",new Vector3(x,-.31f,z),new Vector3(.24f,.86f,.24f),darkWood);

        // Hand-laid horizontal boards and exposed corner posts.
        for(int row=0;row<12;row++){
            float y=.29f+row*.235f;Material m=row%3==0?plankLight:wall;
            Box("Ván vách sau",new Vector3(0,y,-3.82f),new Vector3(6.82f,.22f,.15f),m);
            Box("Ván vách trái",new Vector3(-3.4f,y,-1.05f),new Vector3(.15f,.22f,5.35f),m);
            if(y<1.12f||y>2.46f)Box("Ván vách cửa sổ",new Vector3(3.4f,y,-1.05f),new Vector3(.15f,.22f,5.35f),m);
        }
        foreach(float x in new[]{-3.38f,3.38f})Box("Trụ góc nhà",new Vector3(x,1.68f,-3.78f),new Vector3(.24f,3.15f,.24f),darkWood);
        foreach(float z in new[]{-3.72f,1.55f})Box("Trụ hiên",new Vector3(-3.38f,1.6f,z),new Vector3(.24f,3f,.24f),darkWood);
        Box("Đà ngang sau",new Vector3(0,3.08f,-3.77f),new Vector3(7,.2f,.25f),darkWood);
        Box("Đà ngang hiên",new Vector3(0,2.96f,1.58f),new Vector3(7,.22f,.25f),darkWood);

        // A louvered side window lets the river light into the room.
        float wx=3.31f,wz=-1.03f;
        Box("Bậu cửa sổ",new Vector3(wx,1.17f,wz),new Vector3(.28f,.12f,2.05f),plankLight);
        Box("Thanh trên cửa sổ",new Vector3(wx,2.46f,wz),new Vector3(.28f,.12f,2.05f),plankLight);
        foreach(float z in new[]{wz-1.02f,wz+1.02f})Box("Khung cửa sổ",new Vector3(wx,1.82f,z),new Vector3(.28f,1.38f,.12f),darkWood);
        for(int i=-3;i<=3;i++)Box("Chấn song cửa",new Vector3(3.24f,1.82f,wz+i*.25f),new Vector3(.08f,1.12f,.055f),wood);
        Box("Cánh chớp trái",new Vector3(3.18f,1.82f,wz-.9f),new Vector3(.11f,1.1f,.08f),plankLight);
        Box("Cánh chớp phải",new Vector3(3.18f,1.82f,wz+.9f),new Vector3(.11f,1.1f,.08f),plankLight);

        // Pitched, overhanging zinc roof with timber rafters visible underneath.
        var leftRoof=Box("Mái tôn trái",new Vector3(-1.83f,3.39f,-1.05f),new Vector3(4.02f,.12f,6.65f),zinc);leftRoof.transform.rotation=Quaternion.Euler(0,0,10);
        var rightRoof=Box("Mái tôn phải",new Vector3(1.83f,3.39f,-1.05f),new Vector3(4.02f,.12f,6.65f),zinc);rightRoof.transform.rotation=Quaternion.Euler(0,0,-10);
        for(int i=0;i<18;i++){
            float x=-3.55f+i*.42f;float y=3.73f-Mathf.Abs(x)*.18f;
            var rib=Box("Gân tôn",new Vector3(x,y,-1.05f),new Vector3(.035f,.035f,6.58f),i%2==0?wall:zinc);rib.transform.rotation=Quaternion.Euler(0,0,x<0?10:-10);
        }
        foreach(float x in new[]{-2.6f,0,2.6f})Box("Rui mái",new Vector3(x,3.02f,-1.05f),new Vector3(.16f,.17f,5.7f),darkWood);
        Box("Đòn nóc",new Vector3(0,3.73f,-1.05f),new Vector3(.2f,.2f,6.5f),darkWood);

        // A sturdy worktable with a period radio, logbook, folded river map and tea things.
        Vector3 desk=new Vector3(-1.05f,0,-2.32f);
        Box("Mặt bàn trực",desk+new Vector3(0,.79f,0),new Vector3(2.55f,.14f,1.18f),plankLight);
        foreach(float x in new[]{-1.08f,1.08f})foreach(float z in new[]{-.43f,.43f})Box("Chân bàn",desk+new Vector3(x,.40f,z),new Vector3(.13f,.76f,.13f),darkWood);
        Box("Bàn ngang",desk+new Vector3(0,.30f,0),new Vector3(2.2f,.12f,.84f),wood);

        Vector3 radio=new Vector3(-1.05f,1.17f,-2.32f);
        Box("Vỏ máy radio gỗ",radio,new Vector3(.92f,.55f,.53f),darkWood);
        Box("Mặt máy radio",radio+new Vector3(0,0,-.274f),new Vector3(.82f,.43f,.025f),redPaint);
        Box("Mặt số radio",radio+new Vector3(-.13f,.10f,-.293f),new Vector3(.38f,.105f,.018f),paper);
        Box("Kính tần số",radio+new Vector3(-.13f,.10f,-.306f),new Vector3(.31f,.055f,.01f),warm);
        for(int i=0;i<7;i++)Box("Lưới loa",radio+new Vector3(-.33f+i*.055f,-.105f,-.305f),new Vector3(.018f,.15f,.014f),plankLight);
        foreach(float x in new[]{.13f,.30f}){var knob=Sphere("Núm dò sóng",radio+new Vector3(x,-.10f,-.326f),.09f,enamel);knob.transform.localScale=new Vector3(.075f,.075f,.04f);}
        var aerial=GameObject.CreatePrimitive(PrimitiveType.Cylinder);aerial.name="Ăng-ten radio";aerial.transform.position=radio+new Vector3(.35f,.39f,.08f);aerial.transform.localScale=new Vector3(.018f,.33f,.018f);aerial.GetComponent<Renderer>().material=plankLight;
        Box("Sổ bìa đỏ",desk+new Vector3(.42f,.89f,.06f),new Vector3(.57f,.07f,.42f),redPaint);
        Box("Trang sổ mở",desk+new Vector3(.42f,.93f,.06f),new Vector3(.52f,.018f,.37f),paper);
        for(int i=0;i<5;i++)Box("Dòng mực trong sổ",desk+new Vector3(.42f,.944f,-.08f+i*.065f),new Vector3(.39f,.006f,.008f),wood);
        var pencil=GameObject.CreatePrimitive(PrimitiveType.Cylinder);pencil.name="Bút chì";pencil.transform.position=desk+new Vector3(.85f,.9f,-.18f);pencil.transform.rotation=Quaternion.Euler(0,0,82);pencil.transform.localScale=new Vector3(.018f,.22f,.018f);pencil.GetComponent<Renderer>().material=redPaint;
        Box("Bản đồ rạch",desk+new Vector3(1.0f,.88f,.27f),new Vector3(.72f,.025f,.47f),paper);
        foreach(int i in new[]{0,1,2,3}){var route=Box("Nét rạch trên bản đồ",desk+new Vector3(.88f+i*.07f,.897f,.20f+i*.045f),new Vector3(.42f,.008f,.018f),cold);route.transform.rotation=Quaternion.Euler(0,0,-12+i*7);}
        var cup=GameObject.CreatePrimitive(PrimitiveType.Cylinder);cup.name="Ca men trà nóng";cup.transform.position=desk+new Vector3(-.05f,.94f,-.17f);cup.transform.localScale=new Vector3(.18f,.13f,.18f);cup.GetComponent<Renderer>().material=enamel;
        Box("Quai ca men",desk+new Vector3(.08f,.96f,-.17f),new Vector3(.12f,.045f,.04f),enamel);
        var thermos=GameObject.CreatePrimitive(PrimitiveType.Cylinder);thermos.name="Bình thủy";thermos.transform.position=desk+new Vector3(.92f,1.08f,-.2f);thermos.transform.localScale=new Vector3(.17f,.29f,.17f);thermos.GetComponent<Renderer>().material=redPaint;
        var cap=GameObject.CreatePrimitive(PrimitiveType.Cylinder);cap.name="Nắp bình thủy";cap.transform.position=desk+new Vector3(.92f,1.39f,-.2f);cap.transform.localScale=new Vector3(.13f,.045f,.13f);cap.GetComponent<Renderer>().material=enamel;

        // Low stool, woven sleeping mat, and a basket make the hut feel used between shifts.
        Vector3 stool=new Vector3(1.8f,0,-1.75f);Box("Mặt ghế đẩu",stool+new Vector3(0,.62f,0),new Vector3(.72f,.13f,.65f),plankLight);
        foreach(float x in new[]{-.25f,.25f})foreach(float z in new[]{-.21f,.21f})Box("Chân ghế đẩu",stool+new Vector3(x,.31f,z),new Vector3(.09f,.61f,.09f),darkWood);
        Box("Chiếu lát trong góc",new Vector3(2.35f,.19f,-3.05f),new Vector3(1.4f,.025f,1.05f),paper);
        for(int i=0;i<12;i++)Box("Sợi chiếu",new Vector3(1.72f+i*.115f,.208f,-3.05f),new Vector3(.018f,.009f,1.02f),wood);
        var basket=GameObject.CreatePrimitive(PrimitiveType.Cylinder);basket.name="Giỏ tre đựng đồ";basket.transform.position=new Vector3(2.55f,.47f,-2.75f);basket.transform.localScale=new Vector3(.48f,.32f,.48f);basket.GetComponent<Renderer>().material=plankLight;
        for(int i=0;i<7;i++){var weave=Box("Nan giỏ tre",new Vector3(2.55f,.25f+i*.07f,-3.0f),new Vector3(.4f,.018f,.018f),wood);weave.transform.rotation=Quaternion.Euler(0,0,12);}

        // A simple hand-marked water chart and a paper calendar on the back wall.
        Box("Bảng mực nước",new Vector3(1.75f,1.95f,-3.68f),new Vector3(1.42f,1.08f,.08f),darkWood);
        Box("Giấy ghi mực nước",new Vector3(1.75f,1.95f,-3.625f),new Vector3(1.28f,.94f,.025f),paper);
        for(int i=0;i<6;i++){
            Box("Vạch mực nước",new Vector3(1.35f,1.58f+i*.13f,-3.60f),new Vector3(.28f,.018f,.014f),redPaint);
            Box("Đường kênh trên sơ đồ",new Vector3(2.0f,1.70f+i*.095f,-3.595f),new Vector3(.48f,.014f,.012f),i%2==0?cold:wood);
        }
        Box("Lịch bàn treo vách",new Vector3(-1.95f,2.20f,-3.67f),new Vector3(.78f,1.0f,.06f),paper);
        Box("Đầu lịch đỏ",new Vector3(-1.95f,2.58f,-3.625f),new Vector3(.78f,.22f,.025f),redPaint);
        for(int row=0;row<4;row++)for(int col=0;col<5;col++)Box("Ô ngày lịch",new Vector3(-2.23f+col*.14f,2.36f-row*.13f,-3.61f),new Vector3(.055f,.055f,.012f),row==2&&col==3?redPaint:wood);
        Box("Kệ treo phụ tùng",new Vector3(0,2.72f,-3.62f),new Vector3(1.1f,.09f,.28f),plankLight);
        var wallLamp=Sphere("Đèn treo vách",new Vector3(0,2.47f,-3.35f),.13f,warm);AddToggleLight(wallLamp,warm.color,5.4f,2.0f);
        var deskLamp=Sphere("Đèn dầu bàn trực",new Vector3(-.10f,1.19f,-2.52f),.11f,warm);AddToggleLight(deskLamp,warm.color,4.2f,1.25f);
        BuildDoor();
        var switchPlate=Box("Công tắc đèn",new Vector3(-2.95f,1.35f,1.47f),new Vector3(.12f,.22f,.09f),enamel);
        AddTarget("Công tắc đèn", "E · Tắt đèn", new Vector3(-2.55f,1.35f,1.05f),.85f,ActionKind.Lamp);
        AddTarget("Máy vô tuyến", "E · Bật radio", new Vector3(-1.05f,1.18f,-1.88f), .68f, ActionKind.Radio);
        AddTarget("Sổ trực", "E · Đọc sổ trực", new Vector3(-.62f,1.08f,-2.24f), .5f, ActionKind.Log);
        AddTarget("Bản đồ hành trình", "E · Xem bản đồ", new Vector3(-.02f,1.06f,-2.08f), .5f, ActionKind.Map);
    }
    void BuildDoor(){doorHinge=new GameObject("Bản lề cửa nhà").transform;doorHinge.position=new Vector3(-1.35f,.15f,1.7f);var leaf=Box("Cửa gỗ ghép ván",doorHinge.position+new Vector3(1.0f,.95f,0),new Vector3(2,.09f,1.9f),wood);leaf.transform.SetParent(doorHinge,true);for(int i=0;i<5;i++){var plank=Box("Ván ghép cánh cửa",doorHinge.position+new Vector3(.23f+i*.38f,.95f,-.055f),new Vector3(.34f,1.76f,.045f),i%2==0?plankLight:wood);plank.transform.SetParent(doorHinge,true);}var knob=Sphere("Nắm cửa đồng",doorHinge.position+new Vector3(1.72f,.95f,-.09f),.11f,warm);knob.transform.SetParent(doorHinge,true);AddTarget("Cửa nhà", "E · Mở cửa",new Vector3(0,1f,1.45f),1.35f,ActionKind.Door);}
    void BuildRiverbank(){for(int side=-1;side<=1;side+=2){for(int i=0;i<12;i++){float z=-3+i*3.5f;float x=side*Random.Range(6.5f,10.5f);var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);trunk.name="Tràm ven rạch";trunk.transform.position=new Vector3(x,Random.Range(2.5f,4f),z);trunk.transform.localScale=new Vector3(.22f,Random.Range(2.4f,4f),.22f);trunk.GetComponent<Renderer>().material=darkWood;for(int b=0;b<3;b++){var branch=Box("Cành tràm",new Vector3(x+Random.Range(-.7f,.7f),trunk.transform.position.y+Random.Range(.5f,2f),z+Random.Range(-.45f,.45f)),new Vector3(.085f,.085f,Random.Range(1.1f,1.8f)),wood);branch.transform.rotation=Quaternion.Euler(0,Random.Range(0,180),Random.Range(-36,36));}for(int r=0;r<2;r++)Plant(new Vector3(x+Random.Range(-1.3f,1.3f),0,z+Random.Range(-1f,1f)));}for(int i=0;i<12;i++){float z=-2+i*3.2f;var stone=Sphere("Đá bùn ven nước",new Vector3(side*Random.Range(5.55f,6.15f),-.12f,z),.38f,darkWood);stone.transform.localScale=new Vector3(Random.Range(.5f,1.4f),.22f,Random.Range(.5f,1.4f));}}}
    void AddToggleLight(GameObject host,Color c,float range,float intensity){var l=host.AddComponent<Light>();l.type=LightType.Point;l.color=c;l.range=range;l.intensity=intensity;toggleLights.Add(l);}
    void Plant(Vector3 p){var g=Box("Bụi sậy",p+Vector3.up*.65f,new Vector3(.13f,1.3f,.13f),reed);g.transform.rotation=Quaternion.Euler(Random.Range(-8,8),Random.Range(0,180),Random.Range(-12,12));}
    void CreateWater(){const int nx=48,nz=128;var mesh=new Mesh{name="Gợn nước rạch đêm"};var v=new Vector3[(nx+1)*(nz+1)];var uv=new Vector2[v.Length];var ix=new int[nx*nz*6];for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){int i=z*(nx+1)+x;v[i]=new Vector3(-5.5f+11f*x/nx,-.24f, -3f+40f*z/nz);uv[i]=new Vector2(x/(float)nx*3,z/(float)nz*10);}int t=0;for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){int a=z*(nx+1)+x;ix[t++]=a;ix[t++]=a+nx+1;ix[t++]=a+1;ix[t++]=a+1;ix[t++]=a+nx+1;ix[t++]=a+nx+2;}mesh.vertices=v;mesh.uv=uv;mesh.triangles=ix;mesh.RecalculateNormals();var go=new GameObject("Mặt nước gợn và phản chiếu trăng");go.transform.position=Vector3.zero;go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=water;go.AddComponent<WaterSurface>();}
    void MakeMoonAndClouds(){var moon=Sphere("Trăng khuya",new Vector3(-10,28,58),8,cold);var m=Mat("Mặt trăng ngà",new Color(.62f,.69f,.72f),true);m.SetColor("_EmissionColor",new Color(.26f,.31f,.34f));moon.GetComponent<Renderer>().material=m;var ml=new GameObject("Quầng trăng").AddComponent<Light>();ml.type=LightType.Point;ml.color=new Color(.34f,.45f,.56f);ml.intensity=1.2f;ml.range=48;ml.transform.position=moon.transform.position;clouds=new GameObject("Mây thấp trôi qua trăng").transform;for(int i=0;i<7;i++){var c=Sphere("Dải mây mỏng",new Vector3(-15+i*5,20+Random.Range(-2f,3f),27+i*7),1,newCloudMaterial());c.transform.localScale=new Vector3(11,1.1f,3.2f);c.transform.SetParent(clouds,true);}clouds.gameObject.AddComponent<CloudDrift>();}
    Material newCloudMaterial(){var m=Mat("Mây bạc mờ",new Color(.22f,.27f,.33f));m.SetFloat("_Mode",3);m.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);m.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);m.SetInt("_ZWrite",0);m.DisableKeyword("_ALPHATEST_ON");m.EnableKeyword("_ALPHABLEND_ON");m.renderQueue=3000;m.color=new Color(.24f,.30f,.37f,.36f);return m;}
    void BuildAudio(){var go=new GameObject("Âm thanh đêm bên kênh");ambience=go.AddComponent<AudioSource>();ambience.clip=NightAmbience();ambience.loop=true;ambience.spatialBlend=0;ambience.volume=.22f;ambience.Play();effects=go.AddComponent<AudioSource>();effects.spatialBlend=0;effects.volume=.42f;doorSound=Tone("Cửa gỗ kẽo kẹt",.38f,180,.72f);switchSound=Tone("Công tắc đèn",.08f,850,.1f);staticSound=Tone("Nhiễu radio",.55f,480,.8f);}
    AudioClip NightAmbience(){int rate=22050,n=rate*10;var data=new float[n];float p1=0,p2=0;for(int i=0;i<n;i++){float t=i/(float)rate;p1+=2*Mathf.PI*730/rate;p2+=2*Mathf.PI*917/rate;float chirp=(Mathf.Sin(p1+Mathf.Sin(t*2.1f)*2)+Mathf.Sin(p2+Mathf.Sin(t*1.7f)*2))*.5f;float ripple=Mathf.Sin(2*Mathf.PI*(72+8*Mathf.Sin(t*.8f))*t)*.22f;float fade=Mathf.Min(1,Mathf.Min(i/(rate*.1f),(n-i)/(rate*.1f)));data[i]=(chirp*.22f+ripple*.20f+Random.Range(-1f,1f)*.035f)*fade;}var clip=AudioClip.Create("Dế đêm, gió và nước vỗ bờ",n,1,rate,false);clip.SetData(data,0);return clip;}
    AudioClip Tone(string name,float seconds,float frequency,float noise){int rate=22050,n=Mathf.CeilToInt(rate*seconds);var data=new float[n];float phase=0;for(int i=0;i<n;i++){phase+=2*Mathf.PI*frequency/rate;float envelope=Mathf.Min(1,i/(rate*.025f))*Mathf.Min(1,(n-i)/(rate*.05f));data[i]=envelope*((Mathf.Sin(phase)+.35f*Mathf.Sin(phase*1.51f))*(1-noise)+Random.Range(-1f,1f)*noise)*.13f;}var clip=AudioClip.Create(name,n,1,rate,false);clip.SetData(data,0);return clip;}
    void PlayEffect(AudioClip clip){if(effects!=null&&clip!=null)effects.PlayOneShot(clip);}
    Transform MakeBoat(Vector3 p){var b=new GameObject("Xuồng ba lá · chuyến 17").transform;b.position=p; var hull=Box("Thân xuồng",p+new Vector3(0,.15f,0),new Vector3(1.6f,.42f,3.3f),wood);hull.transform.SetParent(b,true); var rim=Box("Mạn xuồng",p+new Vector3(0,.4f,-.2f),new Vector3(1.95f,.18f,2.5f),darkWood);rim.transform.SetParent(b,true); var seat=Box("Ghế xuồng",p+new Vector3(0,.48f,-.65f),new Vector3(1.2f,.14f,.25f),wood);seat.transform.SetParent(b,true);return b;}
    void BuildPlayer(){var p=new GameObject("Nguyễn Thành Phúc · người chơi");playerRoot=p.transform;p.transform.position=playerStart;p.transform.rotation=Quaternion.Euler(0,180,0);lookX=180;motor=p.AddComponent<CharacterController>();motor.height=1.75f;motor.radius=.32f;motor.center=new Vector3(0,.88f,0);view=new GameObject("Camera góc nhìn thứ nhất").AddComponent<Camera>();view.transform.SetParent(p.transform);view.transform.localPosition=new Vector3(0,1.55f,0);view.fieldOfView=76;view.nearClipPlane=.03f;view.clearFlags=CameraClearFlags.Skybox;p.AddComponent<AudioListener>();}
    GameObject Box(string n,Vector3 p,Vector3 s,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().material=m;return g;}
    GameObject Sphere(string n,Vector3 p,float s,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=n;g.transform.position=p;g.transform.localScale=Vector3.one*s;g.GetComponent<Renderer>().material=m;return g;}
    GameObject Capsule(string n,Vector3 p,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Capsule);g.name=n;g.transform.position=p;g.GetComponent<Renderer>().material=m;return g;}
    void AddLight(GameObject host,Color c,float range,float intensity){var l=host.AddComponent<Light>();l.type=LightType.Point;l.color=c;l.range=range;l.intensity=intensity;}
    void AddTarget(string title,string text,Vector3 p,float radius,ActionKind action){var g=new GameObject(title+" · tương tác");g.transform.position=p;var c=g.AddComponent<SphereCollider>();c.isTrigger=true;c.radius=radius;var t=g.AddComponent<PlaytestObject>();t.action=action;t.prompt=text;targets.Add(t);}

    void Update()
    {
        var kb=Keyboard.current;var mouse=Mouse.current;if(kb==null||mouse==null)return;
        if(kb.escapeKey.wasPressedThisFrame){cursorLocked=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Notice("Đã mở chuột. Nhấn chuột trái để tiếp tục.",3);}
        if(mouse.leftButton.wasPressedThisFrame&&!cursorLocked){cursorLocked=true;ignoreFirstMouseDelta=true;lookX=playerRoot.eulerAngles.y;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
        if(cursorLocked){if(ignoreFirstMouseDelta)ignoreFirstMouseDelta=false;else{lookX+=mouse.delta.ReadValue().x*.10f;lookY=Mathf.Clamp(lookY-mouse.delta.ReadValue().y*.10f,-82,82);}playerRoot.rotation=Quaternion.Euler(0,lookX,0);view.transform.localRotation=Quaternion.Euler(lookY,0,0);}
        if(kb.tabKey.wasPressedThisFrame)journal=!journal;
        if(kb.fKey.wasPressedThisFrame){SetLights(!lightsOn);}
        if(ended){if(kb.rKey.wasPressedThisFrame)UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);return;}
        prompt="";PlaytestObject found=null;float best=99;
        foreach(var t in targets){if(!t||!t.gameObject.activeInHierarchy)continue;float d=Vector3.Distance(view.transform.position,t.transform.position);if(d<best&&d<3.1f&&Vector3.Angle(view.transform.forward,t.transform.position-view.transform.position)<38){best=d;found=t;}}
        if(found){prompt=found.prompt;if(kb.eKey.wasPressedThisFrame)Interact(found.action);}
        Vector3 move=Vector3.zero;
        if(kb.wKey.isPressed)move+=playerRoot.forward;if(kb.sKey.isPressed)move-=playerRoot.forward;if(kb.aKey.isPressed)move-=playerRoot.right;if(kb.dKey.isPressed)move+=playerRoot.right;
        float speed=kb.leftShiftKey.isPressed?4.0f:2.35f; if(boatStarted&&!ended){boatProgress=Mathf.MoveTowards(boatProgress,1,Time.deltaTime*.042f);boat.position=Vector3.Lerp(new Vector3(0,-.05f,13.3f),new Vector3(0,-.05f,34f),boatProgress);transform.position=boat.position+new Vector3(0,.65f,-.25f);speed=0;if(boatProgress>.43f&&!entitySeen){entitySeen=true;foreach(var g in GameObject.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(g.name=="Người Đứng Mũi Ghe")g.gameObject.SetActive(true);Notice("Tiếng mái chèo ngừng. Nước vừa chạm mạn ghe.",4);}if(boatProgress>=1){boatStarted=false;Notice("Xuồng chạm bến cuối. Phía trước là một ngọn đèn dầu.",5);}}
        if(!boatStarted){move.y=-1.6f;motor.Move((move.normalized*speed+Vector3.up*move.y)*Time.deltaTime);}
        if(journal&&kb.tabKey.wasPressedThisFrame)journal=false;
    }
    void Interact(ActionKind a)
    {
        switch(a){
            case ActionKind.Radio:PlayEffect(staticSound); if(!radioHeard){radioHeard=true;objective="Tìm danh sách chuyến đò số 17 ở bến cũ.";Notice("RADIO · 23:47\n“Bến ơi… còn ai trực không? Chuyến đò về Mộc Hóa còn chạy không?”",7);}else Notice("Radio chỉ còn tiếng rè và nhịp nhiễu lặp lại.",3);break;
            case ActionKind.Log:Notice("SỔ TRỰC · 23:47\nMực nước đang lên. Ghi nhận tín hiệu lạ rồi kiểm tra bến.",5);break;
            case ActionKind.Map:Notice("BẢN ĐỒ RẠCH TRÀM\nMột nét mực chì đi qua bến phụ, nhưng bị gạch khỏi bản đồ.",5);break;
            case ActionKind.Manifest:if(!manifestFound){manifestFound=true;objective="Hỏi Bà Sáu về chuyến đò mất tích năm 1988.";Notice("CHUYẾN SỐ 17 · 1988\nTám hành khách. Không có tên người chèo đò.\nỞ mép giấy: “Hành khách số 9 — chưa cập bến.”",7);}else Notice("Danh sách đã ghi vào sổ tay.",3);break;
            case ActionKind.Witness:if(!baSauHeard){baSauHeard=true;objective="Lên xuồng, đi theo luồng cọc đến bến cuối.";Notice("BÀ SÁU\n“Đêm đó chỉ có tám người thôi con. Mà sáng ra, có người nói họ nghe chín tiếng gọi.”",7);}else Notice("Bà Sáu nhìn ra dòng nước. “Máy ghe đêm đó không nổ máy.”",4);break;
            case ActionKind.Boat:if(!radioHeard||!manifestFound||!baSauHeard){Notice("Còn việc chưa xong ở bến. Hãy theo mục tiêu trong sổ tay.",3);break;}boatStarted=true;objective="Theo luồng nước đến bến cuối. Đừng rời xuồng.";Notice("Xuồng rời bến. Đèn dầu phía sau nhỏ dần.",4);break;
            case ActionKind.Token:childTokenFound=true;Notice("CHIẾC DÉP NHỎ\nMột mảnh ký ức: bàn tay ai đó nắm chặt cổ tay Phúc trên chuyến đò năm ấy.",6);break;
            case ActionKind.Ending:ended=true;cursorLocked=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Notice("BẾN CUỐI\n1 · Rời bến, mang theo câu hỏi\n2 · Bước lên chuyến đò\n3 · Ở lại trực\n"+(childTokenFound?"Bạn đã tìm thấy vật chứng tuổi thơ.":"Có một vật chứng tuổi thơ vẫn còn thất lạc."),99);break;
            case ActionKind.Door:doorOpen=!doorOpen;StopCoroutine("AnimateDoor");StartCoroutine(AnimateDoor());PlayEffect(doorSound);break;
            case ActionKind.Lamp:SetLights(!lightsOn);break;
        }
    }
    void SetLights(bool on){lightsOn=on;foreach(var l in toggleLights)if(l)l.enabled=on;PlayEffect(switchSound);if(targets!=null)foreach(var t in targets)if(t&&t.action==ActionKind.Lamp)t.prompt=on?"E · Tắt đèn":"E · Bật đèn";Notice(on?"Đèn dầu được thắp sáng.":"Đèn trong nhà đã tắt.",2.3f);}
    System.Collections.IEnumerator AnimateDoor(){if(doorHinge==null)yield break;Quaternion from=doorHinge.localRotation,to=Quaternion.Euler(0,doorOpen?-105:0,0);float t=0;while(t<1){t+=Time.deltaTime*1.7f;doorHinge.localRotation=Quaternion.Slerp(from,to,Mathf.SmoothStep(0,1,t));yield return null;}}
    void Notice(string s,float seconds){message=s;messageUntil=Time.time+seconds;}
    void DrawPanel(Rect r,Color color){var previous=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=previous;}
    void OnGUI()
    {
        float uiScale=Mathf.Min(Screen.width/1280f,Screen.height/720f);if(uiScale<=0)uiScale=1;
        GUI.matrix=Matrix4x4.Scale(new Vector3(uiScale,uiScale,1));float uiWidth=Screen.width/uiScale,uiHeight=Screen.height/uiScale;
        GUI.skin.label.richText=true;GUI.skin.label.fontSize=16;GUI.skin.label.normal.textColor=new Color(.92f,.9f,.84f);
        DrawPanel(new Rect(20,20,440,112),new Color(.018f,.028f,.028f,.88f));
        GUI.Label(new Rect(40,31,400,28),"<b><size=20>BẾN VẮNG</size></b>   <color=#90aaa5>1998 · MỘC HÓA</color>");
        GUI.Label(new Rect(40,65,390,22),"<color=#d9a86b><b>MỤC TIÊU</b></color>");
        GUI.Label(new Rect(40,87,400,42),objective);
        DrawPanel(new Rect(20,uiHeight-56,Mathf.Min(780,uiWidth-40),38),new Color(.018f,.028f,.028f,.78f));
        GUI.skin.label.fontSize=14;
        GUI.Label(new Rect(34,uiHeight-52,Mathf.Min(740,uiWidth-60),30),"WASD Di chuyển   ·   Shift Chạy   ·   E Tương tác / cửa   ·   F Đèn   ·   Tab Sổ tay   ·   Esc Thả chuột");
        if(!cursorLocked&&!ended&&!journal){DrawPanel(new Rect(uiWidth*.5f-160,uiHeight*.56f,320,42),new Color(.018f,.028f,.028f,.78f));GUI.skin.label.alignment=TextAnchor.MiddleCenter;GUI.Label(new Rect(uiWidth*.5f-150,uiHeight*.56f+3,300,34),"Nhấn chuột trái để bắt đầu");GUI.skin.label.alignment=TextAnchor.UpperLeft;}
        if(cursorLocked&&!ended&&!journal){DrawPanel(new Rect(uiWidth*.5f-2,uiHeight*.5f-2,4,4),new Color(.92f,.76f,.51f,.9f));}
        if(prompt!=""&&!journal&&!ended){var r=new Rect(uiWidth*.5f-155,uiHeight*.67f,310,42);DrawPanel(r,new Color(.018f,.028f,.028f,.9f));GUI.skin.label.alignment=TextAnchor.MiddleCenter;GUI.Label(new Rect(r.x+8,r.y+3,r.width-16,r.height-6),"<color=#e3bb7a>"+prompt+"</color>");GUI.skin.label.alignment=TextAnchor.UpperLeft;}
        if(Time.time<messageUntil&&!journal&&!ended){var r=new Rect(uiWidth*.5f-uiWidth*.31f,uiHeight*.76f,uiWidth*.62f,106);DrawPanel(r,new Color(.018f,.028f,.028f,.94f));GUI.skin.label.fontSize=17;GUI.Label(new Rect(r.x+24,r.y+15,r.width-48,r.height-25),message);}
        if(journal){DrawPanel(new Rect(0,0,uiWidth,uiHeight),new Color(.008f,.014f,.015f,.82f));var r=new Rect(uiWidth*.5f-uiWidth*.29f,uiHeight*.16f,uiWidth*.58f,uiHeight*.68f);DrawPanel(r,new Color(.035f,.055f,.053f,.98f));GUI.skin.label.fontSize=27;GUI.Label(new Rect(r.x+34,r.y+24,r.width-68,42),"SỔ TAY CỦA PHÚC");GUI.skin.label.fontSize=17;GUI.Label(new Rect(r.x+36,r.y+82,r.width-72,r.height-112),objective+"\n\n"+(radioHeard?"● Tín hiệu 23:47 — chuyến đò gọi về Mộc Hóa":"○ Tín hiệu radio")+"\n"+(manifestFound?"● Danh sách chuyến số 17 — tám người, có dòng bị gạch":"○ Danh sách chuyến số 17")+"\n"+(baSauHeard?"● Lời kể Bà Sáu — tám người, chín tiếng gọi":"○ Lời kể Bà Sáu")+"\n"+(childTokenFound?"● Chiếc dép trẻ con — ký ức tuổi thơ":"○ Vật chứng tuổi thơ")+"\n\n<color=#9caa9f>Tab để đóng sổ tay</color>");}
        if(ended){DrawPanel(new Rect(0,0,uiWidth,uiHeight),new Color(.008f,.014f,.015f,.94f));var r=new Rect(uiWidth*.5f-uiWidth*.32f,uiHeight*.21f,uiWidth*.64f,uiHeight*.58f);DrawPanel(r,new Color(.035f,.055f,.053f,.98f));GUI.skin.label.fontSize=30;GUI.Label(new Rect(r.x+34,r.y+30,r.width-68,50),"BẾN CUỐI");GUI.skin.label.fontSize=17;GUI.Label(new Rect(r.x+36,r.y+92,r.width-72,r.height-115),message+"\n\n<color=#d9a86b>1   Rời bến        2   Lên ghe        3   Ở lại trực</color>");var k=Keyboard.current;if(k!=null){if(k.digit1Key.wasPressedThisFrame)EndText(childTokenFound?"Phúc rời bến. Trên tay anh là chiếc dép của đứa trẻ chưa từng cập bến.":"Phúc rời bến khi trời vừa sáng. Sổ chuyến vẫn ghi đủ tám người.");if(k.digit2Key.wasPressedThisFrame)EndText("Ngọn đèn dầu khuất sau màn sương. Sáng hôm sau, bến ghi nhận chuyến số 17 đã cập bến.");if(k.digit3Key.wasPressedThisFrame)EndText("Phúc ở lại trạm. Đêm sau, lúc 23:47, radio lại hỏi: “Bến ơi… còn ai trực không?”");}}
        GUI.skin.label.alignment=TextAnchor.UpperLeft;GUI.color=Color.white;
    }
    void EndText(string s){message=s+"\n\nNhấn R để chơi lại.";}
public enum ActionKind{Radio,Log,Map,Manifest,Witness,Boat,Token,Ending,Door,Lamp}
}
public sealed class PlaytestObject:MonoBehaviour{public BenVangPlaytest.ActionKind action;public string prompt;}

public sealed class WaterSurface:MonoBehaviour
{
    Mesh mesh;Vector3[] baseVertices,vertices;
    void Start(){mesh=GetComponent<MeshFilter>().mesh;baseVertices=mesh.vertices;vertices=new Vector3[baseVertices.Length];}
    void Update(){if(mesh==null||baseVertices==null)return;float t=Time.time;for(int i=0;i<vertices.Length;i++){var p=baseVertices[i];p.y=baseVertices[i].y+Mathf.Sin(baseVertices[i].x*1.5f+t*1.15f)*.025f+Mathf.Sin(baseVertices[i].z*.8f-t*.72f)*.018f+Mathf.Sin((baseVertices[i].x+baseVertices[i].z)*.42f+t*.55f)*.016f;vertices[i]=p;}mesh.vertices=vertices;mesh.RecalculateNormals();}
}
public sealed class CloudDrift:MonoBehaviour
{
    Vector3 start;void Start(){start=transform.position;}void Update(){transform.position=start+new Vector3(Mathf.Sin(Time.time*.018f)*2f,Mathf.Sin(Time.time*.025f)*.12f,0);}
}
