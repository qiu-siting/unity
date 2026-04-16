using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 优化版校园场景创建器
/// 特点：
/// - 系统化的功能分区
/// - 合理的空间布局
/// - 统一的建筑风格
/// - 丰富的空间层次
/// </summary>
public class CampusCreatorOptimized : MonoBehaviour
{
    [Header("=== 场景设置 ===")]
    [Tooltip("是否自动创建场景")]
    public bool createOnStart = true;

    [Header("=== 校园总览 ===")]
    [Tooltip("校园总尺寸（米）")]
    public Vector2 campusSize = new Vector2(300, 300);
    [Tooltip("主色调方案")]
    public ColorScheme colorScheme = ColorScheme.Modern;
    [Tooltip("建筑风格")]
    public BuildingStyle buildingStyle = BuildingStyle.Modern;

    [Header("=== 功能分区设置 ===")]
    [Tooltip("教学区位置偏移")]
    public Vector2 teachingZoneOffset = new Vector2(0, 60);
    [Tooltip("生活区位置偏移")]
    public Vector2 livingZoneOffset = new Vector2(-70, -20);
    [Tooltip("运动区位置偏移")]
    public Vector2 sportsZoneOffset = new Vector2(70, -20);
    [Tooltip("景观区位置偏移")]
    public Vector2 landscapeZoneOffset = new Vector2(0, -80);

    [Header("=== 教学区设置 ===")]
    [Tooltip("教学楼数量")]
    public int teachingBuildingCount = 6;
    [Tooltip("教学楼高度（米）")]
    public float teachingBuildingHeight = 12f;
    [Tooltip("教学楼宽度（米）")]
    public float teachingBuildingWidth = 15f;
    [Tooltip("教学楼深度（米）")]
    public float teachingBuildingDepth = 20f;
    [Tooltip("教学楼间距（米）")]
    public float teachingBuildingSpacing = 25f;

    [Header("=== 生活区设置 ===")]
    [Tooltip("宿舍楼数量")]
    public int dormitoryCount = 4;
    [Tooltip("宿舍楼高度（米）")]
    public float dormitoryHeight = 18f;
    [Tooltip("食堂数量")]
    public int cafeteriaCount = 2;
    [Tooltip("生活区建筑间距（米）")]
    public float livingBuildingSpacing = 20f;

    [Header("=== 运动区设置 ===")]
    [Tooltip("主体育场半径（米）")]
    public float mainStadiumRadius = 25f;
    [Tooltip("篮球场数量")]
    public int basketballCourtCount = 4;
    [Tooltip("排球场数量")]
    public int volleyballCourtCount = 3;
    [Tooltip("运动区间距（米）")]
    public float sportsSpacing = 15f;

    [Header("=== 景观区设置 ===")]
    [Tooltip("中心湖半径（米）")]
    public float centralLakeRadius = 15f;
    [Tooltip("人工湖数量")]
    public int pondCount = 3;
    [Tooltip("景观树木数量")]
    public int landscapeTreeCount = 80;
    [Tooltip("花园数量")]
    public int gardenCount = 5;
    [Tooltip("景观小径数量")]
    public int pathCount = 6;

    [Header("=== 道路系统设置 ===")]
    [Tooltip("主干道宽度（米）")]
    public float mainRoadWidth = 12f;
    [Tooltip("次干道宽度（米）")]
    public float secondaryRoadWidth = 8f;
    [Tooltip("人行道宽度（米）")]
    public float sidewalkWidth = 3f;

    [Header("=== 环境美化设置 ===")]
    [Tooltip("边界树木数量")]
    public int borderTreeCount = 100;
    [Tooltip("道路旁树木数量")]
    public int roadsideTreeCount = 60;
    [Tooltip("公共设施数量（长椅、垃圾桶等）")]
    public int facilityCount = 30;

    // 颜色方案枚举
    public enum ColorScheme
    {
        Modern,      // 现代风格
        Traditional, // 传统风格
        Eco,         // 生态风格
        Academic     // 学术风格
    }

    // 建筑风格枚举
    public enum BuildingStyle
    {
        Modern,      // 现代简约
        Classical,   // 古典
        Eco,         // 生态
        Hybrid       // 混合风格
    }

    void Start()
    {
        if (createOnStart)
        {
            CreateOptimizedCampus();
        }
    }

    /// <summary>
    /// 创建优化版校园
    /// </summary>
    public void CreateOptimizedCampus()
    {
        Debug.Log("[校园创建器] 开始创建优化版校园...");

        // 1. 创建基础地面
        CreateGroundBase();

        // 2. 创建道路系统
        CreateRoadSystem();

        // 3. 创建功能分区
        CreateTeachingZone();    // 教学区
        CreateLivingZone();      // 生活区
        CreateSportsZone();      // 运动区
        CreateLandscapeZone();   // 景观区

        // 4. 创建中心广场
        CreateCentralPlaza();

        // 5. 环境美化
        CreateBorderTrees();     // 边界树木
        CreateRoadsideTrees();   // 道路旁树木
        CreatePublicFacilities(); // 公共设施

        // 6. 添加照明系统
        CreateLightingSystem();

        Debug.Log("[校园创建器] 优化版校园创建完成！");
    }

    /// <summary>
    /// 创建基础地面
    /// </summary>
    void CreateGroundBase()
    {
        // 主地面
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "校园主地面";
        ground.transform.localScale = new Vector3(campusSize.x / 10f, 1f, campusSize.y / 10f);

        Renderer groundRenderer = ground.GetComponent<Renderer>();
        Material groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = GetGroundColor();
        groundRenderer.material = groundMat;

        // 功能分区地面
        CreateZoneGround("教学区地面", teachingZoneOffset, 120, 80, GetTeachingZoneColor());
        CreateZoneGround("生活区地面", livingZoneOffset, 100, 80, GetLivingZoneColor());
        CreateZoneGround("运动区地面", sportsZoneOffset, 100, 80, GetSportsZoneColor());
        CreateZoneGround("景观区地面", landscapeZoneOffset, 120, 100, GetLandscapeZoneColor());
    }

    void CreateZoneGround(string name, Vector2 offset, float width, float length, Color color)
    {
        GameObject zoneGround = GameObject.CreatePrimitive(PrimitiveType.Plane);
        zoneGround.name = name;
        zoneGround.transform.position = new Vector3(offset.x, 0.01f, offset.y);
        zoneGround.transform.localScale = new Vector3(width / 10f, 1f, length / 10f);

        Renderer renderer = zoneGround.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        renderer.material = mat;
    }

    /// <summary>
    /// 创建道路系统
    /// </summary>
    void CreateRoadSystem()
    {
        // 主干道（十字形）
        CreateRoad("主干道-横向", new Vector3(0, 0.02f, 0), new Vector3(campusSize.x, 1f, mainRoadWidth));
        CreateRoad("主干道-纵向", new Vector3(0, 0.02f, 0), new Vector3(mainRoadWidth, 1f, campusSize.y));

        // 连接各功能区的次干道
        CreateRoad("教学区连接道", new Vector3(0, 0.02f, teachingZoneOffset.y / 2f), new Vector3(60, 1f, secondaryRoadWidth));
        CreateRoad("生活区连接道", new Vector3(livingZoneOffset.x / 2f, 0.02f, 0), new Vector3(secondaryRoadWidth, 1f, 60));
        CreateRoad("运动区连接道", new Vector3(sportsZoneOffset.x / 2f, 0.02f, 0), new Vector3(secondaryRoadWidth, 1f, 60));
        CreateRoad("景观区连接道", new Vector3(0, 0.02f, landscapeZoneOffset.y / 2f), new Vector3(60, 1f, secondaryRoadWidth));

        // 人行道
        CreateSidewalks();
    }

