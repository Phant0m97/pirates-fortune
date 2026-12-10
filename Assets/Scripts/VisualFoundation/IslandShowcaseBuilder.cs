using UnityEngine;

/// <summary>
/// Early composition scaffold for the first visual-foundation scene.
/// Replace the generated look-dev meshes with reviewed, authored assets before treating them as final art.
/// Attach to an empty GameObject in a Unity 6 URP scene and press Play.
/// </summary>
public sealed class IslandShowcaseBuilder : MonoBehaviour
{
    [SerializeField] int radialSegments = 18;
    [SerializeField] int islandRings = 7;
    [SerializeField] int seed = 42;
    Material sand, stone, foliage, water, wood, sail, cloth, skin, dark;

    void Start()
    {
        Random.InitState(seed);
        sand = Mat("Lagoon Sand", new Color(.91f,.68f,.32f));
        stone = Mat("Warm Faceted Cliff", new Color(.43f,.31f,.24f));
        foliage = Mat("Canopy Green", new Color(.25f,.52f,.19f));
        water = Mat("Tropical Water", new Color(.08f,.62f,.72f,.88f));
        wood = Mat("Ship Timber", new Color(.35f,.14f,.075f));
        sail = Mat("Oxblood Sailcloth", new Color(.58f,.13f,.18f));
        cloth = Mat("Captain Coat", new Color(.47f,.12f,.16f));
        skin = Mat("Warm Skin", new Color(.77f,.39f,.27f));
        dark = Mat("Leather and Hair", new Color(.12f,.075f,.06f));
        BuildIsland(); BuildOcean(); BuildTrees(); BuildShip(); BuildPirate(); BuildLighting(); BuildGameplay();
    }

