using UnityEngine;

// SATU-SATUNYA script yang perlu dipasang. Ia merakit dunia, motor, kamera, dan UI.
public class WorldBuilder : MonoBehaviour
{
    Material baseMat;
    Transform world;

    void Awake()
    {
        Time.timeScale = 1f;
        var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseMat = tmp.GetComponent<Renderer>().sharedMaterial; // material bawaan URP
        DestroyImmediate(tmp);
        world = new GameObject("Kota").transform;

        Light sun = BuildSky();
        BuildCity();
        MotorController motor = BuildBike();

        var cp = new GameObject("Checkpoint").AddComponent<Checkpoint>();
        var box = cp.gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true; box.size = new Vector3(14, 4, 1);
        foreach (float x in new[] { -7f, 7f }) Part(PrimitiveType.Cube, cp.transform, new Vector3(x, 0, 0), new Vector3(.3f, 4, .3f), Color.yellow, false);
        Part(PrimitiveType.Cube, cp.transform, new Vector3(0, 2, 0), new Vector3(14, .5f, .2f), Color.yellow, false);

        var cam = Camera.main;
        if (!cam) { cam = new GameObject("Main Camera").AddComponent<Camera>(); cam.tag = "MainCamera"; cam.gameObject.AddComponent<AudioListener>(); }
        cam.farClipPlane = 700f;
        cam.gameObject.AddComponent<CameraFollow>().target = motor.transform;

        var gm = gameObject.AddComponent<GameManager>();
        gm.motor = motor; gm.checkpoint = cp;
        var ui = gameObject.AddComponent<UIManager>();
        ui.speed = motor.GetComponent<SpeedSystem>(); ui.sun = sun;
    }

    Light BuildSky()
    {
        Light sun = null;
        foreach (var l in FindObjectsOfType<Light>()) if (l.type == LightType.Directional) sun = l;
        if (!sun) { sun = new GameObject("Matahari").AddComponent<Light>(); sun.type = LightType.Directional; }
        sun.transform.rotation = Quaternion.Euler(38, -35, 0);
        sun.color = new Color(1f, .93f, .82f);
        sun.intensity = 1.3f;
        sun.shadows = LightShadows.Soft;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(.68f, .78f, .9f);
        RenderSettings.fogStartDistance = 90; RenderSettings.fogEndDistance = 450;
        return sun;
    }