    void CreateRoad(string name, Vector3 position, Vector3 scale)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = name;
        road.transform.position = position;
        road.transform.localScale = scale;

        Renderer renderer = road.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = GetRoadColor();
        renderer.material = mat;
    }

    void CreateSidewalks()
    {
        // 沿主干道的人行道
        float offset = mainRoadWidth / 2f + sidewalkWidth / 2f;
        CreateRoad("北侧人行道", new Vector3(0, 0.015f, offset), new Vector3(campusSize.x, 1f, sidewalkWidth));
        CreateRoad("南侧人行道", new Vector3(0, 0.015f, -offset), new Vector3(campusSize.x, 1f, sidewalkWidth));
        CreateRoad("东侧人行道", new Vector3(offset, 0.015f, 0), new Vector3(sidewalkWidth, 1f, campusSize.y));
        CreateRoad("西侧人行道", new Vector3(-offset, 0.015f, 0), new Vector3(sidewalkWidth, 1f, campusSize.y));
    }

    /// <summary>
    /// 创建教学区
    /// </summary>
    void CreateTeachingZone()
    {
        Debug.Log("[校园创建器] 创建教学区...");

        // 教学楼群（两排）
        float startX = -((teachingBuildingCount - 1) * teachingBuildingSpacing) / 2f;

        // 第一排教学楼
        for (int i = 0; i < teachingBuildingCount; i++)
        {
            float x = startX + i * teachingBuildingSpacing;
            Vector3 position = new Vector3(x + teachingZoneOffset.x, teachingBuildingHeight / 2f, teachingZoneOffset.y - 15f);
            CreateTeachingBuilding($"教学楼A{i + 1}", position, i);
        }

        // 第二排教学楼
        for (int i = 0; i < teachingBuildingCount / 2; i++)
        {
            float x = startX + i * teachingBuildingSpacing * 2f;
            Vector3 position = new Vector3(x + teachingZoneOffset.x, teachingBuildingHeight / 2f, teachingZoneOffset.y + 15f);
            CreateTeachingBuilding($"教学楼B{i + 1}", position, i + 10);
        }

        // 行政楼
        CreateAdminBuilding("行政楼", new Vector3(teachingZoneOffset.x, 15f, teachingZoneOffset.y + 40f));

        // 图书馆
        CreateLibrary("图书馆", new Vector3(teachingZoneOffset.x - 40f, 10f, teachingZoneOffset.y));

        // 实验楼
        CreateLabBuilding("实验楼", new Vector3(teachingZoneOffset.x + 40f, 10f, teachingZoneOffset.y));

        // 教学区广场
        CreateZonePlaza("教学区广场", new Vector3(teachingZoneOffset.x, 0.03f, teachingZoneOffset.y), 30f);
    }

    void CreateTeachingBuilding(string name, Vector3 position, int buildingIndex)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 主体建筑
        CreateBuildingBody(building, teachingBuildingWidth, teachingBuildingHeight, teachingBuildingDepth,
                          GetBuildingWallColor(), GetBuildingRoofColor());

        // 添加窗户
        CreateWindows(building, teachingBuildingWidth, teachingBuildingHeight, teachingBuildingDepth);

        // 添加入口
        CreateBuildingEntrance(building);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateAdminBuilding(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 行政楼更高更宽
        CreateBuildingBody(building, 25f, 18f, 15f,
                          new Color(0.7f, 0.7f, 0.75f),
                          new Color(0.4f, 0.4f, 0.5f));

        CreateWindows(building, 25f, 18f, 15f);
        CreateBuildingEntrance(building);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLibrary(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 图书馆独特设计
        CreateBuildingBody(building, 20f, 12f, 20f,
                          new Color(0.8f, 0.75f, 0.7f),
                          new Color(0.5f, 0.4f, 0.3f));

        CreateWindows(building, 20f, 12f, 20f);

        // 图书馆标志
        CreateLibrarySign(building);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLabBuilding(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 实验楼
        CreateBuildingBody(building, 18f, 10f, 18f,
                          new Color(0.75f, 0.8f, 0.75f),
                          new Color(0.35f, 0.45f, 0.35f));

        CreateWindows(building, 18f, 10f, 18f);
        CreateBuildingEntrance(building);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建生活区
    /// </summary>
    void CreateLivingZone()
    {
        Debug.Log("[校园创建器] 创建生活区...");

        // 宿舍楼群
        float startX = livingZoneOffset.x - 30f;
        for (int i = 0; i < dormitoryCount; i++)
        {
            float z = livingZoneOffset.y - 20f + i * livingBuildingSpacing;
            Vector3 position = new Vector3(startX, dormitoryHeight / 2f, z);
            CreateDormitory($"宿舍楼{i + 1}", position);
        }

        // 食堂
        for (int i = 0; i < cafeteriaCount; i++)
        {
            float x = livingZoneOffset.x + 30f;
            float z = livingZoneOffset.y - 10f + i * 25f;
            Vector3 position = new Vector3(x, 6f, z);
            CreateCafeteria($"食堂{i + 1}", position);
        }

        // 超市
        CreateSupermarket("校园超市", new Vector3(livingZoneOffset.x + 50f, 5f, livingZoneOffset.y));

        // 生活区活动广场
        CreateZonePlaza("生活区广场", new Vector3(livingZoneOffset.x + 20f, 0.03f, livingZoneOffset.y), 20f);
    }

    void CreateDormitory(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 宿舍楼高层设计
        CreateBuildingBody(building, 15f, dormitoryHeight, 12f,
                          GetLivingZoneBuildingColor(),
                          new Color(0.5f, 0.4f, 0.3f));

        CreateWindows(building, 15f, dormitoryHeight, 12f);

        // 阳台
        CreateBalconies(building, 15f, dormitoryHeight, 12f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateCafeteria(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 食堂宽大设计
        CreateBuildingBody(building, 20f, 6f, 15f,
                          new Color(0.85f, 0.8f, 0.7f),
                          new Color(0.6f, 0.5f, 0.4f));

        CreateWindows(building, 20f, 6f, 15f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateSupermarket(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        CreateBuildingBody(building, 12f, 5f, 10f,
                          new Color(0.9f, 0.85f, 0.8f),
                          new Color(0.55f, 0.45f, 0.35f));

        CreateWindows(building, 12f, 5f, 10f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建运动区
    /// </summary>
    void CreateSportsZone()
    {
        Debug.Log("[校园创建器] 创建运动区...");

        // 主体育场
        CreateMainStadium("主体育场", new Vector3(sportsZoneOffset.x, 0.05f, sportsZoneOffset.y));

        // 篮球场
        for (int i = 0; i < basketballCourtCount; i++)
        {
            float x = sportsZoneOffset.x - 40f + (i % 2) * 20f;
            float z = sportsZoneOffset.y - 30f + (i / 2) * 20f;
            Vector3 position = new Vector3(x, 0.05f, z);
            CreateBasketballCourt($"篮球场{i + 1}", position);
        }

        // 排球场
        for (int i = 0; i < volleyballCourtCount; i++)
        {
            float x = sportsZoneOffset.x + 30f;
            float z = sportsZoneOffset.y - 20f + i * 18f;
            Vector3 position = new Vector3(x, 0.05f, z);
            CreateVolleyballCourt($"排球场{i + 1}", position);
        }

        // 网球场
        for (int i = 0; i < 2; i++)
        {
            float x = sportsZoneOffset.x + 50f;
            float z = sportsZoneOffset.y - 15f + i * 20f;
            Vector3 position = new Vector3(x, 0.05f, z);
            CreateTennisCourt($"网球场{i + 1}", position);
        }

        // 体育馆
        CreateGymnasium("室内体育馆", new Vector3(sportsZoneOffset.x - 30f, 8f, sportsZoneOffset.y + 40f));

        // 运动区休息区
        CreateRestArea("运动休息区", new Vector3(sportsZoneOffset.x + 40f, 0.05f, sportsZoneOffset.y + 30f));
    }

    void CreateMainStadium(string name, Vector3 position)
    {
        GameObject stadium = new GameObject(name);
        stadium.transform.position = position;

        // 跑道
        GameObject track = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        track.name = "跑道";
        track.transform.parent = stadium.transform;
        track.transform.localScale = new Vector3(mainStadiumRadius * 2f + 8f, 0.15f, mainStadiumRadius * 2f + 8f);

        Renderer trackRenderer = track.GetComponent<Renderer>();
        Material trackMat = new Material(Shader.Find("Standard"));
        trackMat.color = new Color(0.85f, 0.65f, 0.25f);
        trackRenderer.material = trackMat;

        // 草坪中心
        GameObject center = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        center.name = "草坪中心";
        center.transform.parent = stadium.transform;
        center.transform.localScale = new Vector3(mainStadiumRadius * 2f, 0.12f, mainStadiumRadius * 2f);

        Renderer centerRenderer = center.GetComponent<Renderer>();
        Material centerMat = new Material(Shader.Find("Standard"));
        centerMat.color = new Color(0.3f, 0.6f, 0.25f);
        centerRenderer.material = centerMat;

        // 看台
        CreateStands(stadium, mainStadiumRadius);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateStands(GameObject parent, float radius)
    {
        GameObject stands = new GameObject("看台");
        stands.transform.parent = parent.transform;
        stands.transform.position = new Vector3(0, 0, 0);

        // 创建环形看台（使用多个立方体围成圆环）
        int standSegments = 24;
        float standRadius = radius * 1.8f;
        for (int i = 0; i < standSegments; i++)
        {
            float angle = (360f / standSegments) * i * Mathf.Deg2Rad;
            GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stand.name = $"看台段_{i}";
            stand.transform.parent = stands.transform;

            float x = Mathf.Cos(angle) * standRadius;
            float z = Mathf.Sin(angle) * standRadius;
            stand.transform.position = new Vector3(x, 3f, z);
            stand.transform.rotation = Quaternion.Euler(0, -i * (360f / standSegments), 0);
            stand.transform.localScale = new Vector3(2f, 1f, 4f);

            Renderer renderer = stand.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.6f, 0.6f, 0.6f);
            renderer.material = mat;
        }
    }

    void CreateBasketballCourt(string name, Vector3 position)
    {
        GameObject court = new GameObject(name);
        court.transform.position = position;

        // 场地
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "场地";
        ground.transform.parent = court.transform;
        ground.transform.localScale = new Vector3(2.8f, 1f, 1.5f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.9f, 0.7f, 0.4f);
        renderer.material = mat;

        // 篮架
        CreateBasketballHoop(court, new Vector3(-7f, 3.5f, 0));
        CreateBasketballHoop(court, new Vector3(7f, 3.5f, 0));

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateBasketballHoop(GameObject parent, Vector3 position)
    {
        GameObject hoop = new GameObject("篮球架");
        hoop.transform.parent = parent.transform;
        hoop.transform.position = position;

        // 篮板
        GameObject backboard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backboard.name = "篮板";
        backboard.transform.parent = hoop.transform;
        backboard.transform.localPosition = new Vector3(0, 1f, 0);
        backboard.transform.localScale = new Vector3(0.2f, 1.5f, 1f);

        Renderer backboardRenderer = backboard.GetComponent<Renderer>();
        Material backboardMat = new Material(Shader.Find("Standard"));
        backboardMat.color = Color.white;
        backboardRenderer.material = backboardMat;

        // 篮筐（使用多个小球体模拟圆环）
        GameObject rimGroup = new GameObject("篮筐");
        rimGroup.transform.parent = hoop.transform;
        rimGroup.transform.position = new Vector3(0, 2.5f, 0.5f);

        int rimSegments = 12;
        float rimRadius = 0.3f;
        for (int i = 0; i < rimSegments; i++)
        {
            float angle = (360f / rimSegments) * i * Mathf.Deg2Rad;
            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            segment.name = $"篮框段_{i}";
            segment.transform.parent = rimGroup.transform;

            float x = Mathf.Cos(angle) * rimRadius;
            float z = Mathf.Sin(angle) * rimRadius;
            segment.transform.localPosition = new Vector3(x, 0, z);
            segment.transform.localScale = new Vector3(0.15f, 0.1f, 0.15f);

            Renderer renderer = segment.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1f, 0.3f, 0.1f);
            renderer.material = mat;
        }
    }

    void CreateVolleyballCourt(string name, Vector3 position)
    {
        GameObject court = new GameObject(name);
        court.transform.position = position;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "场地";
        ground.transform.parent = court.transform;
        ground.transform.localScale = new Vector2(1.8f, 0.9f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.95f, 0.85f, 0.55f);
        renderer.material = mat;

        // 网柱
        CreateNetPost(court, new Vector3(-4f, 1.5f, 0));
        CreateNetPost(court, new Vector3(4f, 1.5f, 0));

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateNetPost(GameObject parent, Vector3 position)
    {
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "网柱";
        post.transform.parent = parent.transform;
        post.transform.position = position;
        post.transform.localScale = new Vector3(0.1f, 3f, 0.1f);

        Renderer renderer = post.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.3f, 0.3f, 0.3f);
        renderer.material = mat;
    }

    void CreateTennisCourt(string name, Vector3 position)
    {
        GameObject court = new GameObject(name);
        court.transform.position = position;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "场地";
        ground.transform.parent = court.transform;
        ground.transform.localScale = new Vector2(1.6f, 0.8f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.4f, 0.7f, 0.3f);
        renderer.material = mat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateGymnasium(string name, Vector3 position)
    {
        GameObject gym = new GameObject(name);
        gym.transform.position = position;

        // 体育馆大跨度建筑
        CreateBuildingBody(gym, 40f, 16f, 30f,
                          new Color(0.7f, 0.75f, 0.8f),
                          new Color(0.4f, 0.45f, 0.5f));

        // 大型窗户
        CreateLargeWindows(gym, 40f, 16f, 30f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateRestArea(string name, Vector3 position)
    {
        GameObject restArea = new GameObject(name);
        restArea.transform.position = position;

        // 休息平台
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = "休息平台";
        platform.transform.parent = restArea.transform;
        platform.transform.localScale = new Vector3(15f, 0.2f, 10f);

        Renderer renderer = platform.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.8f, 0.75f, 0.65f);
        renderer.material = mat;

        // 长椅
        CreateBench(restArea, new Vector3(-4f, 0.2f, 0));
        CreateBench(restArea, new Vector3(4f, 0.2f, 0));

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建景观区
    /// </summary>
    void CreateLandscapeZone()
    {
        Debug.Log("[校园创建器] 创建景观区...");

        // 中心湖
        CreateCentralLake("中心湖", new Vector3(landscapeZoneOffset.x, 0.02f, landscapeZoneOffset.y));

        // 人工湖
        for (int i = 0; i < pondCount; i++)
        {
            float x = landscapeZoneOffset.x - 40f + i * 40f;
            float z = landscapeZoneOffset.y - 30f;
            Vector3 position = new Vector3(x, 0.02f, z);
            CreatePond($"人工湖{i + 1}", position, 8f + i * 2f);
        }

        // 景观树木
        for (int i = 0; i < landscapeTreeCount; i++)
        {
            Vector3 position = GetLandscapeTreePosition();
            CreateLandscapeTree($"景观树{i + 1}", position);
        }

        // 花园
        for (int i = 0; i < gardenCount; i++)
        {
            float x = landscapeZoneOffset.x - 30f + i * 15f;
            float z = landscapeZoneOffset.y + 30f;
            Vector3 position = new Vector3(x, 0, z);
            CreateGarden($"花园{i + 1}", position);
        }

        // 景观小径
        for (int i = 0; i < pathCount; i++)
        {
            Vector3 position = GetPathPosition(i);
            CreatePath($"景观小径{i + 1}", position);
        }

        // 亭子
        CreatePavilion("观景亭", new Vector3(landscapeZoneOffset.x + 40f, 0, landscapeZoneOffset.y - 20f));

        // 喷泉
        CreateFountain("中心喷泉", new Vector3(landscapeZoneOffset.x, 0.03f, landscapeZoneOffset.y));

        // 景观桥
        CreateBridge("景观桥", new Vector3(landscapeZoneOffset.x, 0.5f, landscapeZoneOffset.y + 25f));
    }

    void CreateCentralLake(string name, Vector3 position)
    {
        GameObject lake = new GameObject(name);
        lake.transform.position = position;

        GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        water.name = "湖水";
        water.transform.parent = lake.transform;
        water.transform.localScale = new Vector3(centralLakeRadius * 2f, 0.1f, centralLakeRadius * 2f);

        Renderer renderer = water.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.3f, 0.5f, 0.8f);
        mat.SetFloat("_Metallic", 0.8f);
        mat.SetFloat("_Glossiness", 0.9f);
        renderer.material = mat;

        // 湖边石
        CreateLakeBorder(lake, centralLakeRadius);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLakeBorder(GameObject parent, float radius)
    {
        GameObject border = new GameObject("湖边石");
        border.transform.parent = parent.transform;
        border.transform.position = new Vector3(0, 0.05f, 0);

        // 使用多个圆柱体围成湖边（替代Torus）
        int stoneCount = 32;
        for (int i = 0; i < stoneCount; i++)
        {
            float angle = (360f / stoneCount) * i * Mathf.Deg2Rad;
            GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stone.name = $"石边_{i}";
            stone.transform.parent = border.transform;

            float x = Mathf.Cos(angle) * (radius + 1.5f);
            float z = Mathf.Sin(angle) * (radius + 1.5f);
            stone.transform.position = new Vector3(x, 0.1f, z);

            stone.transform.localScale = new Vector3(1f, 0.2f, 1f);
            stone.transform.rotation = Quaternion.Euler(90f, 0, 0);

            Renderer renderer = stone.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.5f, 0.45f, 0.4f);
            renderer.material = mat;
        }
    }

    void CreatePond(string name, Vector3 position, float radius)
    {
        GameObject pond = new GameObject(name);
        pond.transform.position = position;

        GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        water.name = "湖水";
        water.transform.parent = pond.transform;
        water.transform.localScale = new Vector3(radius * 2f, 0.08f, radius * 2f);

        Renderer renderer = water.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.35f, 0.55f, 0.75f);
        mat.SetFloat("_Metallic", 0.7f);
        mat.SetFloat("_Glossiness", 0.8f);
        renderer.material = mat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLandscapeTree(string name, Vector3 position)
    {
        GameObject tree = new GameObject(name);
        tree.transform.position = position;

        // 树干
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, 3f, 0);
        trunk.transform.localScale = new Vector3(0.4f, 6f, 0.4f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.45f, 0.35f, 0.25f);
        trunkRenderer.material = trunkMat;

        // 树冠（多层）
        for (int i = 0; i < 3; i++)
        {
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = $"树冠{i + 1}";
            foliage.transform.parent = tree.transform;
            foliage.transform.localPosition = new Vector3(0, 5f + i * 1.5f, 0);
            foliage.transform.localScale = new Vector3(3f - i * 0.5f, 3f - i * 0.5f, 3f - i * 0.5f);

            Renderer foliageRenderer = foliage.GetComponent<Renderer>();
            Material foliageMat = new Material(Shader.Find("Standard"));
            foliageMat.color = GetTreeColor();
            foliageRenderer.material = foliageMat;
        }
    }

    Vector3 GetLandscapeTreePosition()
    {
        float x = Random.Range(landscapeZoneOffset.x - 50f, landscapeZoneOffset.x + 50f);
        float z = Random.Range(landscapeZoneOffset.y - 40f, landscapeZoneOffset.y + 40f);

        // 避开中心湖
        float distFromLake = Vector2.Distance(new Vector2(x, z), new Vector2(landscapeZoneOffset.x, landscapeZoneOffset.y));
        if (distFromLake < centralLakeRadius + 5f)
        {
            if (x > landscapeZoneOffset.x) x += centralLakeRadius + 10f;
            else x -= centralLakeRadius + 10f;
        }

        return new Vector3(x, 0, z);
    }

    void CreateGarden(string name, Vector3 position)
    {
        GameObject garden = new GameObject(name);
        garden.transform.position = position;

        // 花园地面
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "花园地面";
        ground.transform.parent = garden.transform;
        ground.transform.localScale = new Vector3(10f, 0.1f, 10f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.5f, 0.6f, 0.4f);
        renderer.material = mat;

        // 花坛
        for (int i = 0; i < 4; i++)
        {
            float x = (i % 2) * 5f - 2.5f;
            float z = (i / 2) * 5f - 2.5f;
            CreateFlowerBed(garden, new Vector3(x, 0.15f, z));
        }

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateFlowerBed(GameObject parent, Vector3 position)
    {
        GameObject bed = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bed.name = "花坛";
        bed.transform.parent = parent.transform;
        bed.transform.localPosition = position;
        bed.transform.localScale = new Vector3(2f, 0.3f, 2f);

        Renderer renderer = bed.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = GetRandomFlowerColor();
        renderer.material = mat;
    }

    void CreatePath(string name, Vector3 position)
    {
        GameObject path = new GameObject(name);
        path.transform.position = position;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "小径";
        ground.transform.parent = path.transform;
        ground.transform.localScale = new Vector3(0.6f, 1f, 0.2f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.7f, 0.65f, 0.55f);
        renderer.material = mat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    Vector3 GetPathPosition(int index)
    {
        float angle = (index / (float)pathCount) * 360f * Mathf.Deg2Rad;
        float radius = 30f;
        float x = landscapeZoneOffset.x + Mathf.Sin(angle) * radius;
        float z = landscapeZoneOffset.y + Mathf.Cos(angle) * radius;
        return new Vector3(x, 0, z);
    }

    void CreatePavilion(string name, Vector3 position)
    {
        GameObject pavilion = new GameObject(name);
        pavilion.transform.position = position;

        // 柱子
        for (int i = 0; i < 4; i++)
        {
            float x = (i % 2) * 6f - 3f;
            float z = (i / 2) * 6f - 3f;
            CreatePillar(pavilion, new Vector3(x, 3f, z));
        }

        // 屋顶（使用Cylinder模拟圆锥）
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roof.name = "屋顶";
        roof.transform.parent = pavilion.transform;
        roof.transform.position = new Vector3(0, 5.5f, 0);
        roof.transform.localScale = new Vector3(8f, 2f, 8f);
        roof.transform.rotation = Quaternion.Euler(0, 0, 0);

        Renderer roofRenderer = roof.GetComponent<Renderer>();
        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.color = new Color(0.6f, 0.4f, 0.2f);
        roofRenderer.material = roofMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreatePillar(GameObject parent, Vector3 position)
    {
        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pillar.name = "柱子";
        pillar.transform.parent = parent.transform;
        pillar.transform.localPosition = position;
        pillar.transform.localScale = new Vector3(0.3f, 6f, 0.3f);

        Renderer renderer = pillar.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.8f, 0.75f, 0.65f);
        renderer.material = mat;
    }

    void CreateFountain(string name, Vector3 position)
    {
        GameObject fountain = new GameObject(name);
        fountain.transform.position = position;

        // 基座
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseObj.name = "基座";
        baseObj.transform.parent = fountain.transform;
        baseObj.transform.localScale = new Vector3(4f, 0.3f, 4f);

        Renderer baseRenderer = baseObj.GetComponent<Renderer>();
        Material baseMat = new Material(Shader.Find("Standard"));
        baseMat.color = new Color(0.6f, 0.6f, 0.6f);
        baseRenderer.material = baseMat;

        // 中心柱
        GameObject center = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        center.name = "中心柱";
        center.transform.parent = fountain.transform;
        center.transform.position = new Vector3(0, 2f, 0);
        center.transform.localScale = new Vector3(0.5f, 4f, 0.5f);

        Renderer centerRenderer = center.GetComponent<Renderer>();
        Material centerMat = new Material(Shader.Find("Standard"));
        centerMat.color = new Color(0.8f, 0.8f, 0.8f);
        centerMat.SetFloat("_Metallic", 0.9f);
        centerMat.SetFloat("_Glossiness", 0.95f);
        centerRenderer.material = centerMat;

        // 顶部装饰
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        top.name = "顶部装饰";
        top.transform.parent = fountain.transform;
        top.transform.position = new Vector3(0, 4f, 0);
        top.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);

        Renderer topRenderer = top.GetComponent<Renderer>();
        Material topMat = new Material(Shader.Find("Standard"));
        topMat.color = new Color(0.9f, 0.9f, 0.85f);
        topMat.SetFloat("_Metallic", 0.95f);
        topMat.SetFloat("_Glossiness", 0.98f);
        topRenderer.material = topMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateBridge(string name, Vector3 position)
    {
        GameObject bridge = new GameObject(name);
        bridge.transform.position = position;

        // 桥面
        GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.name = "桥面";
        deck.transform.parent = bridge.transform;
        deck.transform.localScale = new Vector3(15f, 0.3f, 4f);

        Renderer deckRenderer = deck.GetComponent<Renderer>();
        Material deckMat = new Material(Shader.Find("Standard"));
        deckMat.color = new Color(0.7f, 0.5f, 0.3f);
        deckRenderer.material = deckMat;

        // 栏杆
        CreateRailing(bridge, new Vector3(0, 1f, 2f), true);
        CreateRailing(bridge, new Vector3(0, 1f, -2f), false);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateRailing(GameObject parent, Vector3 position, bool isFront)
    {
        GameObject railing = new GameObject("栏杆");
        railing.transform.parent = parent.transform;
        railing.transform.localPosition = position;

        // 横杆
        GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rail.name = "横杆";
        rail.transform.parent = railing.transform;
        rail.transform.localScale = new Vector3(15f, 0.1f, 0.1f);

        Renderer railRenderer = rail.GetComponent<Renderer>();
        Material railMat = new Material(Shader.Find("Standard"));
        railMat.color = new Color(0.65f, 0.45f, 0.25f);
        railRenderer.material = railMat;

        // 竖杆
        for (int i = 0; i < 5; i++)
        {
            float x = -6f + i * 3f;
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = $"竖杆{i + 1}";
            post.transform.parent = railing.transform;
            post.transform.localPosition = new Vector3(x, 0, 0);
            post.transform.localScale = new Vector3(0.1f, 1f, 0.1f);
            post.GetComponent<Renderer>().material = railMat;
        }
    }

    /// <summary>
    /// 创建中心广场
    /// </summary>
    void CreateCentralPlaza()
    {
        Debug.Log("[校园创建器] 创建中心广场...");

        GameObject plaza = new GameObject("中心广场");
        plaza.transform.position = new Vector3(0, 0.03f, 0);

        // 广场地面
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ground.name = "广场地面";
        ground.transform.parent = plaza.transform;
        ground.transform.localScale = new Vector3(40f, 0.15f, 40f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.85f, 0.8f, 0.7f);
        renderer.material = mat;

        // 中心雕塑
        CreateMonument(plaza, new Vector3(0, 3f, 0));

        // 环形花坛
        for (int i = 0; i < 8; i++)
        {
            float angle = (i / 8f) * 360f * Mathf.Deg2Rad;
            float radius = 12f;
            float x = Mathf.Sin(angle) * radius;
            float z = Mathf.Cos(angle) * radius;
            CreateCircularFlowerBed(plaza, new Vector3(x, 0.1f, z));
        }

        Debug.Log("[校园创建器] 中心广场创建完成");
    }

    void CreateMonument(GameObject parent, Vector3 position)
    {
        GameObject monument = new GameObject("中心雕塑");
        monument.transform.parent = parent.transform;
        monument.transform.localPosition = position;

        // 基座
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseObj.name = "基座";
        baseObj.transform.parent = monument.transform;
        baseObj.transform.localScale = new Vector3(4f, 1f, 4f);

        Renderer baseRenderer = baseObj.GetComponent<Renderer>();
        Material baseMat = new Material(Shader.Find("Standard"));
        baseMat.color = new Color(0.5f, 0.5f, 0.5f);
        baseRenderer.material = baseMat;

        // 柱体
        GameObject column = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        column.name = "柱体";
        column.transform.parent = monument.transform;
        column.transform.position = new Vector3(0, 3f, 0);
        column.transform.localScale = new Vector3(2f, 4f, 2f);

        Renderer columnRenderer = column.GetComponent<Renderer>();
        Material columnMat = new Material(Shader.Find("Standard"));
        columnMat.color = new Color(0.7f, 0.7f, 0.7f);
        columnRenderer.material = columnMat;

        // 顶部
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        top.name = "顶部";
        top.transform.parent = monument.transform;
        top.transform.position = new Vector3(0, 6f, 0);
        top.transform.localScale = new Vector3(3f, 3f, 3f);

        Renderer topRenderer = top.GetComponent<Renderer>();
        Material topMat = new Material(Shader.Find("Standard"));
        topMat.color = new Color(0.85f, 0.85f, 0.85f);
        topMat.SetFloat("_Metallic", 0.9f);
        topMat.SetFloat("_Glossiness", 0.95f);
        topRenderer.material = topMat;
    }

    void CreateCircularFlowerBed(GameObject parent, Vector3 position)
    {
        GameObject bed = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bed.name = "花坛";
        bed.transform.parent = parent.transform;
        bed.transform.localPosition = position;
        bed.transform.localScale = new Vector3(3f, 0.2f, 3f);

        Renderer renderer = bed.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = GetRandomFlowerColor();
        renderer.material = mat;
    }

    void CreateZonePlaza(string name, Vector3 position, float radius)
    {
        GameObject plaza = new GameObject(name);
        plaza.transform.position = position;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ground.name = "广场地面";
        ground.transform.parent = plaza.transform;
        ground.transform.localScale = new Vector3(radius * 2f, 0.1f, radius * 2f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.8f, 0.78f, 0.72f);
        renderer.material = mat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建边界树木
    /// </summary>
    void CreateBorderTrees()
    {
        Debug.Log("[校园创建器] 创建边界树木...");

        float halfWidth = campusSize.x / 2f;
        float halfLength = campusSize.y / 2f;

        // 北侧边界
        for (int i = 0; i < borderTreeCount / 4; i++)
        {
            float x = -halfWidth + (i / (borderTreeCount / 4f)) * campusSize.x;
            CreateBorderTree(new Vector3(x, 0, halfLength - 5f));
        }

        // 南侧边界
        for (int i = 0; i < borderTreeCount / 4; i++)
        {
            float x = -halfWidth + (i / (borderTreeCount / 4f)) * campusSize.x;
            CreateBorderTree(new Vector3(x, 0, -halfLength + 5f));
        }

        // 东侧边界
        for (int i = 0; i < borderTreeCount / 4; i++)
        {
            float z = -halfLength + (i / (borderTreeCount / 4f)) * campusSize.y;
            CreateBorderTree(new Vector3(halfWidth - 5f, 0, z));
        }

        // 西侧边界
        for (int i = 0; i < borderTreeCount / 4; i++)
        {
            float z = -halfLength + (i / (borderTreeCount / 4f)) * campusSize.y;
            CreateBorderTree(new Vector3(-halfWidth + 5f, 0, z));
        }

        Debug.Log("[校园创建器] 边界树木创建完成");
    }

    void CreateBorderTree(Vector3 position)
    {
        GameObject tree = new GameObject($"边界树_{position.x}_{position.z}");
        tree.transform.position = position;

        // 树干
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, 4f, 0);
        trunk.transform.localScale = new Vector3(0.6f, 8f, 0.6f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.4f, 0.3f, 0.2f);
        trunkRenderer.material = trunkMat;

        // 树冠
        GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliage.name = "树冠";
        foliage.transform.parent = tree.transform;
        foliage.transform.localPosition = new Vector3(0, 8f, 0);
        foliage.transform.localScale = new Vector3(4f, 4f, 4f);

        Renderer foliageRenderer = foliage.GetComponent<Renderer>();
        Material foliageMat = new Material(Shader.Find("Standard"));
        foliageMat.color = new Color(0.25f, 0.5f, 0.2f);
        foliageRenderer.material = foliageMat;
    }

    /// <summary>
    /// 创建道路旁树木
    /// </summary>
    void CreateRoadsideTrees()
    {
        Debug.Log("[校园创建器] 创建道路旁树木...");

        // 主干道两侧
        float spacing = campusSize.x / (roadsideTreeCount / 2f);
        for (int i = 0; i < roadsideTreeCount / 2; i++)
        {
            float x = -campusSize.x / 2f + spacing * i + spacing / 2f;
            float z = mainRoadWidth + 3f;
            CreateRoadsideTree(new Vector3(x, 0, z));
            CreateRoadsideTree(new Vector3(x, 0, -z));
        }

        Debug.Log("[校园创建器] 道路旁树木创建完成");
    }

    void CreateRoadsideTree(Vector3 position)
    {
        GameObject tree = new GameObject($"路边树_{position.x}_{position.z}");
        tree.transform.position = position;

        // 树干
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, 3f, 0);
        trunk.transform.localScale = new Vector3(0.3f, 6f, 0.3f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.45f, 0.35f, 0.25f);
        trunkRenderer.material = trunkMat;

        // 树冠
        GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliage.name = "树冠";
        foliage.transform.parent = tree.transform;
        foliage.transform.localPosition = new Vector3(0, 6f, 0);
        foliage.transform.localScale = new Vector3(3f, 3f, 3f);

        Renderer foliageRenderer = foliage.GetComponent<Renderer>();
        Material foliageMat = new Material(Shader.Find("Standard"));
        foliageMat.color = new Color(0.3f, 0.55f, 0.25f);
        foliageRenderer.material = foliageMat;
    }

    /// <summary>
    /// 创建公共设施
    /// </summary>
    void CreatePublicFacilities()
    {
        Debug.Log("[校园创建器] 创建公共设施...");

        for (int i = 0; i < facilityCount; i++)
        {
            Vector3 position = GetRandomFacilityPosition();
            int facilityType = Random.Range(0, 3);

            switch (facilityType)
            {
                case 0:
                    CreateBenchPublic($"长椅_{i + 1}", position);
                    break;
                case 1:
                    CreateTrashCan($"垃圾桶_{i + 1}", position);
                    break;
                case 2:
                    CreateSignboard($"指示牌_{i + 1}", position);
                    break;
            }
        }

        Debug.Log("[校园创建器] 公共设施创建完成");
    }

    Vector3 GetRandomFacilityPosition()
    {
        float x = Random.Range(-campusSize.x / 2f + 10f, campusSize.x / 2f - 10f);
        float z = Random.Range(-campusSize.y / 2f + 10f, campusSize.y / 2f - 10f);

        // 避开道路
        if (Mathf.Abs(x) < mainRoadWidth + 2f || Mathf.Abs(z) < mainRoadWidth + 2f)
        {
            if (Mathf.Abs(x) < mainRoadWidth + 2f)
                x += mainRoadWidth + 5f;
            else
                z += mainRoadWidth + 5f;
        }

        return new Vector3(x, 0, z);
    }

    void CreateBenchPublic(string name, Vector3 position)
    {
        GameObject bench = new GameObject(name);
        bench.transform.position = position;

        CreateBench(bench, Vector3.zero);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateTrashCan(string name, Vector3 position)
    {
        GameObject trashCan = new GameObject(name);
        trashCan.transform.position = position;

        GameObject can = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        can.name = "垃圾桶";
        can.transform.parent = trashCan.transform;
        can.transform.localPosition = new Vector3(0, 0.6f, 0);
        can.transform.localScale = new Vector3(0.5f, 1.2f, 0.5f);

        Renderer renderer = can.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.2f, 0.6f, 0.2f);
        renderer.material = mat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateSignboard(string name, Vector3 position)
    {
        GameObject signboard = new GameObject(name);
        signboard.transform.position = position;

        // 立柱
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "立柱";
        post.transform.parent = signboard.transform;
        post.transform.localPosition = new Vector3(0, 1.5f, 0);
        post.transform.localScale = new Vector3(0.1f, 3f, 0.1f);

        Renderer postRenderer = post.GetComponent<Renderer>();
        Material postMat = new Material(Shader.Find("Standard"));
        postMat.color = new Color(0.3f, 0.3f, 0.3f);
        postRenderer.material = postMat;

        // 指示牌
        GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = "指示牌";
        sign.transform.parent = signboard.transform;
        sign.transform.localPosition = new Vector3(0, 3f, 0.3f);
        sign.transform.localScale = new Vector3(1.5f, 1f, 0.1f);

        Renderer signRenderer = sign.GetComponent<Renderer>();
        Material signMat = new Material(Shader.Find("Standard"));
        signMat.color = new Color(0.9f, 0.85f, 0.2f);
        signRenderer.material = signMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建照明系统
    /// </summary>
    void CreateLightingSystem()
    {
        Debug.Log("[校园创建器] 创建照明系统...");

        // 主干道路灯
        float spacing = campusSize.x / 16f;
        for (int i = 0; i < 16; i++)
        {
            float x = -campusSize.x / 2f + spacing * i + spacing / 2f;
            CreateStreetLight($"路灯_横向_{i + 1}", new Vector3(x, 0, mainRoadWidth + 4f));
            CreateStreetLight($"路灯_横向_{i + 1}_对侧", new Vector3(x, 0, -mainRoadWidth - 4f));
        }

        // 纵向路灯
        for (int i = 0; i < 16; i++)
        {
            float z = -campusSize.y / 2f + spacing * i + spacing / 2f;
            CreateStreetLight($"路灯_纵向_{i + 1}", new Vector3(mainRoadWidth + 4f, 0, z));
            CreateStreetLight($"路灯_纵向_{i + 1}_对侧", new Vector3(-mainRoadWidth - 4f, 0, z));
        }

        Debug.Log("[校园创建器] 照明系统创建完成");
    }

    void CreateStreetLight(string name, Vector3 position)
    {
        GameObject light = new GameObject(name);
        light.transform.position = position;

        // 灯杆
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "灯杆";
        pole.transform.parent = light.transform;
        pole.transform.localPosition = new Vector3(0, 5f, 0);
        pole.transform.localScale = new Vector3(0.15f, 10f, 0.15f);

        Renderer poleRenderer = pole.GetComponent<Renderer>();
        Material poleMat = new Material(Shader.Find("Standard"));
        poleMat.color = new Color(0.25f, 0.25f, 0.25f);
        poleRenderer.material = poleMat;

        // 灯头
        GameObject lampHead = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lampHead.name = "灯头";
        lampHead.transform.parent = light.transform;
        lampHead.transform.localPosition = new Vector3(0, 10f, 0);
        lampHead.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);

        Renderer lampHeadRenderer = lampHead.GetComponent<Renderer>();
        Material lampMat = new Material(Shader.Find("Standard"));
        lampMat.color = new Color(1f, 0.98f, 0.9f);
        lampMat.SetFloat("_Metallic", 0.9f);
        lampMat.SetFloat("_Glossiness", 0.98f);
        lampHeadRenderer.material = lampMat;
    }

    // ==================== 辅助方法 ====================

    void CreateBuildingBody(GameObject parent, float width, float height, float depth, Color wallColor, Color roofColor)
    {
        // 墙壁
        GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walls.name = "墙壁";
        walls.transform.parent = parent.transform;
        walls.transform.localPosition = Vector3.zero;
        walls.transform.localScale = new Vector3(width, height, depth);

        Renderer wallRenderer = walls.GetComponent<Renderer>();
        Material wallMat = new Material(Shader.Find("Standard"));
        wallMat.color = wallColor;
        wallRenderer.material = wallMat;

        // 屋顶
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roof.name = "屋顶";
        roof.transform.parent = parent.transform;
        roof.transform.localPosition = new Vector3(0, height / 2f + 1f, 0);
        roof.transform.localScale = new Vector3(width * 0.8f, 2f, depth * 0.8f);

        Renderer roofRenderer = roof.GetComponent<Renderer>();
        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.color = roofColor;
        roofRenderer.material = roofMat;
    }

    void CreateWindows(GameObject parent, float width, float height, float depth)
    {
        int windowRows = Mathf.FloorToInt(height / 3f);
        int windowCols = Mathf.FloorToInt(width / 3f);

        for (int row = 0; row < windowRows; row++)
        {
            for (int col = 0; col < windowCols; col++)
            {
                float x = -width / 2f + (col + 0.5f) * (width / windowCols) + width / (windowCols * 2f) - width / (windowCols * 2);
                float y = -height / 2f + (row + 0.5f) * (height / windowRows) + 1f;
                float z = depth / 2f;

                // 前窗户
                CreateWindow(parent, new Vector3(x, y, z), new Vector3(1.5f, 2f, 0.1f));
                // 后窗户
                CreateWindow(parent, new Vector3(x, y, -z), new Vector3(1.5f, 2f, 0.1f));
            }
        }
    }

    void CreateWindow(GameObject parent, Vector3 position, Vector3 scale)
    {
        GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cube);
        window.name = "窗户";
        window.transform.parent = parent.transform;
        window.transform.localPosition = position;
        window.transform.localScale = scale;

        Renderer renderer = window.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.6f, 0.7f, 0.9f);
        mat.SetFloat("_Metallic", 0.8f);
        mat.SetFloat("_Glossiness", 0.9f);
        renderer.material = mat;
    }

    void CreateLargeWindows(GameObject parent, float width, float height, float depth)
    {
        // 大型玻璃幕墙窗户
        int windowCount = 4;
        for (int i = 0; i < windowCount; i++)
        {
            float x = -width / 2f + (i + 0.5f) * (width / windowCount);
            float y = 0f;
            float z = depth / 2f;

            CreateWindow(parent, new Vector3(x, y, z), new Vector3(width / windowCount - 0.5f, height * 0.7f, 0.1f));
        }
    }

    void CreateBuildingEntrance(GameObject parent)
    {
        GameObject entrance = new GameObject("入口");
        entrance.transform.parent = parent.transform;

        // 入口门框
        GameObject doorFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorFrame.name = "门框";
        doorFrame.transform.parent = entrance.transform;
        doorFrame.transform.localPosition = new Vector3(0, 0f, 0f);
        doorFrame.transform.localScale = new Vector3(3f, 4f, 0.2f);

        Renderer renderer = doorFrame.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.5f, 0.4f, 0.3f);
        renderer.material = mat;
    }

    void CreateBalconies(GameObject parent, float width, float height, float depth)
    {
        int balconyCount = Mathf.FloorToInt(height / 4f);
        for (int i = 0; i < balconyCount; i++)
        {
            float y = -height / 2f + (i + 0.5f) * (height / balconyCount) + 1f;
            CreateBalcony(parent, new Vector3(0, y, depth / 2f + 0.5f));
        }
    }

    void CreateBalcony(GameObject parent, Vector3 position)
    {
        GameObject balcony = GameObject.CreatePrimitive(PrimitiveType.Cube);
        balcony.name = "阳台";
        balcony.transform.parent = parent.transform;
        balcony.transform.localPosition = position;
        balcony.transform.localScale = new Vector3(4f, 0.2f, 1.5f);

        Renderer renderer = balcony.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.7f, 0.65f, 0.55f);
        renderer.material = mat;

        // 栏杆
        CreateBalconyRailing(balcony);
    }

    void CreateBalconyRailing(GameObject parent)
    {
        GameObject railing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        railing.name = "栏杆";
        railing.transform.parent = parent.transform;
        railing.transform.localPosition = new Vector3(0, 1f, 0.5f);
        railing.transform.localScale = new Vector3(4f, 1.8f, 0.1f);

        Renderer renderer = railing.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.6f, 0.55f, 0.45f);
        renderer.material = mat;
    }

    void CreateLibrarySign(GameObject parent)
    {
        GameObject sign = new GameObject("图书馆标志");
        sign.transform.parent = parent.transform;
        sign.transform.position = new Vector3(0, 8f, 0);

        GameObject signPlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        signPlate.name = "标志牌";
        signPlate.transform.parent = sign.transform;
        signPlate.transform.localPosition = Vector3.zero;
        signPlate.transform.localScale = new Vector3(8f, 2f, 0.2f);

        Renderer renderer = signPlate.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.9f, 0.85f, 0.75f);
        renderer.material = mat;
    }

    void CreateBench(GameObject parent, Vector3 position)
    {
        // 座椅
        GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.name = "座椅";
        seat.transform.parent = parent.transform;
        seat.transform.localPosition = position + new Vector3(0, 0.4f, 0);
        seat.transform.localScale = new Vector3(2f, 0.15f, 0.6f);

        Renderer seatRenderer = seat.GetComponent<Renderer>();
        Material seatMat = new Material(Shader.Find("Standard"));
        seatMat.color = new Color(0.6f, 0.45f, 0.3f);
        seatRenderer.material = seatMat;

        // 靠背
        GameObject backrest = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backrest.name = "靠背";
        backrest.transform.parent = parent.transform;
        backrest.transform.localPosition = position + new Vector3(0, 0.8f, -0.2f);
        backrest.transform.localScale = new Vector3(2f, 0.5f, 0.1f);

        Renderer backrestRenderer = backrest.GetComponent<Renderer>();
        backrestRenderer.material = seatMat;
    }

    // ==================== 颜色获取方法 ====================

    Color GetGroundColor()
    {
        switch (colorScheme)
        {
            case ColorScheme.Modern:
                return new Color(0.3f, 0.4f, 0.25f);
            case ColorScheme.Traditional:
                return new Color(0.35f, 0.45f, 0.3f);
            case ColorScheme.Eco:
                return new Color(0.25f, 0.35f, 0.2f);
            case ColorScheme.Academic:
                return new Color(0.4f, 0.45f, 0.35f);
            default:
                return new Color(0.3f, 0.4f, 0.25f);
        }
    }

    Color GetRoadColor()
    {
        return new Color(0.35f, 0.35f, 0.35f);
    }

    Color GetTeachingZoneColor()
    {
        switch (colorScheme)
        {
            case ColorScheme.Modern:
                return new Color(0.4f, 0.45f, 0.35f);
            case ColorScheme.Traditional:
                return new Color(0.45f, 0.5f, 0.4f);
            case ColorScheme.Eco:
                return new Color(0.35f, 0.4f, 0.3f);
            case ColorScheme.Academic:
                return new Color(0.5f, 0.55f, 0.45f);
            default:
                return new Color(0.4f, 0.45f, 0.35f);
        }
    }

    Color GetLivingZoneColor()
    {
        switch (colorScheme)
        {
            case ColorScheme.Modern:
                return new Color(0.45f, 0.5f, 0.4f);
            case ColorScheme.Traditional:
                return new Color(0.5f, 0.55f, 0.45f);
            case ColorScheme.Eco:
                return new Color(0.4f, 0.45f, 0.35f);
            case ColorScheme.Academic:
                return new Color(0.55f, 0.6f, 0.5f);
            default:
                return new Color(0.45f, 0.5f, 0.4f);
        }
    }

    Color GetSportsZoneColor()
    {
        return new Color(0.65f, 0.7f, 0.5f);
    }

    Color GetLandscapeZoneColor()
    {
        switch (colorScheme)
        {
            case ColorScheme.Modern:
                return new Color(0.35f, 0.45f, 0.3f);
            case ColorScheme.Traditional:
                return new Color(0.4f, 0.5f, 0.35f);
            case ColorScheme.Eco:
                return new Color(0.3f, 0.4f, 0.25f);
            case ColorScheme.Academic:
                return new Color(0.45f, 0.55f, 0.4f);
            default:
                return new Color(0.35f, 0.45f, 0.3f);
        }
    }

    Color GetBuildingWallColor()
    {
        switch (colorScheme)
        {
            case ColorScheme.Modern:
                return new Color(0.85f, 0.85f, 0.8f);
            case ColorScheme.Traditional:
                return new Color(0.9f, 0.85f, 0.75f);
            case ColorScheme.Eco:
                return new Color(0.85f, 0.9f, 0.85f);
            case ColorScheme.Academic:
                return new Color(0.88f, 0.86f, 0.82f);
            default:
                return new Color(0.85f, 0.85f, 0.8f);
        }
    }

    Color GetBuildingRoofColor()
    {
        switch (colorScheme)
        {
            case ColorScheme.Modern:
                return new Color(0.45f, 0.45f, 0.5f);
            case ColorScheme.Traditional:
                return new Color(0.6f, 0.4f, 0.3f);
            case ColorScheme.Eco:
                return new Color(0.35f, 0.5f, 0.3f);
            case ColorScheme.Academic:
                return new Color(0.5f, 0.45f, 0.4f);
            default:
                return new Color(0.45f, 0.45f, 0.5f);
        }
    }

    Color GetLivingZoneBuildingColor()
    {
        return new Color(0.8f, 0.85f, 0.8f);
    }

    Color GetTreeColor()
    {
        Color[] colors = new Color[]
        {
            new Color(0.2f, 0.5f, 0.2f),
            new Color(0.25f, 0.55f, 0.25f),
            new Color(0.3f, 0.6f, 0.3f),
            new Color(0.15f, 0.45f, 0.15f),
            new Color(0.35f, 0.65f, 0.35f)
        };
        return colors[Random.Range(0, colors.Length)];
    }

    Color GetRandomFlowerColor()
    {
        Color[] colors = new Color[]
        {
            new Color(1f, 0.8f, 0.2f),   // 黄色
            new Color(1f, 0.5f, 0.3f),   // 橙色
            new Color(1f, 0.3f, 0.3f),   // 红色
            new Color(0.9f, 0.6f, 0.9f), // 粉色
            new Color(0.7f, 0.5f, 1f),   // 紫色
            new Color(0.9f, 0.9f, 0.3f)  // 浅黄
        };
        return colors[Random.Range(0, colors.Length)];
    }
}
