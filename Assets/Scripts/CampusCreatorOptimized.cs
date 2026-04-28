using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 相机控制器 - 允许在游戏模式中控制视角
/// </summary>
public class CameraController : MonoBehaviour
{
    public float moveSpeed = 50f;
    public float rotateSpeed = 3f;
    public float zoomSpeed = 20f;
    
    [HideInInspector]
    public float rotationX = 45f;
    [HideInInspector]
    public float rotationY = 0f;
    private bool isRotating = false;
    private bool initialized = false;
    
    void Start()
    {
        Debug.Log("[CameraController] 相机控制器已启动！按 WASD移动, 鼠标右键旋转, 滚轮调整高度");
        initialized = true;
    }
    
    void Update()
    {
        if (!initialized)
        {
            rotationX = transform.eulerAngles.x;
            rotationY = transform.eulerAngles.y;
            initialized = true;
        }
        
        // 鼠标右键旋转视角
        if (Input.GetMouseButtonDown(1))
        {
            isRotating = true;
        }
        if (Input.GetMouseButtonUp(1))
        {
            isRotating = false;
        }
        
        if (isRotating)
        {
            rotationY += Input.GetAxis("Mouse X") * rotateSpeed;
            rotationX -= Input.GetAxis("Mouse Y") * rotateSpeed;
            rotationX = Mathf.Clamp(rotationX, 5f, 85f);
            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }
        
        // WASD 移动
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        Vector3 forward = transform.forward;
        forward.y = 0;
        if (forward.magnitude < 0.1f) forward = Vector3.forward;
        forward.Normalize();
        
        Vector3 right = transform.right;
        right.y = 0;
        if (right.magnitude < 0.1f) right = Vector3.right;
        right.Normalize();
        
        Vector3 movement = (forward * vertical + right * horizontal) * moveSpeed * Time.deltaTime;
        transform.position += movement;
        
        // 鼠标滚轮调整高度
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            Vector3 pos = transform.position;
            pos.y -= scroll * zoomSpeed * 5f;
            pos.y = Mathf.Clamp(pos.y, 10f, 600f);
            transform.position = pos;
        }
        
