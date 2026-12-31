using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class BioVerseIslandSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/BioVerseIsland.unity";
    private static Material sand, grass, darkGrass, water, glass, concrete, wood, leaf, rock, lightMat;

    [MenuItem("Microalgae Hunter/BioVerse/3. Build New BioVerse Island Scene")]
    public static void Build()
    {
        EnsureFolder("Assets", "Scenes");
        CreateMaterials();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.48f, 0.57f, 0.62f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.60f, 0.78f, 0.82f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0018f;

        var sun = new GameObject("BioVerse - Tropical Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
        sun.color = new Color(1f, 0.91f, 0.77f);

        BuildIsland();
        BuildRiver();
        BuildForest();
        BuildLab();
        BuildCoastProps();
        BuildPlayer();
        BuildSignposts();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("BioVerse Island Created",
            "A new playable tropical island scene was created at " + ScenePath +
            ". Your previous SarawakFieldScene was not deleted. Open the new scene and press Play.", "Great");
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
    }

    private static void CreateMaterials()
    {
        sand = Mat("Warm Island Sand", new Color(0.72f,0.61f,0.40f));
        grass = Mat("Island Green", new Color(0.19f,0.34f,0.20f));
        darkGrass = Mat("Deep Forest Green", new Color(0.08f,0.22f,0.13f));
        water = Mat("Lagoon Turquoise", new Color(0.04f,0.43f,0.52f,0.78f));
        glass = Mat("Research Lab Glass", new Color(0.20f,0.70f,0.76f,0.42f));
        concrete = Mat("Lab Pearl Concrete", new Color(0.72f,0.80f,0.80f));
        wood = Mat("Palm Trunk", new Color(0.32f,0.20f,0.10f));
        leaf = Mat("Palm Fronds", new Color(0.10f,0.32f,0.16f));
        rock = Mat("Coastal Stone", new Color(0.25f,0.31f,0.30f));
        lightMat = Mat("BioLab Cyan Light", new Color(0.10f,0.95f,0.90f));
    }

    private static Material Mat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var m = new Material(shader); m.name = name; m.color = color;
        if (color.a < 1f) { m.SetFloat("_Surface", 1f); m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; }
        return m;
    }

    private static void BuildIsland()
    {
        int n=100; float size=520f; var verts=new Vector3[(n+1)*(n+1)]; var uv=new Vector2[verts.Length]; var tris=new int[n*n*6];
        for(int z=0;z<=n;z++) for(int x=0;x<=n;x++)
        {
            float wx=(x/(float)n-0.5f)*size, wz=(z/(float)n-0.5f)*size;
            float r=Mathf.Sqrt(wx*wx+wz*wz);
            float edge=Mathf.Clamp01((245f-r)/65f);
            float hills=(Mathf.Sin(wx*0.025f)*Mathf.Cos(wz*0.021f)*5f + Mathf.PerlinNoise((wx+800f)*0.012f,(wz+800f)*0.012f)*10f);
            float h=2f+edge*(13f+hills);
            float riverX= Mathf.Sin((wz+210f)*0.009f)*58f + 18f;
            float riverDist=Mathf.Abs(wx-riverX);
            if (wz>-190f && wz<190f && riverDist<15f) h=Mathf.Lerp(2.2f,h,Mathf.Clamp01((riverDist-7f)/8f));
            int i=z*(n+1)+x; verts[i]=new Vector3(wx,h,wz); uv[i]=new Vector2(x/(float)n,z/(float)n);
            if(x<n && z<n){int t=(z*n+x)*6; int a=i,b=i+1,c=i+n+1,d=i+n+2; tris[t]=a;tris[t+1]=c;tris[t+2]=b;tris[t+3]=b;tris[t+4]=c;tris[t+5]=d;}
        }
        var mesh=new Mesh(); mesh.name="BioVerse Island Terrain Mesh"; mesh.vertices=verts;mesh.uv=uv;mesh.triangles=tris;mesh.RecalculateNormals();
        var go=new GameObject("BIOVERSE ISLAND - Sculpted Terrain"); go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=grass;go.AddComponent<MeshCollider>().sharedMesh=mesh;
        var ocean=GameObject.CreatePrimitive(PrimitiveType.Plane);ocean.name="SURROUNDING TURQUOISE OCEAN";ocean.transform.position=new Vector3(0,0,0);ocean.transform.localScale=new Vector3(120,1,120);ocean.GetComponent<Renderer>().sharedMaterial=water;
    }

    private static void BuildRiver()
    {
        var root=new GameObject("S-CURVE RIVER - Freshwater to Sea");
        for(int i=0;i<36;i++)
        {
            float t=i/35f; float z=Mathf.Lerp(-190f,195f,t); float x=Mathf.Sin((z+210f)*0.009f)*58f+18f;
            var p=GameObject.CreatePrimitive(PrimitiveType.Cube);p.name="River water segment";p.transform.SetParent(root.transform);
            p.transform.position=new Vector3(x,2.5f,z);p.transform.rotation=Quaternion.Euler(0,Mathf.Cos((z+210f)*0.009f)*25f,0);
            p.transform.localScale=new Vector3(23f,0.35f,12f);p.GetComponent<Renderer>().sharedMaterial=water;Object.DestroyImmediate(p.GetComponent<Collider>());
        }
        var mouth=GameObject.CreatePrimitive(PrimitiveType.Cube);mouth.name="RIVER MOUTH - Estuary Sampling Zone";mouth.transform.position=new Vector3(18,2.2f,205);mouth.transform.localScale=new Vector3(70,0.25f,45);mouth.GetComponent<Renderer>().sharedMaterial=water;Object.DestroyImmediate(mouth.GetComponent<Collider>());
    }

    private static void BuildForest()
    {
        Random.InitState(27);
        for(int i=0;i<145;i++)
        {
            float x=Random.Range(-225f,225f), z=Random.Range(-220f,220f);
            float riverX=Mathf.Sin((z+210f)*0.009f)*58f+18f;
            if(Mathf.Abs(x-riverX)<26f || (x>55&&x<165&&z>25&&z<145)) continue;
            float h=10f+Mathf.PerlinNoise((x+800)*0.012f,(z+800)*0.012f)*10f;
            CreatePalm(new Vector3(x,h,z),Random.Range(0.8f,1.5f));
        }
    }

    private static void CreatePalm(Vector3 pos,float scale)
    {
        var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);trunk.name="Tropical Palm";trunk.transform.position=pos+Vector3.up*3.5f*scale;trunk.transform.localScale=new Vector3(0.55f,3.5f,0.55f)*scale;trunk.GetComponent<Renderer>().sharedMaterial=wood;
        Object.DestroyImmediate(trunk.GetComponent<Collider>());
        for(int k=0;k<7;k++)
        {
            float a=k*Mathf.PI*2f/7f; Vector3 dir=new Vector3(Mathf.Cos(a),-0.32f,Mathf.Sin(a));
            var frond=GameObject.CreatePrimitive(PrimitiveType.Cylinder);frond.name="Palm Frond";frond.transform.position=pos+Vector3.up*7f*scale+dir*2.2f*scale;frond.transform.rotation=Quaternion.FromToRotation(Vector3.up,dir);frond.transform.localScale=new Vector3(0.12f,2.8f,0.35f)*scale;frond.GetComponent<Renderer>().sharedMaterial=leaf;Object.DestroyImmediate(frond.GetComponent<Collider>());
        }
    }

    private static void BuildLab()
    {
        var root=new GameObject("GREEN LAB - BioVerse Research Centre"); Vector3 c=new Vector3(110,18,85);
        Cube(root,"Lab foundation",c+new Vector3(0,-1,0),new Vector3(82,3,58),concrete);
        Cube(root,"Main lab upper floor",c+new Vector3(0,8,0),new Vector3(78,17,54),concrete);
        Cube(root,"Glass front facade",c+new Vector3(0,8,27.4f),new Vector3(65,14,0.5f),glass);
        Cube(root,"Glass west wing",c+new Vector3(-39,8,0),new Vector3(0.5f,14,48),glass);
        Cube(root,"Glass east wing",c+new Vector3(39,8,0),new Vector3(0.5f,14,48),glass);
        Cube(root,"Flat roof",c+new Vector3(0,17,0),new Vector3(84,2,60),concrete);
        Cube(root,"Entrance canopy",c+new Vector3(0,3,34),new Vector3(24,1,13),concrete);
        for(int i=0;i<5;i++){var l=GameObject.CreatePrimitive(PrimitiveType.Cube);l.name="Cyan facade light";l.transform.SetParent(root.transform);l.transform.position=c+new Vector3(-25+i*12,14,27.8f);l.transform.localScale=new Vector3(5,0.35f,0.4f);l.GetComponent<Renderer>().sharedMaterial=lightMat;Object.DestroyImmediate(l.GetComponent<Collider>());}
        var sign=GameObject.CreatePrimitive(PrimitiveType.Cube);sign.name="BIOVERSE RESEARCH CENTRE SIGN";sign.transform.position=c+new Vector3(0,12,29);sign.transform.localScale=new Vector3(30,3,0.6f);sign.GetComponent<Renderer>().sharedMaterial=darkGrass;Object.DestroyImmediate(sign.GetComponent<Collider>());
    }

    private static void BuildCoastProps()
    {
        for(int i=0;i<24;i++)
        {
            float a=i*Mathf.PI*2f/24f;var r=GameObject.CreatePrimitive(PrimitiveType.Sphere);r.name="Coastal boulder";r.transform.position=new Vector3(Mathf.Cos(a)*238f,5f,Mathf.Sin(a)*238f);r.transform.localScale=Vector3.one*Random.Range(4f,10f);r.GetComponent<Renderer>().sharedMaterial=rock;
        }
    }

    private static void BuildPlayer()
    {
        var p=new GameObject("PLAYER - BioVerse Explorer");p.transform.position=new Vector3(0,28,-115);
        var cc=p.AddComponent<CharacterController>();cc.height=2f;cc.radius=0.42f;cc.center=new Vector3(0,1,0);
        var pivot=new GameObject("First Person Camera Pivot");pivot.transform.SetParent(p.transform);pivot.transform.localPosition=new Vector3(0,1.65f,0);
        var cam=pivot.AddComponent<Camera>();cam.tag="MainCamera";cam.fieldOfView=75f;cam.nearClipPlane=0.08f;
        p.AddComponent<AudioListener>();
        var walk=p.AddComponent<BioVerseIslandWalker>();walk.cameraPivot=pivot.transform;
    }

    private static void BuildSignposts()
    {
        CreateMarker("FRESHWATER SAMPLING",new Vector3(-30,4,-10),new Color(0.15f,0.8f,0.9f));
        CreateMarker("ESTUARY SAMPLING",new Vector3(18,4,190),new Color(0.2f,0.9f,0.8f));
        CreateMarker("GREEN LAB",new Vector3(110,21,50),new Color(0.1f,1f,0.85f));
    }

    private static void CreateMarker(string name,Vector3 pos,Color color)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cylinder);o.name="Sampling marker - "+name;o.transform.position=pos;o.transform.localScale=new Vector3(1.2f,2.2f,1.2f);o.GetComponent<Renderer>().sharedMaterial=Mat(name+" Glow",color);Object.DestroyImmediate(o.GetComponent<Collider>());
    }
    private static void Cube(GameObject parent,string name,Vector3 pos,Vector3 scale,Material mat)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(parent.transform);o.transform.position=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=mat;
    }
    private static void EnsureFolder(string parent,string child){if(!AssetDatabase.IsValidFolder(parent+"/"+child))AssetDatabase.CreateFolder(parent,child);}
}