    Material Mat(string label, Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var m = new Material(shader) { name = label, color = color };
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .18f);
        return m;
    }

    void BuildIsland()
    {
        // Irregular concentric bands form a broad beach, then broken stepped cliff terraces.
        float[] radii = { 5.9f, 5.35f, 4.7f, 4.05f, 3.35f, 2.55f, 1.5f };
        float[] heights = { .08f, .15f, .28f, .72f, 1.4f, 2.15f, 2.85f };
        for (int r=0;r<radii.Length-1;r++)
        {
            var verts = new Vector3[radialSegments*2]; var tris = new int[radialSegments*6];
            for (int i=0;i<radialSegments;i++)
            {
                float a = Mathf.PI*2*i/radialSegments;
                float n = 1f + .10f*Mathf.Sin(a*3+1.4f) + .055f*Mathf.Sin(a*7+.7f);
                verts[2*i] = new Vector3(Mathf.Cos(a)*radii[r]*n, heights[r], Mathf.Sin(a)*radii[r]*n);
                verts[2*i+1] = new Vector3(Mathf.Cos(a)*radii[r+1]*n, heights[r+1], Mathf.Sin(a)*radii[r+1]*n);
                int k=i*6, p=i*2, q=((i+1)%radialSegments)*2;
                tris[k]=p; tris[k+1]=p+1; tris[k+2]=q; tris[k+3]=p+1; tris[k+4]=q+1; tris[k+5]=q;
            }
            var terrace=AddMesh("Island terrace " + r, verts, tris, r<2?sand:stone); terrace.AddComponent<MeshCollider>().sharedMesh=terrace.GetComponent<MeshFilter>().sharedMesh;
        }
        // A faceted plateau closes the upper landform.
        var top = new Vector3[radialSegments+1]; var ti = new int[radialSegments*3]; top[0]=new Vector3(0,3.05f,0);
        for(int i=0;i<radialSegments;i++) { float a=2*Mathf.PI*i/radialSegments; top[i+1]=new Vector3(Mathf.Cos(a)*1.5f,2.85f,Mathf.Sin(a)*1.5f); ti[i*3]=0; ti[i*3+1]=(i+1)%radialSegments+1; ti[i*3+2]=i+1; }
        var crown=AddMesh("Island crown", top, ti, foliage); crown.AddComponent<MeshCollider>().sharedMesh=crown.GetComponent<MeshFilter>().sharedMesh;
    }

    void BuildOcean()
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Plane); go.name="Animated turquoise ocean"; go.transform.position=new Vector3(0,-.10f,0); go.transform.localScale=new Vector3(30,1,30); go.GetComponent<Renderer>().sharedMaterial=water;
        var wave=go.AddComponent<WaveSurface>(); wave.amplitude=.12f; wave.frequency=.55f;
        Destroy(go.GetComponent<Collider>());
    }

    void BuildTrees()
    {
        for(int i=0;i<13;i++)
        {
            float a=i*2.399f, radius=Random.Range(1.0f,2.6f);
            Vector3 p=new Vector3(Mathf.Cos(a)*radius,3.05f,Mathf.Sin(a)*radius);
            var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder); trunk.name="Palm trunk"; trunk.transform.position=p+Vector3.up*.72f; trunk.transform.localScale=new Vector3(.13f,.78f,.13f); trunk.GetComponent<Renderer>().sharedMaterial=wood;
            for(int j=0;j<5;j++)
            {
                float leafA=j*2*Mathf.PI/5+i; Vector3 dir=new Vector3(Mathf.Cos(leafA),.24f,Mathf.Sin(leafA));
                var leaf=Ellipsoid("Layered palm frond",transform,p+Vector3.up*1.55f+dir*.48f,new Vector3(.16f,.82f,.31f),foliage,7,4); leaf.transform.rotation=Quaternion.FromToRotation(Vector3.up,dir);
            }
        }
    }

    void BuildShip()
    {
        var root=new GameObject("Exploration sloop"); root.transform.position=new Vector3(7,.52f,1); root.transform.rotation=Quaternion.Euler(0,-22,0);
        var transport=root.AddComponent<TransportSloop>();
        var shipCollider=root.AddComponent<BoxCollider>(); shipCollider.center=new Vector3(0,.2f,0); shipCollider.size=new Vector3(5.4f,2.25f,2.0f);
        // Long faceted hull, assembled as tapered custom rings with a raised bow and stern.
        Vector3[] v=new Vector3[16]; int[] t=new int[36];
        Vector3[] ring0={new(-2.3f,.25f,-.55f),new(-1.8f,.25f,-.8f),new(1.6f,.25f,-.8f),new(2.5f,.25f,-.38f),new(2.5f,.25f,.38f),new(1.6f,.25f,.8f),new(-1.8f,.25f,.8f),new(-2.3f,.25f,.55f)};
        Vector3[] ring1={new(-1.65f,-.45f,-.34f),new(-1.25f,-.58f,-.55f),new(1.35f,-.5f,-.55f),new(2.1f,-.18f,-.25f),new(2.1f,-.18f,.25f),new(1.35f,-.5f,.55f),new(-1.25f,-.58f,.55f),new(-1.65f,-.45f,.34f)};
        for(int i=0;i<8;i++){v[i]=ring0[i];v[i+8]=ring1[i];int n=(i+1)%8,k=i*6;t[k]=i;t[k+1]=n;t[k+2]=i+8;t[k+3]=n;t[k+4]=n+8;t[k+5]=i+8;}
        var hull=AddMesh("Carved plank hull",v,t,wood); hull.transform.SetParent(root.transform,false);
        var deck=Cube("Raised timber deck",root.transform,new Vector3(0,.31f,0),new Vector3(3.7f,.12f,1.15f),Mat("Sunlit deck planks",new Color(.59f,.32f,.15f)));
        for(int m=0;m<3;m++)
        {
            float x=-1.15f+m*1.15f; var mast=GameObject.CreatePrimitive(PrimitiveType.Cylinder); mast.name="Mast"; mast.transform.SetParent(root.transform,false); mast.transform.localPosition=new Vector3(x,1.65f,0); mast.transform.localScale=new Vector3(.075f,1.35f,.075f); mast.GetComponent<Renderer>().sharedMaterial=wood;
            Cube("Yardarm",root.transform,new Vector3(x,2.05f,0),new Vector3(.055f,.055f,1.9f),wood);
            var canvas=Cube("Cut sailcloth",root.transform,new Vector3(x,1.63f,0),new Vector3(.045f,.8f,1.45f),sail); canvas.transform.localRotation=Quaternion.Euler(0,0,-4);
        }
        for(int i=0;i<6;i++){float z=-.51f+i*.204f; Cube("Gunwale rail",root.transform,new Vector3(.1f,.58f,z),new Vector3(2.9f,.1f,.07f),wood);}
        for(int i=0;i<5;i++) Rope(root.transform,new Vector3(-1.15f,2.6f,0),new Vector3(1.15f,.45f,-.45f+i*.22f));
    }

    void BuildPirate()
    {
        var root=new GameObject("Captain look-dev mannequin"); root.transform.position=new Vector3(-1.2f,3.05f,0);
        Ellipsoid("Rounded coat torso",root.transform,new Vector3(0,.83f,0),new Vector3(.48f,.72f,.32f),cloth,12,9);
        Ellipsoid("Expressive head",root.transform,new Vector3(0,1.78f,0),new Vector3(.38f,.43f,.34f),skin,14,10);
        Ellipsoid("Tricorn silhouette",root.transform,new Vector3(0,2.18f,0),new Vector3(.67f,.13f,.47f),dark,12,5);
        for(int s=-1;s<=1;s+=2)
        {
            Ellipsoid("Large eye white",root.transform,new Vector3(s*.14f,1.84f,.286f),new Vector3(.105f,.13f,.055f),Mat("Eye ivory",Color.white),8,6);
            Ellipsoid("Eye pupil",root.transform,new Vector3(s*.14f,1.84f,.337f),new Vector3(.045f,.065f,.022f),dark,8,6);
            Ellipsoid("Long sleeve",root.transform,new Vector3(s*.54f,.82f,0),new Vector3(.16f,.47f,.16f),cloth,9,7).transform.localRotation=Quaternion.Euler(0,0,s*14);
            Ellipsoid("Narrow trouser leg",root.transform,new Vector3(s*.19f,.08f,0),new Vector3(.14f,.66f,.16f),dark,9,7);
        }
        // This is a proportions and palette placeholder; replace with sculpted outfit meshes and a rigged model.
    }

    void BuildLighting()
    {
        RenderSettings.ambientLight=new Color(.55f,.68f,.76f); RenderSettings.fog=true; RenderSettings.fogColor=new Color(.60f,.79f,.84f); RenderSettings.fogMode=FogMode.Exponential; RenderSettings.fogDensity=.012f;
        var light=new GameObject("Warm tropical sun").AddComponent<Light>(); light.type=LightType.Directional; light.intensity=1.25f; light.color=new Color(1f,.84f,.66f); light.transform.rotation=Quaternion.Euler(38,-32,0);
        var camera=Camera.main; if(camera==null){var c=new GameObject("Showcase camera").AddComponent<Camera>(); c.tag="MainCamera"; camera=c;} camera.transform.position=new Vector3(13,10,17); camera.transform.LookAt(new Vector3(1,1,0)); camera.fieldOfView=48; camera.backgroundColor=new Color(.48f,.76f,.88f);
    }

    void BuildGameplay()
    {
        var player=new GameObject("Player"); player.transform.position=new Vector3(0,3.2f,0); player.transform.rotation=Quaternion.Euler(0,180,0);
        var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0); cc.stepOffset=.35f; cc.slopeLimit=48;
        var old=Camera.main; if(old!=null) Destroy(old.gameObject);
        var view=new GameObject("First person view"); view.tag="MainCamera"; view.transform.SetParent(player.transform,false); view.transform.localPosition=new Vector3(0,1.58f,0); view.AddComponent<Camera>().fieldOfView=76; view.AddComponent<AudioListener>();
        var controller=player.AddComponent<PirateAdventureController>(); controller.view=view.transform;
        var questNpc=Actor("Harbor lookout",new Vector3(1.9f,.5f,-4.0f),new Color(.17f,.28f,.43f)); questNpc.AddComponent<QuestGiver>();
        var raider=Actor("Beach raider",new Vector3(-1.8f,.2f,-4.4f),new Color(.50f,.14f,.18f)); raider.AddComponent<PirateEnemy>();
        for(int i=0;i<3;i++)
        {
            Vector3 p=new Vector3((i-1)*2.05f,i==1?.55f:.15f,-4.3f);
            var chest=GameObject.CreatePrimitive(PrimitiveType.Cube); chest.name="Buried cache"; chest.transform.position=p+Vector3.up*.28f; chest.transform.localScale=new Vector3(.68f,.5f,.48f); chest.GetComponent<Renderer>().sharedMaterial=Mat("Treasure chest mahogany",new Color(.33f,.15f,.07f));
            var lid=GameObject.CreatePrimitive(PrimitiveType.Cube); lid.name="Brass bound chest lid"; lid.transform.position=p+Vector3.up*.56f; lid.transform.localScale=new Vector3(.7f,.13f,.5f); lid.GetComponent<Renderer>().sharedMaterial=Mat("Treasure brass",new Color(.83f,.56f,.16f));
            Destroy(chest.GetComponent<Collider>()); Destroy(lid.GetComponent<Collider>());
            var trigger=new GameObject("Cache interaction"); trigger.transform.position=p; var col=trigger.AddComponent<SphereCollider>(); col.radius=.95f; col.isTrigger=true; var cache=trigger.AddComponent<TreasureCache>(); cache.cacheId=i;
        }
    }

    GameObject Actor(string label,Vector3 position,Color coatColor)
    {
        var root=new GameObject(label); root.transform.position=position;
        var body=GameObject.CreatePrimitive(PrimitiveType.Capsule); body.name="Coat silhouette (look-dev)"; body.transform.SetParent(root.transform,false); body.transform.localPosition=new Vector3(0,.9f,0); body.transform.localScale=new Vector3(.63f,.82f,.56f); body.GetComponent<Renderer>().sharedMaterial=Mat(label+" coat",coatColor);
        var head=GameObject.CreatePrimitive(PrimitiveType.Sphere); head.name="Head (look-dev)"; head.transform.SetParent(root.transform,false); head.transform.localPosition=new Vector3(0,1.9f,0); head.transform.localScale=new Vector3(.56f,.62f,.54f); head.GetComponent<Renderer>().sharedMaterial=skin;
        var collider=root.AddComponent<CapsuleCollider>(); collider.height=2.2f; collider.radius=.35f; collider.center=new Vector3(0,1.05f,0);
        return root;
    }

    GameObject Cube(string n,Transform p,Vector3 pos,Vector3 scale,Material mat){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
    GameObject Ellipsoid(string n,Transform p,Vector3 pos,Vector3 scale,Material mat,int lon,int lat)
    {
        var verts=new Vector3[(lat+1)*(lon+1)]; var tris=new int[lat*lon*6]; int k=0;
        for(int y=0;y<=lat;y++){float v=(float)y/lat, phi=Mathf.PI*v;for(int x=0;x<=lon;x++){float u=(float)x/lon, theta=2*Mathf.PI*u;verts[y*(lon+1)+x]=new Vector3(Mathf.Sin(phi)*Mathf.Cos(theta),Mathf.Cos(phi),Mathf.Sin(phi)*Mathf.Sin(theta));}}
        for(int y=0;y<lat;y++)for(int x=0;x<lon;x++){int a=y*(lon+1)+x,b=a+lon+1;tris[k++]=a;tris[k++]=b;tris[k++]=a+1;tris[k++]=a+1;tris[k++]=b;tris[k++]=b+1;}
        var g=AddMesh(n,verts,tris,mat);g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;return g;
    }
    GameObject AddMesh(string n,Vector3[] v,int[] t,Material m){var g=new GameObject(n);var mesh=new Mesh{vertices=v,triangles=t};mesh.RecalculateNormals();g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=m;return g;}
    void Rope(Transform p,Vector3 a,Vector3 b){var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder);g.name="Rigging rope";g.transform.SetParent(p,false);g.transform.localPosition=(a+b)*.5f;var d=b-a;g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d.normalized);g.transform.localScale=new Vector3(.018f,d.magnitude*.5f,.018f);g.GetComponent<Renderer>().sharedMaterial=Mat("Rope",new Color(.73f,.59f,.36f));}
}

/// <summary>Subtle local vertex motion for the initial water look-development surface.</summary>
public sealed class WaveSurface : MonoBehaviour
{
    public float amplitude=.12f, frequency=.55f;
    Mesh mesh; Vector3[] baseVertices;
    void Start(){mesh=GetComponent<MeshFilter>().mesh;baseVertices=mesh.vertices;}
    void Update(){if(mesh==null)return;var v=mesh.vertices;float time=Time.time;for(int i=0;i<v.Length;i++){var p=baseVertices[i];v[i].y=p.y+Mathf.Sin((p.x+p.z)*frequency+time)*amplitude;}mesh.vertices=v;mesh.RecalculateNormals();}
}

