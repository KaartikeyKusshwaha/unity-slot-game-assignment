using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static partial class ProjectBuilder
{
    static Material LoungeMaterial(string name, Color color, float metallic = 0, float smoothness = .35f, bool emissive = false)
    {
        const string folder = "Assets/Materials";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Materials");
        string path = folder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Glossiness", smoothness);
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2.3f);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    static Transform LoungePart(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 size, Material material)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        return part.transform;
    }

    static void BuildLounge3D(Camera camera)
    {
        camera.orthographic = false;
        camera.fieldOfView = 44;
        camera.transform.position = new Vector3(0, 1.5f, -9.5f);
        camera.transform.rotation = Quaternion.Euler(8, 0, 0);
        camera.farClipPlane = 45;
        camera.backgroundColor = new Color(.045f, .018f, .08f);
        QualitySettings.antiAliasing = 4;
        QualitySettings.pixelLightCount = 6;
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 35;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.36f, .23f, .46f);
        RenderSettings.ambientEquatorColor = new Color(.17f, .085f, .26f);
        RenderSettings.ambientGroundColor = new Color(.055f, .025f, .085f);
        var room = new GameObject("The Midnight Express lounge").transform;
        var timber = LoungeMaterial("Polished mahogany", new Color(.12f, .045f, .20f), .15f, .65f);
        var inset = LoungeMaterial("Burgundy panelling", new Color(.26f, .065f, .23f), .05f, .35f);
        var goldMetal = LoungeMaterial("Brushed brass", new Color(.78f, .44f, .66f), .72f, .60f);
        var wall = LoungeMaterial("Warm ivory wall", new Color(.32f, .16f, .40f), 0, .22f);
        var floor = LoungeMaterial("Dark oak floor", new Color(.075f, .028f, .12f), .15f, .70f);
        var glass = LoungeMaterial("Midnight window", new Color(.025f, .015f, .075f), .35f, .85f);
        var velvet = LoungeMaterial("Oxblood upholstery", new Color(.48f, .035f, .16f), 0, .25f);
        var curtain = LoungeMaterial("Curtain satin", new Color(.26f, .075f, .31f), .15f, .45f);
        var lamp = LoungeMaterial("Opal lamp glass", new Color(1, .63f, .81f), .05f, .4f, true);
        var night = LoungeMaterial("Distant night lights", new Color(.55f, .32f, .85f), 0, .5f, true);
        var pinkNeon = LoungeMaterial("Rose accent lighting", new Color(1, .18f, .49f), 0, .6f, true);
        var violetNeon = LoungeMaterial("Violet accent lighting", new Color(.58f, .22f, 1), 0, .6f, true);
        var clockFace = LoungeMaterial("Ivory clock face", new Color(.91f, .80f, .88f), 0, .30f);
        var clockInk = LoungeMaterial("Clock hands", new Color(.04f, .018f, .07f), .1f, .45f);
        LoungePart("Floor", room, PrimitiveType.Cube, new Vector3(0, -3.05f, 3), new Vector3(26, .3f, 25), floor);
        LoungePart("Back wall", room, PrimitiveType.Cube, new Vector3(0, 1.5f, 6.3f), new Vector3(25, 9, .3f), wall);
        LoungePart("Lower timber wall", room, PrimitiveType.Cube, new Vector3(0, -1.45f, 6.02f), new Vector3(25, 3, .24f), timber);
        LoungePart("Dado rail", room, PrimitiveType.Cube, new Vector3(0, .05f, 5.82f), new Vector3(25, .10f, .20f), goldMetal);
        LoungePart("Crown moulding", room, PrimitiveType.Cube, new Vector3(0, 5.5f, 5.95f), new Vector3(25, .20f, .3f), goldMetal);
        for (int i = -6; i <= 6; i++)
        {
            float x = i * 1.8f;
            LoungePart("Recessed wall panel", room, PrimitiveType.Cube, new Vector3(x, -1.45f, 5.84f), new Vector3(1.6f, 2.5f, .12f), inset);
            LoungePart("Panel brass beading", room, PrimitiveType.Cube, new Vector3(x - .72f, -1.45f, 5.76f), new Vector3(.025f, 2.35f, .035f), goldMetal);
            LoungePart("Panel brass beading", room, PrimitiveType.Cube, new Vector3(x + .72f, -1.45f, 5.76f), new Vector3(.025f, 2.35f, .035f), goldMetal);
            LoungePart("Floor inlay", room, PrimitiveType.Cube, new Vector3(x, -2.89f, 2), new Vector3(.025f, .015f, 19), goldMetal);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 5.2f;
            LoungePart("Rose light above seating", room, PrimitiveType.Cube, new Vector3(x, -.65f, 5.65f), new Vector3(3.55f, .045f, .06f), pinkNeon);
            LoungePart("Violet window rim", room, PrimitiveType.Cube, new Vector3(x + side * 2.5f, 2.1f, 5.3f), new Vector3(.045f, 4.5f, .06f), violetNeon);
            var wash = new GameObject("Rose seating light").AddComponent<Light>();
            wash.transform.SetParent(room, false);
            wash.transform.localPosition = new Vector3(x, .35f, 3.9f);
            wash.transform.localRotation = Quaternion.Euler(52, 0, 0);
            wash.type = LightType.Spot;
            wash.color = new Color(1, .18f, .44f);
            wash.intensity = 3.5f;
            wash.range = 7;
            wash.spotAngle = 105;
            LoungePart("Recessed window", room, PrimitiveType.Cube, new Vector3(x, 2.1f, 5.96f), new Vector3(3.4f, 4.4f, .40f), timber);
            LoungePart("Night glass", room, PrimitiveType.Cube, new Vector3(x, 2.1f, 5.70f), new Vector3(3.12f, 4.10f, .06f), glass);
            for (int rail = -1; rail <= 1; rail++)
                LoungePart("Window horizontal brass", room, PrimitiveType.Cube, new Vector3(x, 2.1f + rail * 2.09f, 5.58f), new Vector3(3.3f, .07f, .14f), goldMetal);
            foreach (float offset in new[] { -1.62f, 0, 1.62f })
                LoungePart("Window vertical brass", room, PrimitiveType.Cube, new Vector3(x + offset, 2.1f, 5.57f), new Vector3(.07f, 4.25f, .14f), goldMetal);
            for (int n = 0; n < 7; n++)
                LoungePart("Platform lights", room, PrimitiveType.Sphere, new Vector3(x - 1.3f + n * .42f, 1.05f + (n % 3) * .12f, 5.61f), new Vector3(.025f, .045f, .025f), night);
            for (int edge = -1; edge <= 1; edge += 2)
                for (int fold = 0; fold < 4; fold++)
                    LoungePart("Curtain fold", room, PrimitiveType.Cylinder, new Vector3(x + edge * (1.82f + fold * .14f), 2.1f, 5.35f), new Vector3(.20f, 2.28f, .32f), curtain);
            LoungePart("Bench back", room, PrimitiveType.Cube, new Vector3(x, -1.45f, 4.70f), new Vector3(3.7f, 1.30f, .48f), velvet);
            LoungePart("Bench seat", room, PrimitiveType.Cube, new Vector3(x, -2.12f, 4.10f), new Vector3(3.9f, .42f, 1.50f), velvet);
            for (int leg = -1; leg <= 1; leg += 2)
            {
                LoungePart("Bench leg", room, PrimitiveType.Cylinder, new Vector3(x + leg * 1.55f, -2.58f, 3.65f), new Vector3(.09f, .35f, .09f), goldMetal);
                LoungePart("Armrest upright", room, PrimitiveType.Cylinder, new Vector3(x + leg * 1.85f, -1.82f, 3.55f), new Vector3(.10f, .45f, .10f), goldMetal);
                var arm = LoungePart("Brass armrest", room, PrimitiveType.Cylinder, new Vector3(x + leg * 1.85f, -1.40f, 4.05f), new Vector3(.13f, .62f, .13f), goldMetal);
                arm.localRotation = Quaternion.Euler(90, 0, 0);
            }
            for (int button = 0; button < 7; button++)
                LoungePart("Upholstery button", room, PrimitiveType.Sphere, new Vector3(x - 1.4f + button * .46f, -1.45f, 4.44f), new Vector3(.06f, .06f, .035f), goldMetal);
            // Foreground pilasters frame the view and cast shadows down the room.
            LoungePart("Foreground column", room, PrimitiveType.Cube, new Vector3(side * 8.3f, 1.0f, .3f), new Vector3(.85f, 8, .9f), timber);
            LoungePart("Column trim", room, PrimitiveType.Cube, new Vector3(side * 8.3f, 1.0f, -.18f), new Vector3(.56f, 7.5f, .10f), goldMetal);
        }
        for (int pendant = -1; pendant <= 1; pendant++)
        {
            float x = pendant * 4.5f;
            LoungePart("Pendant stem", room, PrimitiveType.Cylinder, new Vector3(x, 4.45f, 2.6f), new Vector3(.045f, .70f, .045f), goldMetal);
            LoungePart("Pendant shade", room, PrimitiveType.Sphere, new Vector3(x, 3.65f, 2.6f), new Vector3(.85f, .36f, .85f), goldMetal);
            LoungePart("Opal light", room, PrimitiveType.Sphere, new Vector3(x, 3.51f, 2.6f), new Vector3(.65f, .20f, .65f), lamp);
            var glow = new GameObject("Warm pendant light").AddComponent<Light>();
            glow.transform.SetParent(room, false);
            glow.transform.position = new Vector3(x, 3.25f, 2.6f);
            glow.type = LightType.Point;
            glow.color = new Color(1, .48f, .72f);
            glow.range = 9;
            glow.intensity = 2.7f;
        }
        var key = new GameObject("Lounge key light").AddComponent<Light>();
        key.transform.SetParent(room, false);
        key.transform.position = new Vector3(-2, 5, -3);
        key.transform.rotation = Quaternion.Euler(34, 14, 0);
        key.type = LightType.Spot;
        key.spotAngle = 100;
        key.range = 25;
        key.intensity = 4.2f;
        key.color = new Color(.86f, .72f, 1);
        key.shadows = LightShadows.Soft;
        // The clock belongs to the right wall, outside the cabinet and HUD reading area.
        var clock = new GameObject("Wall clock").transform;
        clock.SetParent(room, false);
        clock.localPosition = new Vector3(7.55f, 2.75f, 5.37f);
        var rim = LoungePart("Clock brass rim", clock, PrimitiveType.Cylinder, Vector3.zero, new Vector3(1.15f, .08f, 1.15f), goldMetal);
        rim.localRotation = Quaternion.Euler(90, 0, 0);
        var face = LoungePart("Clock ivory face", clock, PrimitiveType.Cylinder, new Vector3(0, 0, -.09f), new Vector3(1.01f, .025f, 1.01f), clockFace);
        face.localRotation = Quaternion.Euler(90, 0, 0);
        for (int i = 0; i < 12; i++)
        {
            float angle = i * Mathf.PI / 6;
            var marker = LoungePart("Hour marker", clock, PrimitiveType.Cube, new Vector3(Mathf.Sin(angle) * .43f, Mathf.Cos(angle) * .43f, -.13f), new Vector3(.018f, .06f, .01f), clockInk);
            marker.localRotation = Quaternion.Euler(0, 0, -i * 30);
        }
        var hand = LoungePart("Clock minute hand", clock, PrimitiveType.Cube, new Vector3(.08f, .13f, -.15f), new Vector3(.018f, .33f, .018f), clockInk);
        hand.localRotation = Quaternion.Euler(0, 0, -30);
        var hourHand = LoungePart("Clock hour hand", clock, PrimitiveType.Cube, new Vector3(-.10f, -.03f, -.16f), new Vector3(.24f, .025f, .018f), clockInk);
        hourHand.localRotation = Quaternion.Euler(0, 0, 20);
    }
}