        // Q/E 键上下移动
        if (Input.GetKey(KeyCode.Q))
        {
            Vector3 pos = transform.position;
            pos.y -= moveSpeed * Time.deltaTime;
            pos.y = Mathf.Clamp(pos.y, 10f, 600f);
            transform.position = pos;
        }
        if (Input.GetKey(KeyCode.E))
        {
            Vector3 pos = transform.position;
            pos.y += moveSpeed * Time.deltaTime;
            pos.y = Mathf.Clamp(pos.y, 10f, 600f);
            transform.position = pos;
        }
    }
}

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

    /// <summary>
    /// Unity菜单选项，用于手动触发
    /// </summary>
    [ContextMenu("重建校园场景")]
    public void RebuildCampus()
    {
        CreateOptimizedCampus();
    }

    /// <summary>
    /// 清理校园场景
    /// </summary>
    [ContextMenu("清理校园场景")]
    public void CleanCampus()
    {
        ClearOldCampus();
    }

    [Header("=== 校园总览 ===")]
    [Tooltip("校园总尺寸（米）")]
    public Vector2 campusSize = new Vector2(450, 450);
    [Tooltip("主色调方案")]
    public ColorScheme colorScheme = ColorScheme.Modern;
    [Tooltip("建筑风格")]
    public BuildingStyle buildingStyle = BuildingStyle.Modern;

    [Header("=== 功能分区设置 ===")]
    [Tooltip("教学区位置偏移")]
    public Vector2 teachingZoneOffset = new Vector2(0, 100);

    // 内部变量
    private Transform campusRootParent;  // 校园根对象
    private string[] campusObjectPrefixes = new string[]
    {
        "校园", "教学区", "生活区", "运动区", "景观区", "道路", "广场", "中心",
        "行政楼", "教学楼", "实验楼", "图书馆", "宿舍楼", "食堂", "超市",
        "体育场", "体育馆", "篮球场", "排球场", "网球场", "湖", "喷泉",
        "树木", "景观", "灌木", "路灯", "长椅", "垃圾桶", "指示牌", "公告栏",
        "主干道", "人行道", "连接道"
    };
    [Tooltip("生活区位置偏移")]
    public Vector2 livingZoneOffset = new Vector2(-150, -70);
    [Tooltip("运动区位置偏移")]
    public Vector2 sportsZoneOffset = new Vector2(150, -70);
    [Tooltip("景观区位置偏移")]
    public Vector2 landscapeZoneOffset = new Vector2(0, -150);

    [Header("=== 教学区设置 ===")]
    [Tooltip("教学楼数量")]
    public int teachingBuildingCount = 4;
    [Tooltip("教学楼高度（米）")]
    public float teachingBuildingHeight = 12f;
    [Tooltip("教学楼宽度（米）")]
    public float teachingBuildingWidth = 14f;
    [Tooltip("教学楼深度（米）")]
    public float teachingBuildingDepth = 18f;
    [Tooltip("教学楼间距（米）")]
    public float teachingBuildingSpacing = 45f;

    [Header("=== 生活区设置 ===")]
    [Tooltip("宿舍楼数量")]
    public int dormitoryCount = 3;
    [Tooltip("宿舍楼高度（米）")]
    public float dormitoryHeight = 18f;
    [Tooltip("食堂数量")]
    public int cafeteriaCount = 2;
    [Tooltip("生活区建筑间距（米）")]
    public float livingBuildingSpacing = 35f;

    [Header("=== 运动区设置 ===")]
    [Tooltip("主体育场半径（米）")]
    public float mainStadiumRadius = 30f;
    [Tooltip("篮球场数量")]
    public int basketballCourtCount = 3;
    [Tooltip("排球场数量")]
    public int volleyballCourtCount = 2;
    [Tooltip("运动区间距（米）")]
    public float sportsSpacing = 25f;

    [Header("=== 景观区设置 ===")]
    [Tooltip("中心湖半径（米）")]
    public float centralLakeRadius = 20f;
    [Tooltip("人工湖数量")]
    public int pondCount = 2;
    [Tooltip("景观树木数量")]
    public int landscapeTreeCount = 8;
    [Tooltip("花园数量")]
    public int gardenCount = 4;
    [Tooltip("景观小径数量")]
    public int pathCount = 4;

    [Header("=== 道路系统设置 ===")]
    [Tooltip("主干道宽度（米）")]
    public float mainRoadWidth = 12f;
    [Tooltip("次干道宽度（米）")]
    public float secondaryRoadWidth = 8f;
    [Tooltip("人行道宽度（米）")]
    public float sidewalkWidth = 3f;

    [Header("=== 环境美化设置 ===")]
    [Tooltip("边界树木数量")]
    public int borderTreeCount = 10;
    [Tooltip("道路旁树木数量")]
    public int roadsideTreeCount = 7;
    [Tooltip("景观灌木丛数量")]
    public int shrubCount = 15;
    [Tooltip("公共设施数量（长椅、垃圾桶等）")]
    public int facilityCount = 25;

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

        // 0. 清理旧的校园物体
        ClearOldCampus();

        // 创建校园根对象，用于组织所有物体
        GameObject campusRoot = new GameObject("校园场景");
        campusRootParent = campusRoot.transform;

        // 创建相机
        CreateCamera();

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

        // 7. 创建校园入口及配套设施
        CreateCampusEntrance();

        // 8. 创建休闲景观设施（分散布置）
        CreateCampusSculpture("校园雕塑_主", new Vector3(40f, 0, 40f));
        CreateCampusSculpture("校园雕塑_教学区", new Vector3(0, 0, 70f));
        CreateCampusSculpture("校园雕塑_生活区", new Vector3(-80f, 0, -20f));

        // 9. 创建钟楼（教学区旁边）
        CreateBellTower("钟楼", new Vector3(-20f, 0, 60f));

        // 11. 创建服务设施
        CreateBikeShed("自行车棚_1", new Vector3(50f, 0, 20f));
        CreateBikeShed("自行车棚_2", new Vector3(-50f, 0, -40f));

        Debug.Log("[校园创建器] 优化版校园创建完成！");
    }

    /// <summary>
    /// 清理旧的校园物体
    /// </summary>
    public void ClearOldCampus()
    {
        Debug.Log("[校园创建器] 正在清理旧物体...");

        int clearedCount = 0;

        // 清理校园场景根对象
        GameObject oldRoot = GameObject.Find("校园场景");
        if (oldRoot != null)
        {
            DestroyImmediate(oldRoot);
            clearedCount++;
        }
        
        // 清理太阳光
        GameObject sunObj = GameObject.Find("Sun");
        if (sunObj != null)
        {
            DestroyImmediate(sunObj);
            clearedCount++;
        }

        // 遍历所有物体，清理带有校园前缀的物体
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj == null) continue;

            // 检查是否是需要清理的物体
            foreach (string prefix in campusObjectPrefixes)
            {
                if (obj.name.StartsWith(prefix))
                {
                    DestroyImmediate(obj);
                    clearedCount++;
                    break;
                }
            }
        }

        Debug.Log($"[校园创建器] 已清理 {clearedCount} 个旧物体");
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

        // 功能分区地面（增大尺寸以匹配建筑物间距）
        CreateZoneGround("教学区地面", teachingZoneOffset, 150, 120, GetTeachingZoneColor());
        CreateZoneGround("生活区地面", livingZoneOffset, 130, 110, GetLivingZoneColor());
        CreateZoneGround("运动区地面", sportsZoneOffset, 140, 130, GetSportsZoneColor());
        CreateZoneGround("景观区地面", landscapeZoneOffset, 150, 130, GetLandscapeZoneColor());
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

        // 连接各功能区的次干道（加长加宽）
        CreateRoad("教学区连接道", new Vector3(0, 0.02f, teachingZoneOffset.y / 2f), new Vector3(80, 1f, secondaryRoadWidth));
        CreateRoad("生活区连接道", new Vector3(livingZoneOffset.x / 2f, 0.02f, 0), new Vector3(secondaryRoadWidth, 1f, 80));
        CreateRoad("运动区连接道", new Vector3(sportsZoneOffset.x / 2f, 0.02f, 0), new Vector3(secondaryRoadWidth, 1f, 80));
        CreateRoad("景观区连接道", new Vector3(0, 0.02f, landscapeZoneOffset.y / 2f), new Vector3(80, 1f, secondaryRoadWidth));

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
        Debug.Log("[校园创建器] 开始创建教学区...");

        Vector3 zoneCenter = new Vector3(teachingZoneOffset.x, 0, teachingZoneOffset.y);

        // 行政楼 - 教学区最北侧，作为入口标识（远离主干道）
        CreateAdminBuilding("行政楼", zoneCenter + new Vector3(0, 0, 35f));

        // 教学楼A系列 - 北侧 (A1-A3)，分散布置
        CreateTeachingBuilding("教学楼A1", zoneCenter + new Vector3(-30f, 0, 20f), 0);
        CreateTeachingBuilding("教学楼A2", zoneCenter + new Vector3(10f, 0, 20f), 1);
        CreateTeachingBuilding("教学楼A3", zoneCenter + new Vector3(30f, 0, 0f), 2);

        // 实验楼 - 东侧（远离主干道）
        CreateLabBuilding("实验楼1", zoneCenter + new Vector3(50f, 0, 25f));
        CreateLabBuilding("实验楼2", zoneCenter + new Vector3(50f, 0, -10f));

        // 教学楼B系列 - 南侧 (B1-B3)，分散布置
        CreateTeachingBuilding("教学楼B1", zoneCenter + new Vector3(-30f, 0, -20f), 0);
        CreateTeachingBuilding("教学楼B2", zoneCenter + new Vector3(0f, 0, -20f), 1);
        CreateTeachingBuilding("教学楼B3", zoneCenter + new Vector3(30f, 0, -25f), 2);

        Debug.Log("[校园创建器] 教学区创建完成！");

        // 教学配套设施
        CreateLibrary("图书馆", zoneCenter + new Vector3(20f, 0, -40f));
        CreateAcademicHall("学术报告厅", zoneCenter + new Vector3(-50f, 0, -20f));
    }

    void CreateTeachingBuilding(string name, Vector3 position, int buildingIndex)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 根据索引选择不同风格的教学楼
        Color[] wallColors = new Color[] {
            new Color(0.88f, 0.86f, 0.82f),
            new Color(0.85f, 0.87f, 0.85f),
            new Color(0.9f, 0.88f, 0.84f),
            new Color(0.86f, 0.85f, 0.88f)
        };
        Color[] roofColors = new Color[] {
            new Color(0.4f, 0.42f, 0.48f),
            new Color(0.45f, 0.48f, 0.42f),
            new Color(0.42f, 0.45f, 0.45f),
            new Color(0.48f, 0.44f, 0.42f)
        };

        int colorIndex = buildingIndex % wallColors.Length;

        // 主体建筑
        CreateBuildingBody(building, teachingBuildingWidth, teachingBuildingHeight, teachingBuildingDepth,
                          wallColors[colorIndex], roofColors[colorIndex]);

        // 添加窗户
        CreateWindows(building, teachingBuildingWidth, teachingBuildingHeight, teachingBuildingDepth);

        // 添加入口
        CreateBuildingEntrance(building);

        // 楼名牌
        CreateBuildingSign(building, name, teachingBuildingHeight, teachingBuildingDepth);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateAdminBuilding(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 行政楼更高更宽，更显尊贵
        Color wallColor = new Color(0.72f, 0.72f, 0.76f);
        Color roofColor = new Color(0.38f, 0.4f, 0.48f);

        CreateBuildingBody(building, 28f, 20f, 18f, wallColor, roofColor);

        // 行政楼使用大型窗户
        CreateLargeWindows(building, 28f, 20f, 18f);
        
        // 两侧普通窗户
        CreateWindows(building, 28f, 20f, 18f);
        
        // 庄重的入口
        CreateBuildingEntrance(building);

        // 行政楼标志
        CreateBuildingSign(building, name, 20f, 18f);

        // 旗杆
        CreateFlagpole(building, new Vector3(8f, 0, 5f));

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLibrary(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 图书馆独特设计 - 更具书卷气息
        Color wallColor = new Color(0.82f, 0.78f, 0.72f);
        Color roofColor = new Color(0.52f, 0.42f, 0.32f);

        CreateBuildingBody(building, 25f, 15f, 25f, wallColor, roofColor);

        CreateLargeWindows(building, 25f, 15f, 25f);

        // 图书馆独特的圆顶装饰
        CreateLibraryDome(building, 25f, 15f);

        // 图书馆标志
        CreateBuildingSign(building, name, 15f, 25f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLibraryDome(GameObject parent, float width, float height)
    {
        // 圆顶结构
        GameObject dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        dome.name = "穹顶";
        dome.transform.parent = parent.transform;
        dome.transform.localPosition = new Vector3(0, height + 1.5f + 0.8f + 3f, 0);
        dome.transform.localScale = new Vector3(width * 0.5f, 6f, width * 0.5f);

        Material domeMat = new Material(Shader.Find("Standard"));
        domeMat.color = new Color(0.55f, 0.48f, 0.4f);
        domeMat.SetFloat("_Metallic", 0.3f);
        domeMat.SetFloat("_Glossiness", 0.6f);
        dome.GetComponent<Renderer>().material = domeMat;

        // 穹顶顶部装饰
        GameObject domeTop = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        domeTop.name = "穹顶装饰";
        domeTop.transform.parent = parent.transform;
        domeTop.transform.localPosition = new Vector3(0, height + 1.5f + 0.8f + 9f, 0);
        domeTop.transform.localScale = new Vector3(1.5f, 2f, 1.5f);
        domeTop.GetComponent<Renderer>().material = domeMat;
    }

    void CreateLabBuilding(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 实验楼 - 现代科技感
        Color wallColor = new Color(0.78f, 0.82f, 0.8f);
        Color roofColor = new Color(0.32f, 0.42f, 0.38f);

        CreateBuildingBody(building, 22f, 14f, 22f, wallColor, roofColor);

        CreateLargeWindows(building, 22f, 14f, 22f);
        CreateBuildingEntrance(building);

        // 实验室标志
        CreateBuildingSign(building, name, 14f, 22f);

        // 通风设备
        CreateLabVentilation(building, 22f, 14f, 22f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateLabVentilation(GameObject parent, float width, float height, float depth)
    {
        Material ventMat = new Material(Shader.Find("Standard"));
        ventMat.color = new Color(0.5f, 0.52f, 0.55f);
        ventMat.SetFloat("_Metallic", 0.6f);
        ventMat.SetFloat("_Glossiness", 0.5f);

        // 通风管道
        for (int i = 0; i < 3; i++)
        {
            float x = -width / 2f + 4f + i * (width - 8f) / 2f;
            
            GameObject vent = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            vent.name = $"通风设备_{i}";
            vent.transform.parent = parent.transform;
            vent.transform.localPosition = new Vector3(x, height + 2.5f + 0.8f + 1f, depth / 2f - 1f);
            vent.transform.localScale = new Vector3(2f, 2f, 2f);
            vent.transform.rotation = Quaternion.Euler(90, 0, 0);
            vent.GetComponent<Renderer>().material = ventMat;
        }
    }

    void CreateBuildingSign(GameObject parent, string signText, float height, float depth)
    {
        Material signMat = new Material(Shader.Find("Standard"));
        signMat.color = new Color(0.9f, 0.88f, 0.82f);
        signMat.SetFloat("_Metallic", 0.3f);
        signMat.SetFloat("_Glossiness", 0.4f);

        // 标志牌 - 使用明确传入的 depth 参数
        GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = "楼名标志";
        sign.transform.parent = parent.transform;
        sign.transform.localPosition = new Vector3(0, height / 2f - 1f, depth / 2f + 0.5f);
        sign.transform.localScale = new Vector3(6f, 1.5f, 0.2f);

        sign.GetComponent<Renderer>().material = signMat;
    }

    void CreateFlagpole(GameObject parent, Vector3 localPosition)
    {
        GameObject flagpole = new GameObject("旗杆");
        flagpole.transform.parent = parent.transform;
        flagpole.transform.localPosition = localPosition;

        // 旗杆高度12，底部对齐地面需要 localPosition.y = localScale.y
        float poleHeight = 12f;
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "杆身";
        pole.transform.parent = flagpole.transform;
        pole.transform.localPosition = new Vector3(0, poleHeight, 0);
        pole.transform.localScale = new Vector3(0.15f, poleHeight, 0.15f);

        Material poleMat = new Material(Shader.Find("Standard"));
        poleMat.color = new Color(0.85f, 0.82f, 0.8f);
        poleMat.SetFloat("_Metallic", 0.95f);
        poleMat.SetFloat("_Glossiness", 0.9f);
        pole.GetComponent<Renderer>().material = poleMat;

        // 旗帜 - 放在旗杆顶部附近
        GameObject flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
        flag.name = "旗帜";
        flag.transform.parent = flagpole.transform;
        flag.transform.localPosition = new Vector3(1.5f, poleHeight + 1f, 0);
        flag.transform.localScale = new Vector3(3f, 2f, 0.05f);

        Material flagMat = new Material(Shader.Find("Standard"));
        flagMat.color = new Color(0.9f, 0.2f, 0.2f);
        flag.GetComponent<Renderer>().material = flagMat;
    }

    /// <summary>
    /// 创建生活区
    /// </summary>
    void CreateLivingZone()
    {
        Debug.Log("[校园创建器] 开始创建生活区...");

        Vector3 zoneCenter = new Vector3(livingZoneOffset.x, 0, livingZoneOffset.y);

        // 宿舍楼群 - 4栋，分散布置（远离道路）
        CreateDormitory("宿舍楼1", zoneCenter + new Vector3(-45f, 0, 30f));
        CreateDormitory("宿舍楼2", zoneCenter + new Vector3(-45f, 0, -10f));
        CreateDormitory("宿舍楼3", zoneCenter + new Vector3(10f, 0, 30f));
        CreateDormitory("宿舍楼4", zoneCenter + new Vector3(10f, 0, -10f));

        // 食堂群 - 2栋（分散布置）
        CreateCafeteria("食堂1", zoneCenter + new Vector3(-20f, 0, 10f));
        CreateCafeteria("食堂2", zoneCenter + new Vector3(35f, 0, -20f));

        // 超市 - 生活区边缘
        CreateSupermarket("校园超市", zoneCenter + new Vector3(-10f, 0, -35f));

        Debug.Log("[校园创建器] 生活区创建完成！");

        // 生活服务设施
        CreateConvenienceStore("便利店", zoneCenter + new Vector3(20f, 0, 10f));
        CreateClinic("医务室", zoneCenter + new Vector3(-35f, 0, -40f));
        CreateExpressStation("快递站", zoneCenter + new Vector3(45f, 0, -10f));
        CreatePrintShop("打印店", zoneCenter + new Vector3(45f, 0, 15f));
        CreateATM("ATM取款机", zoneCenter + new Vector3(-35f, 0, 10f));
    }

    void CreateSupermarket(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 超市 - 简洁现代设计
        Color wallColor = new Color(0.85f, 0.88f, 0.82f);
        Color roofColor = new Color(0.48f, 0.42f, 0.38f);

        CreateBuildingBody(building, 14f, 6f, 12f, wallColor, roofColor);

        // 大型玻璃橱窗
        CreateLargeWindows(building, 14f, 6f, 12f);

        // 超市入口
        CreateBuildingEntrance(building);

        // 标志
        CreateBuildingSign(building, name, 6f, 10f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateDormitory(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 宿舍楼高层设计 - 学生公寓风格
        Color wallColor = new Color(0.82f, 0.85f, 0.82f);
        Color roofColor = new Color(0.42f, 0.38f, 0.45f);

        CreateBuildingBody(building, 18f, dormitoryHeight, 14f, wallColor, roofColor);

        CreateWindows(building, 18f, dormitoryHeight, 14f);

        // 阳台（学生宿舍特色）
        CreateBalconies(building, 18f, dormitoryHeight, 14f);

        // 宿舍楼标志
        CreateBuildingSign(building, name, dormitoryHeight, 14f);

        // 晾衣架装饰
        CreateClothlines(building, 18f, dormitoryHeight, 14f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateCafeteria(string name, Vector3 position)
    {
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 食堂宽大设计 - 现代餐饮建筑风格
        Color wallColor = new Color(0.88f, 0.84f, 0.76f);
        Color roofColor = new Color(0.58f, 0.48f, 0.38f);

        CreateBuildingBody(building, 28f, 8f, 20f, wallColor, roofColor);

        // 大型玻璃窗
        CreateLargeWindows(building, 28f, 8f, 20f);

        // 食堂入口雨棚（更大）
        CreateCafeteriaCanopy(building);

        // 标志
        CreateBuildingSign(building, name, 8f, 25f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateCafeteriaCanopy(GameObject parent)
    {
        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = new Color(0.7f, 0.72f, 0.75f);
        metalMat.SetFloat("_Metallic", 0.9f);
        metalMat.SetFloat("_Glossiness", 0.85f);

        // 大型雨棚
        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        canopy.name = "入口雨棚";
        canopy.transform.parent = parent.transform;
        canopy.transform.localPosition = new Vector3(0, 5f, 12f);
        canopy.transform.localScale = new Vector3(10f, 0.4f, 5f);
        canopy.transform.rotation = Quaternion.Euler(-5f, 0, 0);
        canopy.GetComponent<Renderer>().material = metalMat;

        // 雨棚支柱
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -4f : 4f;
            GameObject support = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            support.name = $"雨棚支柱_{i}";
            support.transform.parent = parent.transform;
            support.transform.localPosition = new Vector3(x, 2.5f, 14f);
            support.transform.localScale = new Vector3(0.3f, 5f, 0.3f);
            support.GetComponent<Renderer>().material = metalMat;
        }
    }

    void CreateClothlines(GameObject parent, float width, float height, float depth)
    {
        Material lineMat = new Material(Shader.Find("Standard"));
        lineMat.color = new Color(0.6f, 0.6f, 0.6f);
        lineMat.SetFloat("_Metallic", 0.8f);
        lineMat.SetFloat("_Glossiness", 0.6f);

        // 在阳台上添加晾衣绳
        int balconyCount = Mathf.FloorToInt(height / 5f);
        for (int floor = 0; floor < balconyCount; floor++)
        {
            float y = height / 2f - (floor + 1) * 4f + 2f;
            
            GameObject clothline = GameObject.CreatePrimitive(PrimitiveType.Cube);
            clothline.name = $"晾衣绳_{floor}";
            clothline.transform.parent = parent.transform;
            clothline.transform.localPosition = new Vector3(0, y, depth / 2f + 1f);
            clothline.transform.localScale = new Vector3(width - 4f, 0.05f, 0.05f);
            clothline.GetComponent<Renderer>().material = lineMat;
        }
    }

    /// <summary>
    /// 创建运动区
    /// </summary>
    void CreateSportsZone()
    {
        Debug.Log("[校园创建器] 开始创建运动区...");

        Vector3 zoneCenter = new Vector3(sportsZoneOffset.x, 0, sportsZoneOffset.y);

        // 室内体育馆
        CreateGymnasium("室内体育馆", zoneCenter + new Vector3(-40f, 0, -50f));

        // 篮球场 - 4个
        CreateBasketballCourt("篮球场1", zoneCenter + new Vector3(30f, 0, 30f));
        CreateBasketballCourt("篮球场2", zoneCenter + new Vector3(30f, 0, 5f));
        CreateBasketballCourt("篮球场3", zoneCenter + new Vector3(60f, 0, 30f));
        CreateBasketballCourt("篮球场4", zoneCenter + new Vector3(60f, 0, 5f));

        // 排球场 - 3个
        CreateVolleyballCourt("排球场1", zoneCenter + new Vector3(45f, 0, -25f));
        CreateVolleyballCourt("排球场2", zoneCenter + new Vector3(70f, 0, -20f));
        CreateVolleyballCourt("排球场3", zoneCenter + new Vector3(70f, 0, -45f));

        // 网球场 - 2个
        CreateTennisCourt("网球场1", zoneCenter + new Vector3(85f, 0, 15f));
        CreateTennisCourt("网球场2", zoneCenter + new Vector3(85f, 0, -35f));

        Debug.Log("[校园创建器] 运动区创建完成！");

        // 室内运动场馆
        CreateSwimmingPool("游泳馆", zoneCenter + new Vector3(-40f, 0, 50f));
        CreateBadmintonCourt("羽毛球馆", zoneCenter + new Vector3(90f, 0, -15f));
    }

    void CreateGymnasium(string name, Vector3 position)
    {
        GameObject gym = new GameObject(name);
        gym.transform.position = position;

        // 体育馆主体 - 大跨度结构
        Color wallColor = new Color(0.72f, 0.75f, 0.78f);
        Color roofColor = new Color(0.38f, 0.42f, 0.48f);

        CreateBuildingBody(gym, 45f, 16f, 35f, wallColor, roofColor);

        // 大型侧窗
        CreateLargeWindows(gym, 45f, 16f, 35f);

        // 体育馆入口（双开门设计）
        CreateGymEntrance(gym);

        // 体育馆标志
        CreateBuildingSign(gym, name, 16f, 35f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateGymEntrance(GameObject parent)
    {
        Material glassMat = new Material(Shader.Find("Standard"));
        glassMat.color = new Color(0.7f, 0.75f, 0.8f);
        glassMat.SetFloat("_Metallic", 0.1f);
        glassMat.SetFloat("_Glossiness", 0.3f);

        // 入口雨棚
        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        canopy.name = "入口雨棚";
        canopy.transform.parent = parent.transform;
        canopy.transform.localPosition = new Vector3(0, 8f, 20f);
        canopy.transform.localScale = new Vector3(15f, 0.5f, 8f);
        canopy.transform.rotation = Quaternion.Euler(-5f, 0, 0);

        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = new Color(0.6f, 0.62f, 0.65f);
        metalMat.SetFloat("_Metallic", 0.9f);
        metalMat.SetFloat("_Glossiness", 0.85f);
        canopy.GetComponent<Renderer>().material = metalMat;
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

        // 跑道内场（沙地/土地颜色，不是绿色）
        GameObject infield = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        infield.name = "跑道内场";
        infield.transform.parent = stadium.transform;
        infield.transform.localScale = new Vector3(mainStadiumRadius * 2f - 0.5f, 0.12f, mainStadiumRadius * 2f - 0.5f);

        Renderer infieldRenderer = infield.GetComponent<Renderer>();
        Material infieldMat = new Material(Shader.Find("Standard"));
        infieldMat.color = new Color(0.65f, 0.6f, 0.5f);  // 沙土地颜色，不是绿色
        infieldRenderer.material = infieldMat;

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
            stand.transform.position = new Vector3(x, 0.5f, z);  // 0.5f = 看台高度的一半，底部贴地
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

    void CreateSportsMascot(GameObject parent, Vector3 position)
    {
        // 运动主题装饰球
        GameObject mascot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mascot.name = "运动雕塑";
        mascot.transform.parent = parent.transform;
        mascot.transform.localPosition = position;
        mascot.transform.localScale = new Vector3(4f, 4f, 4f);

        Material mascotMat = new Material(Shader.Find("Standard"));
        mascotMat.color = new Color(0.85f, 0.3f, 0.25f);
        mascotMat.SetFloat("_Metallic", 0.7f);
        mascotMat.SetFloat("_Glossiness", 0.8f);
        mascot.GetComponent<Renderer>().material = mascotMat;

        // 底座
        GameObject basePedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        basePedestal.name = "雕塑底座";
        basePedestal.transform.parent = parent.transform;
        basePedestal.transform.localPosition = new Vector3(position.x, position.y - 4.5f, position.z);
        basePedestal.transform.localScale = new Vector3(3f, 2f, 3f);

        Material baseMat = new Material(Shader.Find("Standard"));
        baseMat.color = new Color(0.6f, 0.6f, 0.62f);
        baseMat.SetFloat("_Metallic", 0.3f);
        baseMat.SetFloat("_Glossiness", 0.4f);
        basePedestal.GetComponent<Renderer>().material = baseMat;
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
        Debug.Log("[校园创建器] 景观区已清空...");
    }

    /// <summary>
    /// 创建景观灌木丛
    /// </summary>
    void CreateShrubs()
    {
        Debug.Log("[校园创建器] 创建灌木丛...");

        System.Random rng = new System.Random();
        for (int i = 0; i < shrubCount; i++)
        {
            float x = landscapeZoneOffset.x + (float)(rng.NextDouble() - 0.5) * 80f;
            float z = landscapeZoneOffset.y + (float)(rng.NextDouble() - 0.5) * 70f;

            // 避开湖和建筑物
            float distFromLake = Vector2.Distance(new Vector2(x, z), new Vector2(landscapeZoneOffset.x, landscapeZoneOffset.y));
            if (distFromLake < centralLakeRadius + 3f)
                continue;

            CreateShrub($"灌木丛{i + 1}", new Vector3(x, 0, z));
        }

        Debug.Log("[校园创建器] 灌木丛创建完成");
    }

    void CreateShrub(string name, Vector3 position)
    {
        GameObject shrub = new GameObject(name);
        shrub.transform.position = position;

        // 灌木丛由多个小球组成
        int shrubParts = Random.Range(3, 6);
        for (int i = 0; i < shrubParts; i++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float radius = Random.Range(0.5f, 1.2f);

            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            part.name = $"灌木{i + 1}";
            part.transform.parent = shrub.transform;
            part.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, 0.4f, Mathf.Sin(angle) * radius);
            part.transform.localScale = new Vector3(Random.Range(0.8f, 1.3f), Random.Range(0.5f, 0.8f), Random.Range(0.8f, 1.3f));

            Renderer renderer = part.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));

            // 灌木颜色变化
            Color[] shrubColors = new Color[]
            {
                new Color(0.2f, 0.45f, 0.2f),
                new Color(0.25f, 0.5f, 0.22f),
                new Color(0.18f, 0.4f, 0.18f),
                new Color(0.3f, 0.55f, 0.25f)
            };
            mat.color = shrubColors[Random.Range(0, shrubColors.Length)];
            renderer.material = mat;
        }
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

        // 随机选择树木类型
        int treeType = Random.Range(0, 4);
        switch (treeType)
        {
            case 0:
                CreateBroadleafTree(tree);  // 阔叶树
                break;
            case 1:
                CreateConiferTree(tree);   // 针叶树（松柏）
                break;
            case 2:
                CreateWeepingTree(tree);    // 垂柳型
                break;
            case 3:
                CreatePineTree(tree);       // 松树
                break;
        }
    }

    void CreateBroadleafTree(GameObject parent)
    {
        // 树干 - 底部对齐地面
        float trunkHeight = 7f;
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = parent.transform;
        trunk.transform.localPosition = new Vector3(0, trunkHeight, 0);
        trunk.transform.localScale = new Vector3(0.4f, trunkHeight, 0.4f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.45f, 0.32f, 0.22f);
        trunkRenderer.material = trunkMat;

        // 树冠（多层叠冠）
        for (int i = 0; i < 3; i++)
        {
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = $"树冠{i + 1}";
            foliage.transform.parent = parent.transform;
            foliage.transform.localPosition = new Vector3(Random.Range(-0.3f, 0.3f), 6f + i * 1.8f, Random.Range(-0.3f, 0.3f));
            foliage.transform.localScale = new Vector3(4f - i * 0.8f, 3.5f - i * 0.5f, 4f - i * 0.8f);

            Renderer foliageRenderer = foliage.GetComponent<Renderer>();
            Material foliageMat = new Material(Shader.Find("Standard"));
            foliageMat.color = GetTreeColor(0);
            foliageRenderer.material = foliageMat;
        }
    }

    void CreateConiferTree(GameObject parent)
    {
        // 树干 - 底部对齐地面
        float trunkHeight = 8f;
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = parent.transform;
        trunk.transform.localPosition = new Vector3(0, trunkHeight, 0);
        trunk.transform.localScale = new Vector3(0.3f, trunkHeight, 0.3f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.35f, 0.25f, 0.18f);
        trunkRenderer.material = trunkMat;

        // 锥形树冠（用多个Cylinder堆叠）
        for (int i = 0; i < 4; i++)
        {
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            foliage.name = $"树冠层{i + 1}";
            foliage.transform.parent = parent.transform;
            foliage.transform.localPosition = new Vector3(0, 6f + i * 2f, 0);
            float radius = 3f - i * 0.6f;
            foliage.transform.localScale = new Vector3(radius, 1.5f, radius);

            Renderer foliageRenderer = foliage.GetComponent<Renderer>();
            Material foliageMat = new Material(Shader.Find("Standard"));
            foliageMat.color = GetTreeColor(1); // 深绿色
            foliageRenderer.material = foliageMat;
        }
    }

    void CreateWeepingTree(GameObject parent)
    {
        // 细长树干 - 底部对齐地面
        float trunkHeight = 8f;
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = parent.transform;
        trunk.transform.localPosition = new Vector3(0, trunkHeight, 0);
        trunk.transform.localScale = new Vector3(0.25f, trunkHeight, 0.25f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.5f, 0.35f, 0.2f);
        trunkRenderer.material = trunkMat;

        // 垂枝和下垂树冠
        for (int i = 0; i < 5; i++)
        {
            float angle = i * 72f;
            float rad = angle * Mathf.Deg2Rad;
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = $"垂枝{i + 1}";
            foliage.transform.parent = parent.transform;
            foliage.transform.localPosition = new Vector3(Mathf.Sin(rad) * 1.5f, 6f + i * 0.3f, Mathf.Cos(rad) * 1.5f);
            foliage.transform.localScale = new Vector3(1.8f, 2.5f, 1.8f);

            Renderer foliageRenderer = foliage.GetComponent<Renderer>();
            Material foliageMat = new Material(Shader.Find("Standard"));
            foliageMat.color = GetTreeColor(2); // 嫩绿色
            foliageRenderer.material = foliageMat;
        }
    }

    void CreatePineTree(GameObject parent)
    {
        // 粗壮树干 - 底部对齐地面
        float trunkHeight = 10f;
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = parent.transform;
        trunk.transform.localPosition = new Vector3(0, trunkHeight, 0);
        trunk.transform.localScale = new Vector3(0.5f, trunkHeight, 0.5f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.4f, 0.28f, 0.18f);
        trunkMat.SetFloat("_BumpScale", 0.2f);
        trunkRenderer.material = trunkMat;

        // 松树层叠塔形
        for (int i = 0; i < 5; i++)
        {
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            foliage.name = $"松针层{i + 1}";
            foliage.transform.parent = parent.transform;
            foliage.transform.localPosition = new Vector3(0, 8f + i * 2.5f, 0);
            float width = 4f - i * 0.6f;
            foliage.transform.localScale = new Vector3(width, 3f, width);

            Renderer foliageRenderer = foliage.GetComponent<Renderer>();
            Material foliageMat = new Material(Shader.Find("Standard"));
            foliageMat.color = GetTreeColor(3); // 墨绿色
            foliageRenderer.material = foliageMat;
        }
    }

    Color GetTreeColor(int type)
    {
        if (type == 0) // 阔叶树
        {
            Color[] colors = new Color[]
            {
                new Color(0.2f, 0.5f, 0.2f),
                new Color(0.25f, 0.55f, 0.25f),
                new Color(0.3f, 0.6f, 0.3f),
                new Color(0.35f, 0.58f, 0.28f)
            };
            return colors[Random.Range(0, colors.Length)];
        }
        else if (type == 1) // 针叶树
        {
            Color[] colors = new Color[]
            {
                new Color(0.15f, 0.4f, 0.2f),
                new Color(0.18f, 0.42f, 0.18f),
                new Color(0.12f, 0.35f, 0.15f)
            };
            return colors[Random.Range(0, colors.Length)];
        }
        else if (type == 2) // 垂柳
        {
            Color[] colors = new Color[]
            {
                new Color(0.4f, 0.65f, 0.3f),
                new Color(0.45f, 0.7f, 0.35f),
                new Color(0.38f, 0.6f, 0.28f)
            };
            return colors[Random.Range(0, colors.Length)];
        }
        else // 松树
        {
            Color[] colors = new Color[]
            {
                new Color(0.1f, 0.35f, 0.15f),
                new Color(0.12f, 0.38f, 0.12f),
                new Color(0.08f, 0.32f, 0.1f)
            };
            return colors[Random.Range(0, colors.Length)];
        }
    }

    // 保留原方法用于兼容
    Color GetTreeColor()
    {
        return GetTreeColor(0);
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
        Debug.Log("[校园创建器] 中心广场已清空...");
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
    /// 创建边界树木 - 自然分布
    /// </summary>
    void CreateBorderTrees()
    {
        Debug.Log("[校园创建器] 边界树木已清空...");
    }

    void CreateNaturalTree(string name, Vector3 position)
    {
        GameObject tree = new GameObject(name);
        tree.transform.position = position;

        // 随机选择树木类型
        int treeType = Random.Range(0, 3);
        switch (treeType)
        {
            case 0:
                CreateBroadleafTree(tree);
                break;
            case 1:
                CreateConiferTree(tree);
                break;
            case 2:
                CreatePineTree(tree);
                break;
        }
    }

    /// <summary>
    /// 创建道路旁树木 - 行道树风格
    /// </summary>
    void CreateRoadsideTrees()
    {
        Debug.Log("[校园创建器] 道路旁树木已清空...");
    }

    void CreateStreetTree(string name, Vector3 position)
    {
        GameObject tree = new GameObject(name);
        tree.transform.position = position;

        // 行道树：统一高度的阔叶树
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, 3.5f, 0);
        trunk.transform.localScale = new Vector3(0.35f, 7f, 0.35f);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.5f, 0.35f, 0.2f);
        trunkRenderer.material = trunkMat;

        // 统一规格的圆形树冠
        for (int i = 0; i < 2; i++)
        {
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = $"树冠{i + 1}";
            foliage.transform.parent = tree.transform;
            foliage.transform.localPosition = new Vector3(0, 6f + i * 1.5f, 0);
            foliage.transform.localScale = new Vector3(3.5f - i * 0.5f, 3f - i * 0.3f, 3.5f - i * 0.5f);

            Renderer foliageRenderer = foliage.GetComponent<Renderer>();
            Material foliageMat = new Material(Shader.Find("Standard"));
            foliageMat.color = new Color(0.28f, 0.52f, 0.22f);
            foliageRenderer.material = foliageMat;
        }
    }

    /// <summary>
    /// 创建公共设施
    /// </summary>
    void CreatePublicFacilities()
    {
        Debug.Log("[校园创建器] 开始创建公共设施...");

        // 长椅 - 30处，分布在各功能区
        for (int i = 0; i < 10; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-120f, -40f), 0, Random.Range(-60f, 80f));
            CreateBenchPublic($"长椅_教学区_{i + 1}", pos);
        }
        for (int i = 0; i < 8; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-110f, -30f), 0, Random.Range(-70f, 20f));
            CreateBenchPublic($"长椅_生活区_{i + 1}", pos);
        }
        for (int i = 0; i < 6; i++)
        {
            Vector3 pos = new Vector3(Random.Range(30f, 100f), 0, Random.Range(-70f, 50f));
            CreateBenchPublic($"长椅_运动区_{i + 1}", pos);
        }
        for (int i = 0; i < 6; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-50f, 50f), 0, Random.Range(-130f, -60f));
            CreateBenchPublic($"长椅_景观区_{i + 1}", pos);
        }

        // 垃圾桶 - 10处，主要道路和广场
        CreateTrashCan("垃圾桶_主干道1", new Vector3(20f, 0, 0));
        CreateTrashCan("垃圾桶_主干道2", new Vector3(-20f, 0, 0));
        CreateTrashCan("垃圾桶_主干道3", new Vector3(0, 0, 20f));
        CreateTrashCan("垃圾桶_主干道4", new Vector3(0, 0, -20f));
        CreateTrashCan("垃圾桶_教学区", new Vector3(0, 0, 60f));
        CreateTrashCan("垃圾桶_生活区", new Vector3(-70f, 0, -20f));
        CreateTrashCan("垃圾桶_运动区", new Vector3(70f, 0, -20f));
        CreateTrashCan("垃圾桶_景观区", new Vector3(0, 0, -80f));
        CreateTrashCan("垃圾桶_路口1", new Vector3(40f, 0, 40f));
        CreateTrashCan("垃圾桶_路口2", new Vector3(-40f, 0, -40f));

        // 指示牌 - 10处，主要路口
        CreateSignboard("指示牌_教学区入口", new Vector3(0, 0, 80f));
        CreateSignboard("指示牌_生活区入口", new Vector3(-100f, 0, 0));
        CreateSignboard("指示牌_运动区入口", new Vector3(100f, 0, 0));
        CreateSignboard("指示牌_景观区入口", new Vector3(0, 0, -110f));
        CreateSignboard("指示牌_食堂", new Vector3(-10f, 0, 15f));
        CreateSignboard("指示牌_体育场", new Vector3(-20f, 0, 40f));
        CreateSignboard("指示牌_体育馆", new Vector3(-40f, 0, 0));
        CreateSignboard("指示牌_中心广场", new Vector3(50f, 0, 50f));
        CreateSignboard("指示牌_校园超市", new Vector3(5f, 0, -5f));

        // 公告栏 - 5处，各功能区入口
        CreateBulletinBoard("公告栏_教学区", new Vector3(0, 0, 70f));
        CreateBulletinBoard("公告栏_生活区", new Vector3(-80f, 0, -10f));
        CreateBulletinBoard("公告栏_运动区", new Vector3(80f, 0, -10f));
        CreateBulletinBoard("公告栏_景观区", new Vector3(0, 0, -90f));
        CreateBulletinBoard("公告栏_中心广场", new Vector3(30f, 0, 30f));

        Debug.Log("[校园创建器] 公共设施创建完成！");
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

    void CreateBulletinBoard(string name, Vector3 position)
    {
        GameObject board = new GameObject(name);
        board.transform.position = position;

        // 立柱
        GameObject post1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post1.name = "立柱1";
        post1.transform.parent = board.transform;
        post1.transform.localPosition = new Vector3(-0.8f, 1.2f, 0);
        post1.transform.localScale = new Vector3(0.1f, 2.4f, 0.1f);

        Renderer postRenderer1 = post1.GetComponent<Renderer>();
        Material postMat = new Material(Shader.Find("Standard"));
        postMat.color = new Color(0.35f, 0.35f, 0.35f);
        postRenderer1.material = postMat;

        GameObject post2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post2.name = "立柱2";
        post2.transform.parent = board.transform;
        post2.transform.localPosition = new Vector3(0.8f, 1.2f, 0);
        post2.transform.localScale = new Vector3(0.1f, 2.4f, 0.1f);
        post2.GetComponent<Renderer>().material = postMat;

        // 公告板
        GameObject boardPanel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        boardPanel.name = "公告板";
        boardPanel.transform.parent = board.transform;
        boardPanel.transform.localPosition = new Vector3(0, 2.5f, 0);
        boardPanel.transform.localScale = new Vector3(2f, 1.5f, 0.1f);

        Renderer boardRenderer = boardPanel.GetComponent<Renderer>();
        Material boardMat = new Material(Shader.Find("Standard"));
        boardMat.color = new Color(0.15f, 0.35f, 0.15f);
        boardRenderer.material = boardMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建照明系统
    /// </summary>
    void CreateLightingSystem()
    {
        Debug.Log("[校园创建器] 创建照明系统...");

        // 设置环境光
        RenderSettings.ambientLight = new Color(0.3f, 0.3f, 0.3f);
        RenderSettings.ambientIntensity = 0.5f;

        // 优化：减少路灯数量到32盏（原64盏），每盏添加实际光源
        float spacing = campusSize.x / 8f;  // 从16改为8，间距扩大一倍
        
        // 横向路灯（每侧8盏，共16盏）
        for (int i = 0; i < 8; i++)
        {
            float x = -campusSize.x / 2f + spacing * i + spacing / 2f;
            CreateStreetLight($"路灯_横向_{i + 1}", new Vector3(x, 0, mainRoadWidth + 4f), true);
            CreateStreetLight($"路灯_横向_{i + 1}_对侧", new Vector3(x, 0, -mainRoadWidth - 4f), true);
        }

        // 纵向路灯（每侧8盏，共16盏）
        for (int i = 0; i < 8; i++)
        {
            float z = -campusSize.y / 2f + spacing * i + spacing / 2f;
            CreateStreetLight($"路灯_纵向_{i + 1}", new Vector3(mainRoadWidth + 4f, 0, z), true);
            CreateStreetLight($"路灯_纵向_{i + 1}_对侧", new Vector3(-mainRoadWidth - 4f, 0, z), true);
        }

        Debug.Log("[校园创建器] 照明系统创建完成（共32盏带光源路灯）");
    }

    void CreateStreetLight(string name, Vector3 position, bool addLight = false)
    {
        GameObject light = new GameObject(name);
        light.transform.position = position;

        Material poleMat = new Material(Shader.Find("Standard"));
        poleMat.color = new Color(0.25f, 0.25f, 0.25f);
        poleMat.SetFloat("_Metallic", 0.8f);
        poleMat.SetFloat("_Glossiness", 0.6f);

        Material lampMat = new Material(Shader.Find("Standard"));
        lampMat.color = new Color(0.9f, 0.88f, 0.85f);
        lampMat.SetFloat("_Metallic", 0.7f);
        lampMat.SetFloat("_Glossiness", 0.5f);

        // === 灯杆（从地面延伸到底座）===
        float baseHeight = 0.15f;
        float baseRadius = 0.18f;
        GameObject poleBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poleBase.name = "底座";
        poleBase.transform.parent = light.transform;
        poleBase.transform.localPosition = new Vector3(0, baseHeight / 2f, 0);
        poleBase.transform.localScale = new Vector3(baseRadius, baseHeight, baseRadius);
        poleBase.GetComponent<Renderer>().material = poleMat;

        // === 主灯杆 ===
        float poleHeight = 5.35f;
        float poleRadius = 0.08f;
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "灯杆";
        pole.transform.parent = light.transform;
        pole.transform.localPosition = new Vector3(0, baseHeight + poleHeight / 2f, 0);
        pole.transform.localScale = new Vector3(poleRadius, poleHeight, poleRadius);
        pole.GetComponent<Renderer>().material = poleMat;

        // === 顶部过渡（连接灯杆和灯头）===
        float transitionHeight = 0.1f;
        float transitionRadius = 0.12f;
        GameObject transition = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        transition.name = "过渡";
        transition.transform.parent = light.transform;
        transition.transform.localPosition = new Vector3(0, baseHeight + poleHeight + transitionHeight / 2f, 0);
        transition.transform.localScale = new Vector3(transitionRadius, transitionHeight, transitionRadius);
        transition.GetComponent<Renderer>().material = poleMat;

        // === 灯头（扁平状，紧密连接）===
        float headHeight = 0.3f;
        float headRadius = 0.35f;
        GameObject lampHead = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        lampHead.name = "灯头";
        lampHead.transform.parent = light.transform;
        lampHead.transform.localPosition = new Vector3(0, baseHeight + poleHeight + transitionHeight + headHeight / 2f, 0);
        lampHead.transform.localScale = new Vector3(headRadius, headHeight, headRadius);
        lampHead.GetComponent<Renderer>().material = lampMat;

        // === 发光部分 ===
        float lightHeight = 0.08f;
        float lightY = baseHeight + poleHeight + transitionHeight + headHeight;
        GameObject lampLight = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        lampLight.name = "灯光";
        lampLight.transform.parent = light.transform;
        lampLight.transform.localPosition = new Vector3(0, lightY + lightHeight / 2f, 0);
        lampLight.transform.localScale = new Vector3(headRadius * 0.9f, lightHeight, headRadius * 0.9f);
        Material lightMat = new Material(Shader.Find("Standard"));
        lightMat.color = new Color(1f, 0.98f, 0.9f);
        lightMat.EnableKeyword("_EMISSION");
        lightMat.SetColor("_EmissionColor", new Color(1f, 0.95f, 0.8f) * 3f);
        lightMat.SetFloat("_Metallic", 0.1f);
        lightMat.SetFloat("_Glossiness", 0.9f);
        lampLight.GetComponent<Renderer>().material = lightMat;

        // 添加实际点光源
        if (addLight)
        {
            Light pointLight = lampLight.AddComponent<Light>();
            pointLight.type = LightType.Point;
            pointLight.color = new Color(1f, 0.95f, 0.8f);
            pointLight.intensity = 2f;
            pointLight.range = 25f;
            pointLight.shadows = LightShadows.None;
        }
    }

    // ==================== 辅助方法 ====================

    /// <summary>
    /// 创建相机和光照
    /// </summary>
    void CreateCamera()
    {
        // 先检查是否已有MainCamera，有则删除
        GameObject existingCamera = GameObject.FindWithTag("MainCamera");
        if (existingCamera != null)
        {
            DestroyImmediate(existingCamera);
            Debug.Log("[校园创建器] 删除旧相机");
        }
        
        // 创建主方向光（太阳光）
        GameObject sunObj = new GameObject("Sun");
        Light sunLight = sunObj.AddComponent<Light>();
        sunLight.type = LightType.Directional;
        sunLight.color = new Color(1f, 0.98f, 0.9f); // 暖白色阳光
        sunLight.intensity = 1.2f;
        sunLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        Debug.Log("[校园创建器] 创建太阳光");
        
        GameObject cameraObj = new GameObject("Main Camera");
        Camera camera = cameraObj.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.backgroundColor = new Color(0.6f, 0.7f, 0.85f); // 浅蓝色天空

        // 设置相机位置 - 从空中俯瞰整个校园
        cameraObj.transform.position = new Vector3(0, 300f, -250f);
        
        // 让相机看向场景中心 (0,0,0)
        cameraObj.transform.LookAt(new Vector3(0, 0, 0));

        // 设置相机参数
        camera.farClipPlane = 2000f;
        camera.nearClipPlane = 0.3f;
        camera.fieldOfView = 60f;
        
        // 添加相机控制器脚本
        CameraController controller = cameraObj.AddComponent<CameraController>();
        
        // 同步控制器初始旋转
        controller.rotationX = cameraObj.transform.eulerAngles.x;
        controller.rotationY = cameraObj.transform.eulerAngles.y;

        Debug.Log($"[校园创建器] 创建相机完成，位置: {cameraObj.transform.position}, 朝向: {cameraObj.transform.eulerAngles}");
    }

    void CreateBuildingBody(GameObject parent, float width, float height, float depth, Color wallColor, Color roofColor)
    {
        // === 基座层 ===
        GameObject baseLayer = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseLayer.name = "基座";
        baseLayer.transform.parent = parent.transform;
        baseLayer.transform.localPosition = new Vector3(0, -0.3f, 0);
        baseLayer.transform.localScale = new Vector3(width + 0.5f, 0.6f, depth + 0.5f);
        
        Material baseMat = new Material(Shader.Find("Standard"));
        baseMat.color = new Color(0.5f, 0.5f, 0.52f);
        baseMat.SetFloat("_Metallic", 0.3f);
        baseMat.SetFloat("_Glossiness", 0.4f);
        baseLayer.GetComponent<Renderer>().material = baseMat;

        // === 主墙体 ===
        GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walls.name = "主墙体";
        walls.transform.parent = parent.transform;
        walls.transform.localPosition = new Vector3(0, height / 2f, 0);
        walls.transform.localScale = new Vector3(width, height, depth);

        Material wallMat = new Material(Shader.Find("Standard"));
        wallMat.color = wallColor;
        wallMat.SetFloat("_Metallic", 0.1f);
        wallMat.SetFloat("_Glossiness", 0.3f);
        walls.GetComponent<Renderer>().material = wallMat;

        // === 装饰性壁柱 ===
        CreatePilasters(parent, width, height, depth, wallMat);

        // === 顶部线脚（Cornice）===
        CreateCornice(parent, width, height, depth);

        // === 现代风格金属装饰条 ===
        CreateMetalDecorations(parent, width, height, depth);

        // === 屋顶 ===
        CreateAdvancedRoof(parent, width, height, depth, roofColor);
    }

    void CreatePilasters(GameObject parent, float width, float height, float depth, Material baseMaterial)
    {
        // 前后立面的壁柱
        for (int side = 0; side < 2; side++)
        {
            float z = side == 0 ? depth / 2f : -depth / 2f;
            
            // 左右两根壁柱
            for (int i = 0; i < 2; i++)
            {
                float xOffset = i == 0 ? -width / 2f + 1f : width / 2f - 1f;
                
                GameObject pilaster = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pilaster.name = $"壁柱_{side}_{i}";
                pilaster.transform.parent = parent.transform;
                pilaster.transform.localPosition = new Vector3(xOffset, height / 2f, z);
                pilaster.transform.localScale = new Vector3(0.8f, height, 0.3f);
                
                Material pilasterMat = new Material(Shader.Find("Standard"));
                pilasterMat.color = baseMaterial.color * 0.95f;
                pilasterMat.SetFloat("_Metallic", 0.15f);
                pilasterMat.SetFloat("_Glossiness", 0.35f);
                pilaster.GetComponent<Renderer>().material = pilasterMat;
            }
        }
    }

    void CreateCornice(GameObject parent, float width, float height, float depth)
    {
        // 顶部线脚装饰
        float corniceHeight = 1.5f;
        float corniceOverhang = 1.2f;
        
        Material corniceMat = new Material(Shader.Find("Standard"));
        corniceMat.color = new Color(0.6f, 0.6f, 0.65f);
        corniceMat.SetFloat("_Metallic", 0.2f);
        corniceMat.SetFloat("_Glossiness", 0.5f);
        
        // 前后面线脚
        for (int side = 0; side < 2; side++)
        {
            float z = side == 0 ? depth / 2f : -depth / 2f;
            
            GameObject corniceFront = GameObject.CreatePrimitive(PrimitiveType.Cube);
            corniceFront.name = $"线脚_{side}";
            corniceFront.transform.parent = parent.transform;
            corniceFront.transform.localPosition = new Vector3(0, height + corniceHeight / 2f, z + (side == 0 ? 0.5f : -0.5f));
            corniceFront.transform.localScale = new Vector3(width + corniceOverhang * 2f, corniceHeight, 0.8f);
            corniceFront.GetComponent<Renderer>().material = corniceMat;
        }
        
        // 左右侧面线脚
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? width / 2f : -width / 2f;
            
            GameObject corniceSide = GameObject.CreatePrimitive(PrimitiveType.Cube);
            corniceSide.name = $"线脚侧_{side}";
            corniceSide.transform.parent = parent.transform;
            corniceSide.transform.localPosition = new Vector3(x + (side == 0 ? 0.5f : -0.5f), height + corniceHeight / 2f, 0);
            corniceSide.transform.localScale = new Vector3(0.8f, corniceHeight, depth);
            corniceSide.GetComponent<Renderer>().material = corniceMat;
        }
    }

    void CreateMetalDecorations(GameObject parent, float width, float height, float depth)
    {
        // 金属装饰条 - 现代感
        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = new Color(0.7f, 0.72f, 0.75f);
        metalMat.SetFloat("_Metallic", 0.9f);
        metalMat.SetFloat("_Glossiness", 0.8f);
        
        // 横向金属条带
        int stripCount = 3;
        for (int i = 0; i < stripCount; i++)
        {
            float y = height * (i + 1) / (stripCount + 1);
            
            // 前后立面
            for (int side = 0; side < 2; side++)
            {
                float z = side == 0 ? depth / 2f + 0.05f : -depth / 2f - 0.05f;
                
                GameObject strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                strip.name = $"金属条_{i}_{side}";
                strip.transform.parent = parent.transform;
                strip.transform.localPosition = new Vector3(0, y, z);
                strip.transform.localScale = new Vector3(width - 2f, 0.15f, 0.1f);
                strip.GetComponent<Renderer>().material = metalMat;
            }
        }
    }

    void CreateAdvancedRoof(GameObject parent, float width, float height, float depth, Color roofColor)
    {
        // 现代风格平屋顶
        float roofThickness = 0.8f;
        float roofOverhang = 1.5f;
        
        // 主屋顶平台
        GameObject mainRoof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mainRoof.name = "主屋顶";
        mainRoof.transform.parent = parent.transform;
        mainRoof.transform.localPosition = new Vector3(0, height + 1.5f + roofThickness / 2f, 0);
        mainRoof.transform.localScale = new Vector3(width + roofOverhang * 2f, roofThickness, depth + roofOverhang * 2f);
        
        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.color = roofColor;
        roofMat.SetFloat("_Metallic", 0.4f);
        roofMat.SetFloat("_Glossiness", 0.6f);
        mainRoof.GetComponent<Renderer>().material = roofMat;
        
        // 屋顶栏杆装饰
        CreateRoofRailings(parent, width, depth, roofThickness);
        
        // 屋顶设备层（电梯机房等）
        CreateRoofEquipment(parent, width, depth, height, roofThickness);
    }

    void CreateRoofRailings(GameObject parent, float width, float depth, float roofOffset)
    {
        Material railMat = new Material(Shader.Find("Standard"));
        railMat.color = new Color(0.5f, 0.52f, 0.55f);
        railMat.SetFloat("_Metallic", 0.85f);
        railMat.SetFloat("_Glossiness", 0.7f);
        
        float railHeight = 1f;
        float railY = roofOffset + 0.4f + railHeight / 2f;
        
        // 前后面栏杆
        for (int side = 0; side < 2; side++)
        {
            float z = side == 0 ? depth / 2f + 2f : -depth / 2f - 2f;
            
            GameObject railing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            railing.name = $"屋顶栏杆_{side}";
            railing.transform.parent = parent.transform;
            railing.transform.localPosition = new Vector3(0, railY, z);
            railing.transform.localScale = new Vector3(width + 4f, 0.1f, 0.1f);
            railing.GetComponent<Renderer>().material = railMat;
            
            // 栏杆立柱
            int postCount = Mathf.FloorToInt(width / 5f);
            for (int p = 0; p < postCount; p++)
            {
                float x = -width / 2f + (p + 0.5f) * (width / postCount);
                
                GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = $"栏杆立柱_{side}_{p}";
                post.transform.parent = parent.transform;
                post.transform.localPosition = new Vector3(x, railY - 0.45f, z);
                post.transform.localScale = new Vector3(0.15f, railHeight, 0.15f);
                post.GetComponent<Renderer>().material = railMat;
            }
        }
    }

    void CreateRoofEquipment(GameObject parent, float width, float depth, float buildingHeight, float roofOffset)
    {
        Material equipMat = new Material(Shader.Find("Standard"));
        equipMat.color = new Color(0.55f, 0.55f, 0.58f);
        equipMat.SetFloat("_Metallic", 0.5f);
        equipMat.SetFloat("_Glossiness", 0.5f);
        
        // 电梯机房
        float equipY = buildingHeight + 2f + roofOffset + 1f;
        GameObject elevatorRoom = GameObject.CreatePrimitive(PrimitiveType.Cube);
        elevatorRoom.name = "电梯机房";
        elevatorRoom.transform.parent = parent.transform;
        elevatorRoom.transform.localPosition = new Vector3(width / 2f - 3f, equipY, depth / 2f - 2f);
        elevatorRoom.transform.localScale = new Vector3(5f, 2f, 4f);
        elevatorRoom.GetComponent<Renderer>().material = equipMat;
        
        // 设备基础
        GameObject equipBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
        equipBase.name = "设备基础";
        equipBase.transform.parent = parent.transform;
        equipBase.transform.localPosition = new Vector3(-width / 2f + 4f, equipY - 0.5f, depth / 2f - 2f);
        equipBase.transform.localScale = new Vector3(6f, 1f, 3f);
        equipBase.GetComponent<Renderer>().material = equipMat;
    }

    void CreateWindows(GameObject parent, float width, float height, float depth)
    {
        int windowRows = Mathf.FloorToInt(height / 3f);
        int windowCols = Mathf.FloorToInt(width / 3f);

        Material glassMat = new Material(Shader.Find("Standard"));
        glassMat.color = new Color(0.5f, 0.65f, 0.85f);
        glassMat.SetFloat("_Metallic", 0.9f);
        glassMat.SetFloat("_Glossiness", 0.95f);

                // 窗户高度2.2米，第一层窗户底部离地面1米
        float windowHeight = 2.2f;
        float windowBottomFromGround = 1.5f;  // 第一层窗户底部离地面1.5米
        
        for (int row = 0; row < windowRows; row++)
        {
            for (int col = 0; col < windowCols; col++)
            {
                // 计算x位置（水平方向均匀分布）
                float x = -width / 2f + (col + 0.5f) * (width / windowCols) + width / (windowCols * 2f) - width / (windowCols * 2);
                // 计算y位置 - 从地面开始向上，确保所有窗户都在地面上
                float y = windowBottomFromGround + windowHeight / 2f + row * 3f;
                float z = depth / 2f + 0.08f; // 贴在墙面上，稍微凸出一点

                // 前窗户（带窗框）
                CreateAdvancedWindow(parent, new Vector3(x, y, z), new Vector3(2f, windowHeight, 0.15f), glassMat);
                // 后窗户 - 贴在背面墙上
                CreateAdvancedWindow(parent, new Vector3(x, y, -depth / 2f - 0.08f), new Vector3(2f, windowHeight, 0.15f), glassMat);
            }
        }
    }

    void CreateAdvancedWindow(GameObject parent, Vector3 position, Vector3 scale, Material glassMat)
    {
        // 窗户外框（金属质感）
        Material frameMat = new Material(Shader.Find("Standard"));
        frameMat.color = new Color(0.4f, 0.42f, 0.45f);
        frameMat.SetFloat("_Metallic", 0.95f);
        frameMat.SetFloat("_Glossiness", 0.85f);

        // 外框
        GameObject outerFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        outerFrame.name = "窗框";
        outerFrame.transform.parent = parent.transform;
        outerFrame.transform.localPosition = position;
        outerFrame.transform.localScale = scale;
        outerFrame.GetComponent<Renderer>().material = frameMat;

        // 玻璃（蓝色反光）- 稍微突出墙面
        GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        glass.name = "玻璃";
        glass.transform.parent = parent.transform;
        // 根据窗户在前面还是后面，决定玻璃的偏移方向
        float glassOffset = (position.z > 0) ? 0.05f : -0.05f;
        glass.transform.localPosition = position + new Vector3(0, 0, glassOffset);
        glass.transform.localScale = new Vector3(scale.x * 0.85f, scale.y * 0.85f, scale.z * 0.3f);
        glass.GetComponent<Renderer>().material = glassMat;

        // 窗台
        GameObject sill = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sill.name = "窗台";
        sill.transform.parent = parent.transform;
        sill.transform.localPosition = position + new Vector3(0, -scale.y / 2f - 0.1f, 0);
        sill.transform.localScale = new Vector3(scale.x * 1.1f, 0.2f, scale.z * 2f);
        
        Material sillMat = new Material(Shader.Find("Standard"));
        sillMat.color = new Color(0.55f, 0.55f, 0.58f);
        sillMat.SetFloat("_Metallic", 0.3f);
        sillMat.SetFloat("_Glossiness", 0.4f);
        sill.GetComponent<Renderer>().material = sillMat;
    }

    void CreateLargeWindows(GameObject parent, float width, float height, float depth)
    {
        Material glassMat = new Material(Shader.Find("Standard"));
        glassMat.color = new Color(0.45f, 0.6f, 0.8f);
        glassMat.SetFloat("_Metallic", 0.95f);
        glassMat.SetFloat("_Glossiness", 0.98f);

        Material frameMat = new Material(Shader.Find("Standard"));
        frameMat.color = new Color(0.35f, 0.38f, 0.4f);
        frameMat.SetFloat("_Metallic", 0.9f);
        frameMat.SetFloat("_Glossiness", 0.8f);

        // 大型玻璃幕墙 - 只创建前面的，后面不需要
        int windowCount = 5;
        float windowWidth = width / windowCount - 0.3f;
        float windowHeight = height * 0.75f;

        for (int i = 0; i < windowCount; i++)
        {
            float x = -width / 2f + (i + 0.5f) * (width / windowCount);
            float y = height / 2f - (height * 0.25f) / 2f;
            float z = depth / 2f + 0.1f; // 贴在墙面上

            // 幕墙框架
            GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frame.name = $"幕墙框_{i}";
            frame.transform.parent = parent.transform;
            frame.transform.localPosition = new Vector3(x, y, z);
            frame.transform.localScale = new Vector3(windowWidth, windowHeight, 0.2f);
            frame.GetComponent<Renderer>().material = frameMat;

            // 玻璃面板
            GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glass.name = $"幕墙玻璃_{i}";
            glass.transform.parent = parent.transform;
            glass.transform.localPosition = new Vector3(x, y, z + 0.05f);
            glass.transform.localScale = new Vector3(windowWidth * 0.92f, windowHeight * 0.92f, 0.05f);
            glass.GetComponent<Renderer>().material = glassMat;
        }
    }

    void CreateBuildingEntrance(GameObject parent)
    {
        GameObject entrance = new GameObject("入口");
        entrance.transform.parent = parent.transform;

        Material stoneMat = new Material(Shader.Find("Standard"));
        stoneMat.color = new Color(0.7f, 0.68f, 0.65f);
        stoneMat.SetFloat("_Metallic", 0.2f);
        stoneMat.SetFloat("_Glossiness", 0.3f);

        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = new Color(0.75f, 0.73f, 0.7f);
        metalMat.SetFloat("_Metallic", 0.9f);
        metalMat.SetFloat("_Glossiness", 0.85f);

        // 大理石门框装饰
        GameObject doorFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorFrame.name = "门框";
        doorFrame.transform.parent = entrance.transform;
        doorFrame.transform.localPosition = new Vector3(0, 2.5f, 0f);
        doorFrame.transform.localScale = new Vector3(4f, 5f, 0.4f);
        doorFrame.GetComponent<Renderer>().material = stoneMat;

        // 门框立柱
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -1.8f : 1.8f;
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = $"门柱_{i}";
            pillar.transform.parent = entrance.transform;
            pillar.transform.localPosition = new Vector3(x, 0.4f, 0f);
            pillar.transform.localScale = new Vector3(0.4f, 5.8f, 0.5f);
            pillar.GetComponent<Renderer>().material = stoneMat;
        }

        // 雨棚
        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        canopy.name = "雨棚";
        canopy.transform.parent = entrance.transform;
        canopy.transform.localPosition = new Vector3(0, 5.5f, 1.5f);
        canopy.transform.localScale = new Vector3(6f, 0.3f, 3f);
        canopy.transform.rotation = Quaternion.Euler(-10f, 0, 0);
        canopy.GetComponent<Renderer>().material = metalMat;

        // 台阶
        for (int i = 0; i < 3; i++)
        {
            GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
            step.name = $"台阶_{i}";
            step.transform.parent = entrance.transform;
            step.transform.localPosition = new Vector3(0, i * 0.2f - 0.3f, 2.5f + i * 0.8f);
            step.transform.localScale = new Vector3(5f, 0.2f, 0.8f);
            step.GetComponent<Renderer>().material = stoneMat;
        }

        // 入口标志灯
        GameObject entranceLight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        entranceLight.name = "入口灯";
        entranceLight.transform.parent = entrance.transform;
        entranceLight.transform.localPosition = new Vector3(0, 4.5f, 0.5f);
        entranceLight.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
        
        Material lightMat = new Material(Shader.Find("Standard"));
        lightMat.color = new Color(1f, 0.95f, 0.8f);
        lightMat.SetFloat("_Metallic", 0.5f);
        lightMat.SetFloat("_Glossiness", 0.6f);
        entranceLight.GetComponent<Renderer>().material = lightMat;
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
        return new Color(0.45f, 0.45f, 0.45f);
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

    // ==================== 新增校园设施 ====================

    /// <summary>
    /// 创建校园入口（校门 + 门卫室 + 停车场）
    /// </summary>
    void CreateCampusEntrance()
    {
        Debug.Log("[校园创建器] 开始创建校园入口...");

        // 校门（主入口）
        CreateGate("校门", new Vector3(0, 0, campusSize.y / 2f - 10f));

        // 门卫室（移到校门后面，校园里面）
        CreateGuardRoom("门卫室_左", new Vector3(-12f, 0, campusSize.y / 2f - 2f));
        CreateGuardRoom("门卫室_右", new Vector3(12f, 0, campusSize.y / 2f - 2f));

        // 停车场
        CreateParkingLot("停车场_入口", new Vector3(25f, 0, campusSize.y / 2f - 5f), 20);
        CreateParkingLot("停车场_入口B", new Vector3(-25f, 0, campusSize.y / 2f - 5f), 15);

        Debug.Log("[校园创建器] 校园入口创建完成！");
    }

    void CreateGate(string name, Vector3 position)
    {
        GameObject gate = new GameObject(name);
        gate.transform.position = position;

        Material stoneMat = new Material(Shader.Find("Standard"));
        stoneMat.color = new Color(0.75f, 0.72f, 0.68f);
        stoneMat.SetFloat("_Metallic", 0.2f);
        stoneMat.SetFloat("_Glossiness", 0.3f);

        // 左立柱
        GameObject leftPillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        leftPillar.name = "左立柱";
        leftPillar.transform.parent = gate.transform;
        leftPillar.transform.localPosition = new Vector3(-8f, 5f, 0);
        leftPillar.transform.localScale = new Vector3(2f, 10f, 2f);
        leftPillar.GetComponent<Renderer>().material = stoneMat;

        // 右立柱
        GameObject rightPillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rightPillar.name = "右立柱";
        rightPillar.transform.parent = gate.transform;
        rightPillar.transform.localPosition = new Vector3(8f, 5f, 0);
        rightPillar.transform.localScale = new Vector3(2f, 10f, 2f);
        rightPillar.GetComponent<Renderer>().material = stoneMat;

        // 横梁
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beam.name = "横梁";
        beam.transform.parent = gate.transform;
        beam.transform.localPosition = new Vector3(0, 10f, 0);
        beam.transform.localScale = new Vector3(18f, 1.5f, 1.5f);
        beam.GetComponent<Renderer>().material = stoneMat;

        // 校名牌匾
        GameObject signBoard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        signBoard.name = "校名牌匾";
        signBoard.transform.parent = gate.transform;
        signBoard.transform.localPosition = new Vector3(0, 12f, 0);
        signBoard.transform.localScale = new Vector3(8f, 3f, 0.5f);

        Material signMat = new Material(Shader.Find("Standard"));
        signMat.color = new Color(0.85f, 0.15f, 0.15f);
        signMat.SetFloat("_Metallic", 0.3f);
        signMat.SetFloat("_Glossiness", 0.4f);
        signBoard.GetComponent<Renderer>().material = signMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateGuardRoom(string name, Vector3 position)
    {
        GameObject guardRoom = new GameObject(name);
        guardRoom.transform.position = position;

        // 主体
        Color wallColor = new Color(0.8f, 0.8f, 0.78f);
        Color roofColor = new Color(0.45f, 0.45f, 0.5f);

        CreateBuildingBody(guardRoom, 6f, 3.5f, 5f, wallColor, roofColor);

        // 大窗户
        CreateLargeWindows(guardRoom, 6f, 3.5f, 5f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateParkingLot(string name, Vector3 position, int spotCount)
    {
        GameObject parking = new GameObject(name);
        parking.transform.position = position;

        // 停车场地面
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "停车场地面";
        ground.transform.parent = parking.transform;
        ground.transform.localScale = new Vector3(spotCount * 3f + 5f, 0.1f, 15f);

        Material groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = new Color(0.4f, 0.4f, 0.42f);
        ground.GetComponent<Renderer>().material = groundMat;

        // 停车位标线
        CreateParkingLines(parking, spotCount);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}，共 {spotCount} 个车位");
    }

    void CreateParkingLines(GameObject parent, int spotCount)
    {
        Material lineMat = new Material(Shader.Find("Standard"));
        lineMat.color = Color.white;

        for (int i = 0; i < spotCount; i++)
        {
            float x = -spotCount * 1.5f + i * 3f + 1.5f;

            // 车位线
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = $"车位线_{i}";
            line.transform.parent = parent.transform;
            line.transform.localPosition = new Vector3(x, 0.15f, 0);
            line.transform.localScale = new Vector3(0.1f, 0.05f, 5f);
            line.GetComponent<Renderer>().material = lineMat;
        }
    }

    /// <summary>
    /// 创建学术报告厅
    /// </summary>
    void CreateAcademicHall(string name, Vector3 position)
    {
        GameObject hall = new GameObject(name);
        hall.transform.position = position;

        // 报告厅主体
        Color wallColor = new Color(0.78f, 0.8f, 0.82f);
        Color roofColor = new Color(0.48f, 0.42f, 0.38f);

        CreateBuildingBody(hall, 35f, 12f, 28f, wallColor, roofColor);

        // 大型玻璃幕墙
        CreateLargeWindows(hall, 35f, 12f, 28f);

        // 入口雨棚
        CreateBuildingEntrance(hall);

        // 标志
        CreateBuildingSign(hall, name, 12f, 28f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建便利店
    /// </summary>
    void CreateConvenienceStore(string name, Vector3 position)
    {
        GameObject store = new GameObject(name);
        store.transform.position = position;

        Color wallColor = new Color(0.88f, 0.86f, 0.8f);
        Color roofColor = new Color(0.55f, 0.35f, 0.35f);

        CreateBuildingBody(store, 10f, 5f, 8f, wallColor, roofColor);

        // 玻璃橱窗
        CreateLargeWindows(store, 10f, 5f, 8f);

        // 入口
        CreateBuildingEntrance(store);

        // 招牌
        CreateBuildingSign(store, name, 5f, 8f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建医务室
    /// </summary>
    void CreateClinic(string name, Vector3 position)
    {
        GameObject clinic = new GameObject(name);
        clinic.transform.position = position;

        Color wallColor = new Color(0.88f, 0.9f, 0.88f);
        Color roofColor = new Color(0.5f, 0.5f, 0.55f);

        CreateBuildingBody(clinic, 12f, 4f, 10f, wallColor, roofColor);

        CreateLargeWindows(clinic, 12f, 4f, 10f);
        CreateBuildingEntrance(clinic);

        // 十字标志
        CreateCrossSign(clinic, new Vector3(0, 6f, 6f));

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateCrossSign(GameObject parent, Vector3 position)
    {
        Material crossMat = new Material(Shader.Find("Standard"));
        crossMat.color = new Color(0.9f, 0.2f, 0.2f);

        // 横杠
        GameObject horizontal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        horizontal.name = "十字_横";
        horizontal.transform.parent = parent.transform;
        horizontal.transform.localPosition = position;
        horizontal.transform.localScale = new Vector3(2f, 0.3f, 0.2f);
        horizontal.GetComponent<Renderer>().material = crossMat;

        // 竖杠
        GameObject vertical = GameObject.CreatePrimitive(PrimitiveType.Cube);
        vertical.name = "十字_竖";
        vertical.transform.parent = parent.transform;
        vertical.transform.localPosition = position;
        vertical.transform.localScale = new Vector3(0.3f, 2f, 0.2f);
        vertical.GetComponent<Renderer>().material = crossMat;
    }

    /// <summary>
    /// 创建快递站
    /// </summary>
    void CreateExpressStation(string name, Vector3 position)
    {
        GameObject station = new GameObject(name);
        station.transform.position = position;

        Color wallColor = new Color(0.85f, 0.75f, 0.7f);
        Color roofColor = new Color(0.45f, 0.45f, 0.5f);

        CreateBuildingBody(station, 14f, 5f, 12f, wallColor, roofColor);

        // 多个取件柜
        CreateParcelLockers(station, new Vector3(0, 2.5f, 7f));

        CreateBuildingSign(station, name, 5f, 12f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateParcelLockers(GameObject parent, Vector3 position)
    {
        Material lockerMat = new Material(Shader.Find("Standard"));
        lockerMat.color = new Color(0.3f, 0.5f, 0.7f);
        lockerMat.SetFloat("_Metallic", 0.7f);
        lockerMat.SetFloat("_Glossiness", 0.6f);

        // 创建多个快递柜格
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                GameObject locker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                locker.name = $"快递柜_{row}_{col}";
                locker.transform.parent = parent.transform;
                locker.transform.localPosition = new Vector3(-4.5f + col * 3f, row * 1.5f, 0);
                locker.transform.localScale = new Vector3(2.5f, 1.2f, 0.3f);
                locker.GetComponent<Renderer>().material = lockerMat;
            }
        }
    }

    /// <summary>
    /// 创建打印店
    /// </summary>
    void CreatePrintShop(string name, Vector3 position)
    {
        GameObject shop = new GameObject(name);
        shop.transform.position = position;

        Color wallColor = new Color(0.9f, 0.88f, 0.82f);
        Color roofColor = new Color(0.5f, 0.48f, 0.45f);

        CreateBuildingBody(shop, 10f, 4f, 8f, wallColor, roofColor);

        CreateLargeWindows(shop, 10f, 4f, 8f);
        CreateBuildingEntrance(shop);

        CreateBuildingSign(shop, name, 4f, 8f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建ATM取款机
    /// </summary>
    void CreateATM(string name, Vector3 position)
    {
        GameObject atm = new GameObject(name);
        atm.transform.position = position;

        // ATM机身
        GameObject machine = GameObject.CreatePrimitive(PrimitiveType.Cube);
        machine.name = "ATM机身";
        machine.transform.parent = atm.transform;
        machine.transform.localPosition = new Vector3(0, 1.2f, 0);
        machine.transform.localScale = new Vector3(1.5f, 2.4f, 0.8f);

        Material machineMat = new Material(Shader.Find("Standard"));
        machineMat.color = new Color(0.2f, 0.25f, 0.3f);
        machineMat.SetFloat("_Metallic", 0.8f);
        machineMat.SetFloat("_Glossiness", 0.7f);
        machine.GetComponent<Renderer>().material = machineMat;

        // 屏幕
        GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
        screen.name = "屏幕";
        screen.transform.parent = atm.transform;
        screen.transform.localPosition = new Vector3(0, 1.8f, 0.3f);
        screen.transform.localScale = new Vector3(1f, 0.7f, 0.1f);

        Material screenMat = new Material(Shader.Find("Standard"));
        screenMat.color = new Color(0.4f, 0.8f, 0.6f);
        screen.GetComponent<Renderer>().material = screenMat;

        // 顶棚
        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        canopy.name = "顶棚";
        canopy.transform.parent = atm.transform;
        canopy.transform.localPosition = new Vector3(0, 2.8f, 0);
        canopy.transform.localScale = new Vector3(2.5f, 0.2f, 1.5f);

        Material canopyMat = new Material(Shader.Find("Standard"));
        canopyMat.color = new Color(0.35f, 0.35f, 0.4f);
        canopyMat.SetFloat("_Metallic", 0.7f);
        canopy.GetComponent<Renderer>().material = canopyMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建游泳馆
    /// </summary>
    void CreateSwimmingPool(string name, Vector3 position)
    {
        GameObject pool = new GameObject(name);
        pool.transform.position = position;

        // 主体建筑
        Color wallColor = new Color(0.7f, 0.75f, 0.8f);
        Color roofColor = new Color(0.4f, 0.45f, 0.5f);

        CreateBuildingBody(pool, 40f, 10f, 30f, wallColor, roofColor);

        // 泳池地面
        GameObject poolGround = GameObject.CreatePrimitive(PrimitiveType.Cube);
        poolGround.name = "泳池水面";
        poolGround.transform.parent = pool.transform;
        poolGround.transform.localPosition = new Vector3(0, 0.5f, 0);
        poolGround.transform.localScale = new Vector3(30f, 0.1f, 20f);

        Material waterMat = new Material(Shader.Find("Standard"));
        waterMat.color = new Color(0.3f, 0.6f, 0.8f);
        waterMat.SetFloat("_Metallic", 0.6f);
        waterMat.SetFloat("_Glossiness", 0.85f);
        poolGround.GetComponent<Renderer>().material = waterMat;

        // 泳道线
        CreatePoolLanes(pool, 30f, 20f);

        CreateBuildingSign(pool, name, 10f, 30f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreatePoolLanes(GameObject parent, float width, float depth)
    {
        Material lineMat = new Material(Shader.Find("Standard"));
        lineMat.color = Color.white;

        // 横向泳道线
        for (int i = 0; i < 5; i++)
        {
            float z = -depth / 2f + (i + 1) * (depth / 6f);
            GameObject lane = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lane.name = $"泳道线_{i}";
            lane.transform.parent = parent.transform;
            lane.transform.localPosition = new Vector3(0, 0.6f, z);
            lane.transform.localScale = new Vector3(width - 2f, 0.05f, 0.1f);
            lane.GetComponent<Renderer>().material = lineMat;
        }
    }

    /// <summary>
    /// 创建羽毛球馆
    /// </summary>
    void CreateBadmintonCourt(string name, Vector3 position)
    {
        GameObject court = new GameObject(name);
        court.transform.position = position;

        // 主体
        Color wallColor = new Color(0.75f, 0.78f, 0.8f);
        Color roofColor = new Color(0.42f, 0.45f, 0.48f);

        CreateBuildingBody(court, 35f, 8f, 25f, wallColor, roofColor);

        // 修正屋顶大小，不让屋顶突出墙体
        Transform roofTransform = court.transform.Find("主屋顶");
        if (roofTransform != null)
        {
            roofTransform.localScale = new Vector3(35f, 0.8f, 25f);
        }

        // 羽毛球场地
        CreateBadmintonCourts(court, new Vector3(0, 0.5f, 0));

        CreateBuildingSign(court, name, 8f, 25f);

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateBadmintonCourts(GameObject parent, Vector3 position)
    {
        Material floorMat = new Material(Shader.Find("Standard"));
        floorMat.color = new Color(0.9f, 0.85f, 0.75f);
        floorMat.SetFloat("_Metallic", 0.1f);
        floorMat.SetFloat("_Glossiness", 0.3f);

        // 2个羽毛球场地
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -8f : 8f;

            GameObject courtFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            courtFloor.name = $"羽毛球场地_{i}";
            courtFloor.transform.parent = parent.transform;
            courtFloor.transform.localPosition = new Vector3(x, 0.5f, position.z);
            courtFloor.transform.localScale = new Vector3(6f, 0.1f, 12f);
            courtFloor.GetComponent<Renderer>().material = floorMat;

            // 球网位置标记
            GameObject netMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            netMarker.name = $"球网_{i}";
            netMarker.transform.parent = parent.transform;
            netMarker.transform.localPosition = new Vector3(x, 0.8f, position.z);
            netMarker.transform.localScale = new Vector3(0.1f, 1.5f, 0.1f);

            Material netMat = new Material(Shader.Find("Standard"));
            netMat.color = new Color(0.9f, 0.9f, 0.9f);
            netMarker.GetComponent<Renderer>().material = netMat;
        }
    }

    /// <summary>
    /// 创建校园雕塑
    /// </summary>
    void CreateCampusSculpture(string name, Vector3 position)
    {
        GameObject sculpture = new GameObject(name);
        sculpture.transform.position = position;

        // 底座
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseObj.name = "底座";
        baseObj.transform.parent = sculpture.transform;
        baseObj.transform.localScale = new Vector3(3f, 1.5f, 3f);

        Material baseMat = new Material(Shader.Find("Standard"));
        baseMat.color = new Color(0.6f, 0.6f, 0.62f);
        baseMat.SetFloat("_Metallic", 0.3f);
        baseMat.SetFloat("_Glossiness", 0.5f);
        baseObj.GetComponent<Renderer>().material = baseMat;

        // 雕塑主体（抽象几何体）
        Material sculptureMat = new Material(Shader.Find("Standard"));
        sculptureMat.color = new Color(0.85f, 0.3f, 0.25f);
        sculptureMat.SetFloat("_Metallic", 0.8f);
        sculptureMat.SetFloat("_Glossiness", 0.9f);

        // 多个几何体组合
        GameObject mainShape = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mainShape.name = "主体";
        mainShape.transform.parent = sculpture.transform;
        mainShape.transform.localPosition = new Vector3(0, 4f, 0);
        mainShape.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
        mainShape.GetComponent<Renderer>().material = sculptureMat;

        GameObject secondary = GameObject.CreatePrimitive(PrimitiveType.Cube);
        secondary.name = "副体";
        secondary.transform.parent = sculpture.transform;
        secondary.transform.localPosition = new Vector3(1.5f, 2.5f, 0);
        secondary.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        secondary.transform.rotation = Quaternion.Euler(0, 45, 0);
        secondary.GetComponent<Renderer>().material = sculptureMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建休憩亭
    /// </summary>
    void CreateRestPavilion(string name, Vector3 position)
    {
        GameObject pavilion = new GameObject(name);
        pavilion.transform.position = position;

        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.color = new Color(0.55f, 0.35f, 0.25f);
        roofMat.SetFloat("_Metallic", 0.2f);
        roofMat.SetFloat("_Glossiness", 0.4f);

        // 六个柱子的亭子
        float pillarHeight = 3f;
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad;
            float x = Mathf.Sin(angle) * 4f;
            float z = Mathf.Cos(angle) * 4f;

            CreatePillar(pavilion, new Vector3(x, pillarHeight, z));
        }

        // 六边形亭顶
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roof.name = "亭顶";
        roof.transform.parent = pavilion.transform;
        roof.transform.localPosition = new Vector3(0, pillarHeight + 1.5f, 0);
        roof.transform.localScale = new Vector3(10f, 1f, 10f);
        roof.transform.rotation = Quaternion.Euler(0, 30, 0);  // 旋转30度形成六边形效果
        roof.GetComponent<Renderer>().material = roofMat;

        // 亭顶边缘装饰
        GameObject roofEdge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roofEdge.name = "亭顶边缘";
        roofEdge.transform.parent = pavilion.transform;
        roofEdge.transform.localPosition = new Vector3(0, pillarHeight + 1f, 0);
        roofEdge.transform.localScale = new Vector3(10.5f, 0.3f, 10.5f);
        roofEdge.transform.rotation = Quaternion.Euler(0, 30, 0);
        roofEdge.GetComponent<Renderer>().material = roofMat;

        // 中心圆桌
        GameObject table = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        table.name = "石桌";
        table.transform.parent = pavilion.transform;
        table.transform.localPosition = new Vector3(0, 0.6f, 0);
        table.transform.localScale = new Vector3(2f, 0.2f, 2f);
        table.GetComponent<Renderer>().material = roofMat;

        // 四个凳子
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f * Mathf.Deg2Rad;
            float x = Mathf.Sin(angle) * 2.5f;
            float z = Mathf.Cos(angle) * 2.5f;

            GameObject stool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stool.name = $"石凳_{i}";
            stool.transform.parent = pavilion.transform;
            stool.transform.localPosition = new Vector3(x, 0.3f, z);
            stool.transform.localScale = new Vector3(1f, 0.6f, 1f);
            stool.GetComponent<Renderer>().material = roofMat;
        }

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建钟楼
    /// </summary>
    void CreateBellTower(string name, Vector3 position)
    {
        GameObject tower = new GameObject(name);
        tower.transform.position = position;

        Material stoneMat = new Material(Shader.Find("Standard"));
        stoneMat.color = new Color(0.75f, 0.72f, 0.68f);
        stoneMat.SetFloat("_Metallic", 0.15f);
        stoneMat.SetFloat("_Glossiness", 0.3f);

        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = new Color(0.8f, 0.8f, 0.78f);
        metalMat.SetFloat("_Metallic", 0.95f);
        metalMat.SetFloat("_Glossiness", 0.9f);

        // === 塔身 ===
        float bodyHeight = 24f;
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "塔身";
        body.transform.parent = tower.transform;
        body.transform.localPosition = new Vector3(0, bodyHeight, 0);  // 底部对齐地面
        body.transform.localScale = new Vector3(6f, bodyHeight, 6f);
        body.GetComponent<Renderer>().material = stoneMat;

        // === 顶层（突出部分）===
        float topHeight = 2f;
        float topY = bodyHeight + topHeight / 2f;  // 紧贴塔身顶部
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        top.name = "顶层";
        top.transform.parent = tower.transform;
        top.transform.localPosition = new Vector3(0, topY, 0);
        top.transform.localScale = new Vector3(8f, topHeight, 8f);
        top.GetComponent<Renderer>().material = stoneMat;

        // === 钟面所在层 ===
        float clockFloorHeight = 4f;
        float clockFloorY = bodyHeight + topHeight + clockFloorHeight / 2f;
        GameObject clockFloor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        clockFloor.name = "钟面层";
        clockFloor.transform.parent = tower.transform;
        clockFloor.transform.localPosition = new Vector3(0, clockFloorY, 0);
        clockFloor.transform.localScale = new Vector3(7f, clockFloorHeight, 7f);
        clockFloor.GetComponent<Renderer>().material = stoneMat;

        // === 钟面（四面）===
        float clockY = clockFloorY;  // 钟面在钟面层中部
        CreateClockFaces(tower, clockY);

        // === 尖顶（锥形）===
        float spireHeight = 8f;
        float spireY = clockFloorY + clockFloorHeight / 2f + spireHeight / 2f;  // 紧贴钟面层顶部
        GameObject spire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        spire.name = "尖顶";
        spire.transform.parent = tower.transform;
        spire.transform.localPosition = new Vector3(0, spireY, 0);
        spire.transform.localScale = new Vector3(5f, spireHeight, 5f);
        // 创建一个锥形mesh来替代Cylinder
        if (Application.isPlaying)
            Destroy(spire.GetComponent<Collider>());
        else
            DestroyImmediate(spire.GetComponent<Collider>());
        MeshFilter mf = spire.GetComponent<MeshFilter>();
        Mesh mesh = mf.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            if (vertices[i].y > 0)
                vertices[i].y = 0;
        }
        mesh.vertices = vertices;
        mesh.RecalculateBounds();
        spire.GetComponent<Renderer>().material = stoneMat;

        // === 避雷针 ===
        float rodHeight = 3f;
        float rodY = spireY + spireHeight / 2f + rodHeight / 2f;  // 紧贴尖顶顶部
        GameObject rod = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rod.name = "避雷针";
        rod.transform.parent = tower.transform;
        rod.transform.localPosition = new Vector3(0, rodY, 0);
        rod.transform.localScale = new Vector3(0.2f, rodHeight, 0.2f);
        rod.GetComponent<Renderer>().material = metalMat;

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateClockFaces(GameObject parent, float height)
    {
        Material faceMat = new Material(Shader.Find("Standard"));
        faceMat.color = new Color(0.95f, 0.92f, 0.85f);
        faceMat.SetFloat("_Metallic", 0.2f);
        faceMat.SetFloat("_Glossiness", 0.4f);

        // 四个方向的钟面
        Vector3[] directions = new Vector3[] {
            new Vector3(0, 0, 3.5f), new Vector3(0, 0, -3.5f),
            new Vector3(3.5f, 0, 0), new Vector3(-3.5f, 0, 0)
        };

        for (int i = 0; i < 4; i++)
        {
            GameObject face = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            face.name = $"钟面_{i}";
            face.transform.parent = parent.transform;
            face.transform.localPosition = directions[i];
            face.transform.localPosition = new Vector3(directions[i].x, height, directions[i].z);
            face.transform.localScale = new Vector3(3f, 0.3f, 3f);

            if (i < 2)
                face.transform.localRotation = Quaternion.Euler(90, 0, 0);
            else
                face.transform.localRotation = Quaternion.Euler(-90, 0, 0);

            face.GetComponent<Renderer>().material = faceMat;
        }
    }

    /// <summary>
    /// 创建自行车棚
    /// </summary>
    void CreateBikeShed(string name, Vector3 position)
    {
        GameObject shed = new GameObject(name);
        shed.transform.position = position;

        // 棚顶（不倾斜，水平放置）
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "棚顶";
        roof.transform.parent = shed.transform;
        roof.transform.localPosition = new Vector3(0, 2.5f, 0);
        roof.transform.localScale = new Vector3(12f, 0.2f, 6f);

        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.color = new Color(0.45f, 0.5f, 0.55f);
        roofMat.SetFloat("_Metallic", 0.7f);
        roofMat.SetFloat("_Glossiness", 0.6f);
        roof.GetComponent<Renderer>().material = roofMat;

        // 支柱（高度2.4米，底部在y=0，顶部在y=2.4，刚好到棚顶底部）
        float pillarHeight = 2.4f;
        float pillarCenterY = pillarHeight / 2f;

        for (int i = 0; i < 4; i++)
        {
            float x = (i % 2) * 10f - 5f;
            float z = (i / 2) * 4f - 2f;

            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = $"支柱_{i}";
            pillar.transform.parent = shed.transform;
            pillar.transform.localPosition = new Vector3(x, pillarCenterY, z);
            pillar.transform.localScale = new Vector3(0.2f, pillarHeight, 0.2f);
            pillar.GetComponent<Renderer>().material = roofMat;
        }

        // 自行车架
        CreateBikeRacks(shed, new Vector3(0, 0.5f, 0));

        Debug.Log($"[校园创建器] 创建 {name} 于位置 {position}");
    }

    void CreateBikeRacks(GameObject parent, Vector3 position)
    {
        Material rackMat = new Material(Shader.Find("Standard"));
        rackMat.color = new Color(0.5f, 0.5f, 0.52f);
        rackMat.SetFloat("_Metallic", 0.8f);
        rackMat.SetFloat("_Glossiness", 0.6f);

        // 两排自行车架
        for (int row = 0; row < 2; row++)
        {
            float z = row == 0 ? -1.5f : 1.5f;

            for (int i = 0; i < 8; i++)
            {
                float x = -7f + i * 2f;

                GameObject rack = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rack.name = $"车架_{row}_{i}";
                rack.transform.parent = parent.transform;
                rack.transform.localPosition = new Vector3(x, position.y, z);
                rack.transform.localScale = new Vector3(0.1f, 0.8f, 0.1f);
                rack.GetComponent<Renderer>().material = rackMat;
            }

            // 横杆连接
            GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = $"横杆_{row}";
            rail.transform.parent = parent.transform;
            rail.transform.localPosition = new Vector3(0, position.y + 0.4f, z);
            rail.transform.localScale = new Vector3(16f, 0.1f, 0.1f);
            rail.GetComponent<Renderer>().material = rackMat;
        }
    }
}