    GameObject Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color color, bool solid = true)
    {
        var o = GameObject.CreatePrimitive(type);
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        o.transform.localScale = scale;
        var m = new Material(baseMat) { color = color };
        o.GetComponent<Renderer>().material = m;
        if (!solid) DestroyImmediate(o.GetComponent<Collider>());
        return o;
    }

    GameObject Box(Vector3 p, Vector3 s, Color c, bool solid = true) => Part(PrimitiveType.Cube, world, p, s, c, solid);

    void BuildCity()
    {
        Box(new Vector3(0, -.5f, 0), new Vector3(200, 1, 1100), new Color(.3f, .42f, .25f));
        Box(new Vector3(0, .005f, 0), new Vector3(14, .01f, 1000), new Color(.12f, .12f, .13f), false);
        for (int z = -495; z < 500; z += 10) Box(new Vector3(0, .02f, z), new Vector3(.25f, .01f, 4), Color.white, false);
        foreach (int side in new[] { -1, 1 })
        {
            Box(new Vector3(side * 6.6f, .02f, 0), new Vector3(.2f, .01f, 1000), Color.yellow, false);
            Box(new Vector3(side * 9, .05f, 0), new Vector3(4, .1f, 1000), Color.gray); // trotoar
            for (int z = -480; z <= 480; z += 24)
            {
                float h = Random.Range(8f, 30f);
                var c = Color.HSVToRGB(Random.value, .18f, Random.Range(.55f, .9f));
                Box(new Vector3(side * 20, h / 2, z), new Vector3(12, h, 16), c);
                for (float y = 3; y < h - 1; y += 3.5f)
                    Box(new Vector3(side * 13.95f, y, z), new Vector3(.1f, 1.4f, 13), new Color(.15f, .3f, .45f), false);

                // Pohon
                Part(PrimitiveType.Cylinder, world, new Vector3(side * 9.5f, 1.2f, z + 8), new Vector3(.35f, 1.2f, .35f), new Color(.35f, .22f, .1f));
                Part(PrimitiveType.Sphere, world, new Vector3(side * 9.5f, 3.2f, z + 8), Vector3.one * 2.4f, new Color(.15f, .5f, .18f), false);
                // Lampu jalan
                Part(PrimitiveType.Cylinder, world, new Vector3(side * 7.6f, 2.5f, z - 4), new Vector3(.15f, 2.5f, .15f), Color.gray);
                Box(new Vector3(side * 6.9f, 5, z - 4), new Vector3(1.6f, .15f, .3f), Color.gray, false);
                Box(new Vector3(side * 6.3f, 4.88f, z - 4), new Vector3(.45f, .12f, .28f), new Color(1f, .95f, .6f), false);
            }
        }
        foreach (int end in new[] { -1, 1 }) Box(new Vector3(0, 1, end * 502), new Vector3(60, 2, 2), Color.red);
    }

    MotorController BuildBike()
    {
        var root = new GameObject("Motor");
        root.transform.position = new Vector3(3, .1f, 0);
        var rb = root.AddComponent<Rigidbody>();
        rb.mass = 200;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        var body = root.AddComponent<BoxCollider>();
        body.center = new Vector3(0, .85f, 0);
        body.size = new Vector3(.5f, .6f, 1.5f);
        rb.centerOfMass = new Vector3(0, .35f, 0);

        var vis = new GameObject("Visual").transform;
        vis.SetParent(root.transform, false);
        Color red = new Color(.8f, .05f, .05f), black = new Color(.05f, .05f, .05f), silver = new Color(.7f, .7f, .75f);
        void B(float y, float z, Vector3 s, Color c, float tilt = 0) =>
            Part(PrimitiveType.Cube, vis, new Vector3(0, y, z), s, c, false).transform.localRotation = Quaternion.Euler(tilt, 0, 0);
        void Ball(Vector3 p, Vector3 s, Color c) => Part(PrimitiveType.Sphere, vis, p, s, c, false);

        B(.55f, 0, new Vector3(.34f, .32f, .5f), silver);             // mesin
        Ball(new Vector3(0, .85f, .18f), new Vector3(.46f, .38f, .7f), red); // tangki
        B(.82f, -.34f, new Vector3(.3f, .12f, .6f), black);           // jok
        B(.88f, -.72f, new Vector3(.24f, .16f, .34f), red, -18);      // buntut
        B(.82f, .6f, new Vector3(.38f, .34f, .26f), red, 20);         // fairing
        Ball(new Vector3(0, .9f, .74f), new Vector3(.2f, .15f, .1f), Color.white); // lampu
        B(1.08f, .48f, new Vector3(.75f, .05f, .05f), black);         // setang
        B(.68f, .66f, new Vector3(.22f, .72f, .07f), silver, -24);    // garpu
        B(.45f, -.55f, new Vector3(.2f, .08f, .65f), black);          // lengan ayun
        B(.38f, -.45f, new Vector3(.42f, .1f, .7f), silver);          // knalpot
        B(1.2f, -.12f, new Vector3(.38f, .55f, .24f), black, 30);     // badan pengendara
        Ball(new Vector3(0, 1.57f, .12f), Vector3.one * .3f, red);    // helm

        var m = root.AddComponent<MotorController>(); // otomatis menambah SpeedSystem
        m.visual = vis;
        m.front = Wheel(root.transform, .72f);
        m.rear = Wheel(root.transform, -.72f);
        m.front.ConfigureVehicleSubsteps(5, 12, 15);
        m.frontMesh = WheelMesh(root.transform, .72f);
        m.rearMesh = WheelMesh(root.transform, -.72f);
        root.AddComponent<MotorAudio>();
        return m;
    }

    WheelCollider Wheel(Transform parent, float z)
    {
        var o = new GameObject("WheelCollider");
        o.transform.SetParent(parent, false);
        o.transform.localPosition = new Vector3(0, .45f, z);
        var w = o.AddComponent<WheelCollider>();
        w.radius = .35f; w.mass = 15; w.suspensionDistance = .2f;
        w.suspensionSpring = new JointSpring { spring = 20000, damper = 2500, targetPosition = .5f };
        var f = w.sidewaysFriction; f.stiffness = 2f; w.sidewaysFriction = f;
        return w;
    }

    Transform WheelMesh(Transform parent, float z)
    {
        var t = new GameObject("Roda").transform;
        t.SetParent(parent, false);
        t.localPosition = new Vector3(0, .35f, z);
        var rot = Quaternion.Euler(0, 0, 90);
        Part(PrimitiveType.Cylinder, t, Vector3.zero, new Vector3(.7f, .08f, .7f), Color.black, false).transform.localRotation = rot;
        Part(PrimitiveType.Cylinder, t, Vector3.zero, new Vector3(.42f, .09f, .42f), Color.gray, false).transform.localRotation = rot;
        Part(PrimitiveType.Cube, t, Vector3.zero, new Vector3(.2f, .4f, .06f), Color.white, false);
        return t;
    }
}
