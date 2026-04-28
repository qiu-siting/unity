using UnityEngine;

/// <summary>
/// 校园场景创建器
/// 自动创建包含树木、房子和操场的校园场景
/// </summary>
public class CampusCreator : MonoBehaviour
{
    [Header("场景设置")]
    [Tooltip("是否自动创建场景")]
    public bool createOnStart = true;

    [Header("树木设置")]
    [Tooltip("树木数量")]
    public int treeCount = 50;
    [Tooltip("树木分布范围")]
    public Vector2 treeArea = new Vector2(80, 80);
    [Tooltip("树干颜色")]
    public Color trunkColor = new Color(0.4f, 0.3f, 0.2f);
    [Tooltip("树叶颜色")]
    public Color leafColor = new Color(0.2f, 0.6f, 0.2f);
    [Tooltip("树干高度")]
    public float trunkHeight = 3f;
    [Tooltip("树干宽度")]
    public float trunkWidth = 0.5f;
    [Tooltip("树叶半径")]
    public float leafRadius = 1.5f;

    [Header("房子设置")]
    [Tooltip("房子数量")]
    public int buildingCount = 5;
    [Tooltip("房子高度")]
    public float buildingHeight = 6f;
    [Tooltip("房子宽度")]
    public float buildingWidth = 8f;
    [Tooltip("房子深度")]
    public float buildingDepth = 6f;
    [Tooltip("墙壁颜色")]
    public Color wallColor = new Color(0.9f, 0.85f, 0.75f);
    [Tooltip("屋顶颜色")]
    public Color roofColor = new Color(0.6f, 0.3f, 0.2f);
    [Tooltip("房子间距")]
    public float buildingSpacing = 20f;

    [Header("操场设置")]
    [Tooltip("操场半径")]
    public float playgroundRadius = 18f;
    [Tooltip("操场地面颜色")]
    public Color playgroundColor = new Color(0.7f, 0.8f, 0.6f);
    [Tooltip("跑道颜色")]
    public Color trackColor = new Color(0.9f, 0.7f, 0.3f);
    [Tooltip("跑道宽度")]
    public float trackWidth = 4f;

    [Header("地面设置")]
    [Tooltip("地面大小")]
    public Vector2 groundSize = new Vector2(200, 200);
    [Tooltip("草地颜色")]
    public Color grassColor = new Color(0.3f, 0.5f, 0.2f);
    [Tooltip("道路颜色")]
    public Color roadColor = new Color(0.4f, 0.4f, 0.4f);
    [Tooltip("道路宽度")]
    public float roadWidth = 6f;

    [Header("花坛设置")]
    [Tooltip("是否创建花坛")]
    public bool createFlowerBeds = true;
    [Tooltip("花坛数量")]
    public int flowerBedCount = 8;
    [Tooltip("花坛大小")]
    public float flowerBedSize = 3f;
    [Tooltip("花朵颜色")]
    public Color flowerColor = new Color(1f, 0.8f, 0.2f);
    [Tooltip("花坛边缘颜色")]
    public Color flowerBedBorderColor = new Color(0.5f, 0.4f, 0.3f);

    [Header("长椅设置")]
    [Tooltip("是否创建长椅")]
    public bool createBenches = true;
    [Tooltip("长椅数量")]
    public int benchCount = 10;
    [Tooltip("长椅颜色")]
    public Color benchColor = new Color(0.6f, 0.4f, 0.2f);

    [Header("路灯设置")]
    [Tooltip("是否创建路灯")]
    public bool createStreetLights = true;
    [Tooltip("路灯数量")]
    public int streetLightCount = 8;
    [Tooltip("路灯高度")]
    public float streetLightHeight = 8f;
    [Tooltip("路灯灯杆颜色")]
    public Color streetLightColor = new Color(0.3f, 0.3f, 0.3f);

    void Start()
    {
        if (createOnStart)
        {
            CreateCampus();
        }
    }

