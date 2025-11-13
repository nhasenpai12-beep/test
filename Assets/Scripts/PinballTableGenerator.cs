using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PinballTableGenerator : MonoBehaviour
{
    [Header("Table Dimensions")]
    public float tableWidth = 10f;
    public float tableHeight = 15f;
    public float wallHeight = 2f;
    public float wallThickness = 0.5f;

    [Header("Materials")]
    public Material tableMaterial;
    public Material wallMaterial;
    public Material bumperMaterial;
    public Material targetMaterial;
    public Material rampMaterial;

    [Header("Prefabs")]
    public GameObject bumperPrefab;
    public GameObject targetPrefab;
    public GameObject spinnerPrefab;
    public GameObject ballPrefab;
    public GameObject flipperPrefab;

    [Header("Obstacle Settings")]
    public int bumperCount = 5;
    public int targetCount = 8;
    public int spinnerCount = 2;

    private GameObject tableParent;

    void Start()
    {
        // ensure there's a GameManager in scene
        if (FindObjectOfType<GameManager>() == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }

        GenerateTable();
        PlaceObstacles();
        PlaceFlippers();
        SetupDrain();
        SpawnBall();
    }

    void GenerateTable()
    {
        tableParent = new GameObject("PinballTableRoot");
        tableParent.transform.parent = transform;

        // Create table base (a slightly sloped plane so ball rolls toward flippers)
        GameObject table = GameObject.CreatePrimitive(PrimitiveType.Cube);
        table.name = "PinballTable";
        table.transform.parent = tableParent.transform;
        table.transform.position = new Vector3(0, -0.5f, tableHeight * 0.5f);
        table.transform.localScale = new Vector3(tableWidth, 1f, tableHeight);
        table.transform.rotation = Quaternion.Euler(3f, 0f, 0f); // slight slope

        if (tableMaterial != null)
            table.GetComponent<Renderer>().material = tableMaterial;

        BoxCollider tc = table.GetComponent<BoxCollider>();
        if (tc == null) tc = table.AddComponent<BoxCollider>();

        CreateWalls();
        CreateRampsAndLanes();
        CreateInvisibleCeiling();
    }

    void CreateWalls()
    {
        CreateWall("LeftWall", new Vector3(-tableWidth * 0.5f + wallThickness * 0.5f, wallHeight * 0.5f, tableHeight * 0.5f),
                  new Vector3(wallThickness, wallHeight, tableHeight));
        CreateWall("RightWall", new Vector3(tableWidth * 0.5f - wallThickness * 0.5f, wallHeight * 0.5f, tableHeight * 0.5f),
                  new Vector3(wallThickness, wallHeight, tableHeight));
        CreateWall("BackWall", new Vector3(0, wallHeight * 0.5f, tableHeight - wallThickness * 0.5f),
                  new Vector3(tableWidth, wallHeight, wallThickness));

        float flipperGap = 2.0f;
        CreateWall("FrontWallLeft", new Vector3(- (flipperGap + (tableWidth - flipperGap) * 0.25f), wallHeight * 0.5f, wallThickness * 0.5f),
            new Vector3((tableWidth - flipperGap) * 0.5f, wallHeight, wallThickness));
        CreateWall("FrontWallRight", new Vector3((flipperGap + (tableWidth - flipperGap) * 0.25f), wallHeight * 0.5f, wallThickness * 0.5f),
            new Vector3((tableWidth - flipperGap) * 0.5f, wallHeight, wallThickness));
    }

    void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.parent = tableParent.transform;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.tag = "Wall";

        if (wallMaterial != null)
            wall.GetComponent<Renderer>().material = wallMaterial;

        BoxCollider bc = wall.GetComponent<BoxCollider>();
        if (!bc) bc = wall.AddComponent<BoxCollider>();

        if (!wall.GetComponent<Rigidbody>())
        {
            Rigidbody rb = wall.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }
    }

    void CreateRampsAndLanes()
    {
        CreateRamp("LeftRamp", new Vector3(-3f, 0.2f, 8f), new Vector3(2f, 0.1f, 4f), 25f);
        CreateRamp("RightRamp", new Vector3(3f, 0.2f, 10f), new Vector3(2f, 0.1f, 3f), -25f);
        CreateLaneDivider("LeftLaneDivider", new Vector3(-1f, 0.5f, 6f), new Vector3(0.2f, 1f, 8f));
        CreateLaneDivider("RightLaneDivider", new Vector3(1f, 0.5f, 6f), new Vector3(0.2f, 1f, 8f));
    }

    void CreateRamp(string name, Vector3 position, Vector3 scale, float angle)
    {
        GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = name;
        ramp.transform.parent = tableParent.transform;
        ramp.transform.position = position;
        ramp.transform.localScale = scale;
        ramp.transform.rotation = Quaternion.Euler(angle, 0, 0);

        if (rampMaterial != null)
            ramp.GetComponent<Renderer>().material = rampMaterial;

        BoxCollider bc = ramp.GetComponent<BoxCollider>();
        if (!bc) bc = ramp.AddComponent<BoxCollider>();

        if (!ramp.GetComponent<Rigidbody>())
        {
            Rigidbody rb = ramp.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }
    }

    void CreateLaneDivider(string name, Vector3 position, Vector3 scale)
    {
        GameObject divider = GameObject.CreatePrimitive(PrimitiveType.Cube);
        divider.name = name;
        divider.transform.parent = tableParent.transform;
        divider.transform.position = position;
        divider.transform.localScale = scale;
        divider.tag = "Wall";

        BoxCollider bc = divider.GetComponent<BoxCollider>();
        if (!bc) bc = divider.AddComponent<BoxCollider>();

        Rigidbody rb = divider.AddComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void PlaceObstacles()
    {
        Vector3[] bumperPositions = {
            new Vector3(0f, 1f, 12f),
            new Vector3(-2f, 1f, 10f),
            new Vector3(2f, 1f, 10f),
            new Vector3(-1.5f, 1f, 7f),
            new Vector3(1.5f, 1f, 7f)
        };

        for (int i = 0; i < Mathf.Min(bumperCount, bumperPositions.Length); i++)
            CreateBumper("Bumper_" + i, bumperPositions[i]);

        for (int i = 0; i < targetCount; i++)
        {
            float xPos = -tableWidth * 0.4f + (i % 4) * (tableWidth * 0.8f / 3f);
            float zPos = tableHeight - 1f - (i / 4) * 1.5f;
            CreateTarget("Target_" + i, new Vector3(xPos, 0.6f, zPos));
        }

        CreateSpinner("LeftSpinner", new Vector3(-2.5f, 0.6f, 5f));
        CreateSpinner("RightSpinner", new Vector3(2.5f, 0.6f, 5f));
    }

    void CreateBumper(string name, Vector3 position)
    {
        GameObject bumper;
        if (bumperPrefab != null)
            bumper = Instantiate(bumperPrefab, position, Quaternion.identity, tableParent.transform);
        else
        {
            bumper = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bumper.transform.parent = tableParent.transform;
            bumper.transform.position = position;
            bumper.transform.localScale = Vector3.one * 1.5f;
            Bumper bumperScript = bumper.AddComponent<Bumper>();
            bumperScript.bounceForce = 8f;
            bumperScript.scoreValue = 100;
        }

        bumper.name = name;
        bumper.tag = "Bumper";

        SphereCollider collider = bumper.GetComponent<SphereCollider>();
        if (!collider) collider = bumper.AddComponent<SphereCollider>();
        Rigidbody rb = bumper.GetComponent<Rigidbody>();
        if (!rb) rb = bumper.AddComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void CreateTarget(string name, Vector3 position)
    {
        GameObject target;
        if (targetPrefab != null)
            target = Instantiate(targetPrefab, position, Quaternion.identity, tableParent.transform);
        else
        {
            target = GameObject.CreatePrimitive(PrimitiveType.Cube);
            target.transform.parent = tableParent.transform;
            target.transform.position = position;
            target.transform.localScale = new Vector3(0.6f, 0.6f, 0.15f);
            Target targetScript = target.AddComponent<Target>();
            targetScript.scoreValue = 50;
        }

        target.name = name;
        target.tag = "Target";
        BoxCollider collider = target.GetComponent<BoxCollider>();
        if (!collider) collider = target.AddComponent<BoxCollider>();
        collider.isTrigger = true;
    }

    void CreateSpinner(string name, Vector3 position)
    {
        GameObject spinner;
        if (spinnerPrefab != null)
            spinner = Instantiate(spinnerPrefab, position, Quaternion.identity, tableParent.transform);
        else
        {
            spinner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spinner.transform.parent = tableParent.transform;
            spinner.transform.position = position;
            spinner.transform.localScale = new Vector3(0.4f, 0.1f, 0.4f);
            Spinner spinnerScript = spinner.AddComponent<Spinner>();
            spinnerScript.spinTorque = 50f;
            spinnerScript.reactionForce = 5f;
            spinnerScript.scorePerHit = 10;
        }

        spinner.name = name;
        spinner.tag = "Spinner";
        Rigidbody rb = spinner.GetComponent<Rigidbody>();
        if (!rb) rb = spinner.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        rb.constraints &= ~RigidbodyConstraints.FreezeRotationY;
        rb.mass = 2f;
    }

    void PlaceFlippers()
    {
        CreateFlipper("LeftFlipper", new Vector3(-1.5f, 0.4f, 1.5f), KeyCode.Z, -45f);
        CreateFlipper("RightFlipper", new Vector3(1.5f, 0.4f, 1.5f), KeyCode.X, 45f);
    }

    void CreateFlipper(string name, Vector3 position, KeyCode key, float initialAngle)
    {
        GameObject flipperRoot = new GameObject(name + "_Pivot");
        flipperRoot.transform.parent = tableParent.transform;
        flipperRoot.transform.position = position;

        GameObject flipper;
        if (flipperPrefab != null)
            flipper = Instantiate(flipperPrefab, position, Quaternion.Euler(0, initialAngle, 0), flipperRoot.transform);
        else
        {
            flipper = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flipper.transform.parent = flipperRoot.transform;
            flipper.transform.localPosition = new Vector3(0.6f * Mathf.Sign(initialAngle), 0f, 0f);
            flipper.transform.localScale = new Vector3(1.3f, 0.2f, 0.5f);
            flipper.transform.localRotation = Quaternion.Euler(0, initialAngle, 0);
            flipper.GetComponent<Renderer>().material.color = Color.red;
        }

        Rigidbody rb = flipper.GetComponent<Rigidbody>();
        if (!rb) rb = flipper.AddComponent<Rigidbody>();
        rb.mass = 2f;
        rb.angularDrag = 5f;

        HingeJoint hinge = flipperRoot.AddComponent<HingeJoint>();
        hinge.connectedBody = rb;
        hinge.anchor = Vector3.zero;
        hinge.axis = Vector3.up;
        hinge.autoConfigureConnectedAnchor = false;
        hinge.connectedAnchor = flipper.transform.localPosition;

        JointLimits limits = new JointLimits();
        limits.min = -20f;
        limits.max = 60f;
        hinge.limits = limits;
        hinge.useLimits = true;

        FlipperController fc = flipperRoot.AddComponent<FlipperController>();
        fc.hinge = hinge;
        fc.flipperKey = key;
        fc.motorStrength = 800f;
        fc.restSpeed = -200f;
        fc.activeSpeed = 1000f;
    }

    void CreateInvisibleCeiling()
    {
        GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ceiling.name = "InvisibleCeiling";
        ceiling.transform.parent = tableParent.transform;
        ceiling.transform.position = new Vector3(0, wallHeight + 2f, tableHeight * 0.5f);
        ceiling.transform.localScale = new Vector3(tableWidth, 0.1f, tableHeight);
        
        // Make it invisible
        Renderer renderer = ceiling.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }
        
        // Ensure it has a collider
        BoxCollider bc = ceiling.GetComponent<BoxCollider>();
        if (!bc) bc = ceiling.AddComponent<BoxCollider>();
        
        // Make it static
        Rigidbody rb = ceiling.AddComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void SetupDrain()
    {
        GameObject drain = new GameObject("Drain");
        drain.transform.parent = tableParent.transform;
        drain.transform.position = new Vector3(0f, -0.5f, 0.6f);
        BoxCollider collider = drain.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.size = new Vector3(3.5f, 1f, 1.5f);
        drain.tag = "Drain";

        DrainDetector dd = drain.AddComponent<DrainDetector>();
        dd.gameManager = FindObjectOfType<GameManager>();
    }

    void SpawnBall()
    {
        Vector3 spawnPos = new Vector3(0f, 1f, tableHeight * 0.8f);
        GameObject ball;
        
        if (ballPrefab != null)
            ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
        else
        {
            ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.transform.position = spawnPos;
            ball.transform.localScale = Vector3.one * 0.3f;
            Rigidbody rb = ball.AddComponent<Rigidbody>();
            rb.mass = 0.5f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }
        
        ball.tag = "Ball";
        ball.name = "Ball";
        
        // Register with GameManager
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null) gm.RegisterBall(ball);
        
        // Setup camera to follow ball
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            CameraFollow camFollow = mainCam.GetComponent<CameraFollow>();
            if (camFollow == null)
            {
                camFollow = mainCam.gameObject.AddComponent<CameraFollow>();
                camFollow.offset = new Vector3(0, 10, -6);
                camFollow.smoothSpeed = 5f;
            }
            camFollow.target = ball.transform;
        }
    }
}