    /// <summary>
    /// 创建完整校园场景
    /// </summary>
    public void CreateCampus()
    {
        Debug.Log("[校园创建器] 开始创建校园场景...");

        // 创建地面
        CreateGround();

        // 创建道路
        CreateRoads();

        // 创建房子
        CreateBuildings();

        // 创建树木
        CreateTrees();

        // 创建操场
        CreatePlayground();

        // 创建花坛
        if (createFlowerBeds)
        {
            CreateFlowerBeds();
        }

        // 创建长椅
        if (createBenches)
        {
            CreateBenches();
        }

        // 创建路灯
        if (createStreetLights)
        {
            CreateStreetLights();
        }

        Debug.Log("[校园创建器] 校园场景创建完成！");
    }

    /// <summary>
    /// 创建地面
    /// </summary>
    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "草地";
        ground.transform.localScale = new Vector3(groundSize.x / 10f, 1f, groundSize.y / 10f);

        Renderer renderer = ground.GetComponent<Renderer>();
        Material grassMat = new Material(Shader.Find("Standard"));
        grassMat.color = grassColor;
        renderer.material = grassMat;

        // 提示信息功能需要配合 HoverTooltipManager 脚本使用
        // 如需启用提示功能，请取消以下注释：
        /*
        ObjectTooltipInfo tooltipInfo = ground.AddComponent<ObjectTooltipInfo>();
        tooltipInfo.objectName = "校园草地";
        tooltipInfo.description = "校园的主要绿化区域，环境优美，是学生休闲散步的好去处。";
        */
    }

    /// <summary>
    /// 创建道路
    /// </summary>
    void CreateRoads()
    {
        // 主干道（横向）
        CreateRoad("主干道", new Vector3(0, 0.01f, 0), new Vector3(groundSize.x, 1f, roadWidth));

        // 纵向道路
        CreateRoad("纵向道路", new Vector3(0, 0.01f, 0), new Vector3(roadWidth, 1f, groundSize.y));
    }

    void CreateRoad(string name, Vector3 position, Vector3 scale)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = name;
        road.transform.position = position;
        road.transform.localScale = scale;

        Renderer renderer = road.GetComponent<Renderer>();
        Material roadMat = new Material(Shader.Find("Standard"));
        roadMat.color = roadColor;
        renderer.material = roadMat;

        // 提示信息功能需要配合 HoverTooltipManager 脚本使用
        // 如需启用提示功能，请取消以下注释：
        /*
        ObjectTooltipInfo tooltipInfo = road.AddComponent<ObjectTooltipInfo>();
        tooltipInfo.objectName = name;
        tooltipInfo.description = "校园的主要道路，连接各个区域。";
        */
    }

    /// <summary>
    /// 创建房子
    /// </summary>
    void CreateBuildings()
    {
        float startX = -((buildingCount - 1) * buildingSpacing) / 2f;

        for (int i = 0; i < buildingCount; i++)
        {
            float posX = startX + i * buildingSpacing;
            CreateBuilding($"教学楼{i + 1}", new Vector3(posX, buildingHeight / 2f, -20f));
        }
    }

    void CreateBuilding(string name, Vector3 position)
    {
        // 房子父对象
        GameObject building = new GameObject(name);
        building.transform.position = position;

        // 创建墙壁
        GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walls.name = "墙壁";
        walls.transform.parent = building.transform;
        walls.transform.localPosition = Vector3.zero;
        walls.transform.localScale = new Vector3(buildingWidth, buildingHeight, buildingDepth);

        Renderer wallRenderer = walls.GetComponent<Renderer>();
        Material wallMat = new Material(Shader.Find("Standard"));
        wallMat.color = wallColor;
        wallRenderer.material = wallMat;

        // 创建屋顶（使用倒置的圆柱体模拟）
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roof.name = "屋顶";
        roof.transform.parent = building.transform;
        roof.transform.localPosition = new Vector3(0, buildingHeight / 2f + 1.5f, 0);
        roof.transform.localScale = new Vector3(buildingWidth * 0.8f, 1f, buildingDepth * 0.8f);

        Renderer roofRenderer = roof.GetComponent<Renderer>();
        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.color = roofColor;
        roofRenderer.material = roofMat;

        // 提示信息功能需要配合 HoverTooltipManager 脚本使用
        // 如需启用提示功能，请取消以下注释：
        /*
        ObjectTooltipInfo tooltipInfo = building.AddComponent<ObjectTooltipInfo>();
        tooltipInfo.objectName = name;
        tooltipInfo.description = "校园教学楼，配备现代化教学设施，为学生提供优质的学习环境。";
        */

        Debug.Log($"[校园创建器] 创建房子: {name} 于位置 {position}");
    }

    /// <summary>
    /// 创建树木
    /// </summary>
    void CreateTrees()
    {
        for (int i = 0; i < treeCount; i++)
        {
            Vector3 position = GetRandomTreePosition();
            CreateTree($"树{i + 1}", position);
        }
    }

    void CreateTree(string name, Vector3 position)
    {
        GameObject tree = new GameObject(name);
        tree.transform.position = position;

        // 创建树干 - 底部对齐地面
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "树干";
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, trunkHeight, 0);
        trunk.transform.localScale = new Vector3(trunkWidth, trunkHeight, trunkWidth);

        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = trunkColor;
        trunkRenderer.material = trunkMat;

        // 创建树叶
        GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaves.name = "树叶";
        leaves.transform.parent = tree.transform;
        leaves.transform.localPosition = new Vector3(0, trunkHeight * 2 + leafRadius * 0.5f, 0);
        leaves.transform.localScale = new Vector3(leafRadius * 2f, leafRadius * 2f, leafRadius * 2f);

        Renderer leavesRenderer = leaves.GetComponent<Renderer>();
        Material leavesMat = new Material(Shader.Find("Standard"));
        leavesMat.color = leafColor;
        leavesRenderer.material = leavesMat;

        // 提示信息功能需要配合 HoverTooltipManager 脚本使用
        // 如需启用提示功能，请取消以下注释：
        /*
        ObjectTooltipInfo tooltipInfo = tree.AddComponent<ObjectTooltipInfo>();
        tooltipInfo.objectName = "校园树木";
        tooltipInfo.description = "校园绿化的重要组成部分，为师生提供清新的空气和优美的环境。";
        */

        Debug.Log($"[校园创建器] 创建树: {name} 于位置 {position}");
    }

    Vector3 GetRandomTreePosition()
    {
        // 在操场和房子周围随机分布
        float x = Random.Range(-treeArea.x / 2f, treeArea.x / 2f);
        float z = Random.Range(-treeArea.y / 2f, treeArea.y / 2f);

        // 避开房子区域
        float buildingZoneX = ((buildingCount - 1) * buildingSpacing) / 2f + buildingWidth;
        if (Mathf.Abs(x) < buildingZoneX && z < -10f)
        {
            x += buildingZoneX * 2f;
        }

        // 避开操场区域
        float distFromCenter = Vector2.Distance(new Vector2(x, z), Vector2.zero);
        if (distFromCenter < playgroundRadius + trackWidth + 2f)
        {
            if (x > 0) x += playgroundRadius + trackWidth + 5f;
            else x -= playgroundRadius + trackWidth + 5f;
        }

        return new Vector3(x, 0, z);
    }

    /// <summary>
    /// 创建操场
    /// </summary>
    void CreatePlayground()
    {
        // 跑道
        GameObject track = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        track.name = "操场跑道";
        track.transform.position = new Vector3(0, 0.02f, 20f);
        track.transform.localScale = new Vector3(playgroundRadius * 2f + trackWidth * 2f, 0.1f, playgroundRadius * 2f + trackWidth * 2f);

        Renderer trackRenderer = track.GetComponent<Renderer>();
        Material trackMat = new Material(Shader.Find("Standard"));
        trackMat.color = trackColor;
        trackRenderer.material = trackMat;

        // 操场中心
        GameObject playgroundCenter = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        playgroundCenter.name = "操场中心";
        playgroundCenter.transform.position = new Vector3(0, 0.03f, 20f);
        playgroundCenter.transform.localScale = new Vector3(playgroundRadius * 2f, 0.1f, playgroundRadius * 2f);

        Renderer centerRenderer = playgroundCenter.GetComponent<Renderer>();
        Material centerMat = new Material(Shader.Find("Standard"));
        centerMat.color = playgroundColor;
        centerRenderer.material = centerMat;

        // 提示信息功能需要配合 HoverTooltipManager 脚本使用
        // 如需启用提示功能，请取消以下注释：
        /*
        ObjectTooltipInfo trackTooltip = track.AddComponent<ObjectTooltipInfo>();
        trackTooltip.objectName = "操场跑道";
        trackTooltip.description = "标准400米塑胶跑道，是学生体育锻炼和课外活动的主要场所。";

        ObjectTooltipInfo centerTooltip = playgroundCenter.AddComponent<ObjectTooltipInfo>();
        centerTooltip.objectName = "操场中心";
        centerTooltip.description = "操场中心区域，可用于足球、篮球等运动项目。";
        */

        Debug.Log($"[校园创建器] 创建操场于位置 (0, 0.02, 20)");
    }

    /// <summary>
    /// 创建花坛
    /// </summary>
    void CreateFlowerBeds()
    {
        for (int i = 0; i < flowerBedCount; i++)
        {
            Vector3 position = GetRandomFlowerBedPosition();
            CreateFlowerBed($"花坛{i + 1}", position);
        }
    }

    void CreateFlowerBed(string name, Vector3 position)
    {
        GameObject flowerBed = new GameObject(name);
        flowerBed.transform.position = position;

        // 花坛边缘
        GameObject border = GameObject.CreatePrimitive(PrimitiveType.Cube);
        border.name = "花坛边缘";
        border.transform.parent = flowerBed.transform;
        border.transform.localPosition = new Vector3(0, 0.1f, 0);
        border.transform.localScale = new Vector3(flowerBedSize, 0.2f, flowerBedSize);

        Renderer borderRenderer = border.GetComponent<Renderer>();
        Material borderMat = new Material(Shader.Find("Standard"));
        borderMat.color = flowerBedBorderColor;
        borderRenderer.material = borderMat;

        // 花朵
        GameObject flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flower.name = "花朵";
        flower.transform.parent = flowerBed.transform;
        flower.transform.localPosition = new Vector3(0, 0.3f, 0);
        flower.transform.localScale = new Vector3(flowerBedSize * 0.6f, 0.3f, flowerBedSize * 0.6f);

        Renderer flowerRenderer = flower.GetComponent<Renderer>();
        Material flowerMat = new Material(Shader.Find("Standard"));
        flowerMat.color = flowerColor;
        flowerRenderer.material = flowerMat;

        Debug.Log($"[校园创建器] 创建花坛: {name} 于位置 {position}");
    }

    Vector3 GetRandomFlowerBedPosition()
    {
        float x = Random.Range(-groundSize.x / 4f, groundSize.x / 4f);
        float z = Random.Range(-groundSize.y / 4f, groundSize.y / 4f);

        // 避开房子区域
        if (z < -10f && Mathf.Abs(x) < 50f)
        {
            z = Random.Range(10f, groundSize.y / 4f);
        }

        // 避开操场区域
        float distFromPlayground = Vector2.Distance(new Vector2(x, z - 20), Vector2.zero);
        if (distFromPlayground < playgroundRadius + trackWidth + 5f)
        {
            x += playgroundRadius + 10f;
        }

        return new Vector3(x, 0, z);
    }

    /// <summary>
    /// 创建长椅
    /// </summary>
    void CreateBenches()
    {
        for (int i = 0; i < benchCount; i++)
        {
            Vector3 position = GetRandomBenchPosition();
            CreateBench($"长椅{i + 1}", position);
        }
    }

    void CreateBench(string name, Vector3 position)
    {
        GameObject bench = new GameObject(name);
        bench.transform.position = position;

        // 座椅
        GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.name = "座椅";
        seat.transform.parent = bench.transform;
        seat.transform.localPosition = new Vector3(0, 0.4f, 0);
        seat.transform.localScale = new Vector3(2f, 0.2f, 0.6f);

        Renderer seatRenderer = seat.GetComponent<Renderer>();
        Material benchMat = new Material(Shader.Find("Standard"));
        benchMat.color = benchColor;
        seatRenderer.material = benchMat;

        // 靠背
        GameObject backrest = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backrest.name = "靠背";
        backrest.transform.parent = bench.transform;
        backrest.transform.localPosition = new Vector3(0, 0.8f, -0.2f);
        backrest.transform.localScale = new Vector3(2f, 0.6f, 0.1f);

        Renderer backrestRenderer = backrest.GetComponent<Renderer>();
        backrestRenderer.material = benchMat;

        Debug.Log($"[校园创建器] 创建长椅: {name} 于位置 {position}");
    }

    Vector3 GetRandomBenchPosition()
    {
        float x = Random.Range(-groundSize.x / 4f, groundSize.x / 4f);
        float z = Random.Range(-groundSize.y / 4f, groundSize.y / 4f);

        // 沿道路分布
        if (Random.value > 0.5f)
        {
            x = Random.Range(-groundSize.x / 3f, groundSize.x / 3f);
            z = Random.value > 0.5f ? 6f : -6f;
        }
        else
        {
            z = Random.Range(-groundSize.y / 3f, groundSize.y / 3f);
            x = Random.value > 0.5f ? 6f : -6f;
        }

        // 避开房子和操场
        if (z < -15f)
        {
            z = Random.Range(10f, 30f);
        }

        float distFromPlayground = Vector2.Distance(new Vector2(x, z - 20), Vector2.zero);
        if (distFromPlayground < playgroundRadius + trackWidth + 3f)
        {
            x += playgroundRadius + 5f;
        }

        return new Vector3(x, 0, z);
    }

    /// <summary>
    /// 创建路灯
    /// </summary>
    void CreateStreetLights()
    {
        float spacing = groundSize.x / (streetLightCount + 1);

        for (int i = 0; i < streetLightCount; i++)
        {
            float x = -groundSize.x / 2f + spacing * (i + 1);
            CreateStreetLight($"路灯{i + 1}", new Vector3(x, 0, 25f));
            CreateStreetLight($"路灯{i + 1}_对侧", new Vector3(x, 0, -25f));
        }
    }

    void CreateStreetLight(string name, Vector3 position)
    {
        GameObject streetLight = new GameObject(name);
        streetLight.transform.position = position;

        // Unity Cylinder 默认高度2，Pivot在中心
        // 要让灯杆底部对齐地面(y=0)，需要: localPosition.y - localScale.y = 0
        float poleHeight = streetLightHeight;

        // 灯杆 - localPosition.y = poleHeight 让底部对齐地面
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "灯杆";
        pole.transform.parent = streetLight.transform;
        pole.transform.localPosition = new Vector3(0, poleHeight, 0);
        pole.transform.localScale = new Vector3(0.2f, poleHeight, 0.2f);

        Renderer poleRenderer = pole.GetComponent<Renderer>();
        Material poleMat = new Material(Shader.Find("Standard"));
        poleMat.color = streetLightColor;
        poleRenderer.material = poleMat;

        // 灯头 - 放在灯杆顶部
        GameObject lightHead = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lightHead.name = "灯头";
        lightHead.transform.parent = streetLight.transform;
        lightHead.transform.localPosition = new Vector3(0, poleHeight * 2, 0);
        lightHead.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);

        Renderer lightHeadRenderer = lightHead.GetComponent<Renderer>();
        Material lightMat = new Material(Shader.Find("Standard"));
        lightMat.color = new Color(1f, 1f, 0.8f);
        lightMat.SetFloat("_Metallic", 0.8f);
        lightMat.SetFloat("_Glossiness", 0.9f);
        lightHeadRenderer.material = lightMat;

        Debug.Log($"[校园创建器] 创建路灯: {name} 于位置 {position}");
    }
}
