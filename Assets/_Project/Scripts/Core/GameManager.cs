using UnityEngine;
public enum GameState { Menu, Playing, Paused, Summary, GameOver }
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public GameState State = GameState.Menu;
    public MoneyManager money; public EconomyManager economy; public UIManager ui;
    public PlayerController player; public PlayerInteraction interaction; public MobileJoystick joystick;
    public CustomerManager customers; public VehicleSpawner spawner;
    public PetrolPumpController[] pumps = new PetrolPumpController[2];
    public const float DayLength = 180f;
    public float dayTime;
    Light sun;
    // Keeps these components in Android builds (engine code stripping).
    static readonly System.Type[] keep = { typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider), typeof(CapsuleCollider), typeof(SphereCollider) };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { if (!FindAnyObjectByType<GameManager>()) new GameObject("GameManager").AddComponent<GameManager>(); }

    public static GameObject Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 size, Color color, bool solid = false)
    {
        var g = GameObject.CreatePrimitive(type);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos; g.transform.localScale = size;
        g.GetComponent<Renderer>().material.color = color;
        if (!solid) Destroy(g.GetComponent<Collider>());
        return g;
    }

    void Start()
    {
        I = this; Application.targetFrameRate = 60;
        sun = FindAnyObjectByType<Light>();
        var t = new GameObject("Station").transform;
        Part(PrimitiveType.Cube, t, new Vector3(0, -.5f, 0), new Vector3(70, 1, 45), new Color(.4f, .7f, .35f), true);
        Part(PrimitiveType.Cube, t, new Vector3(0, .01f, 0), new Vector3(26, .02f, 14), Color.gray);
        Part(PrimitiveType.Cube, t, new Vector3(0, .02f, -12), new Vector3(70, .02f, 6), new Color(.2f, .2f, .22f));
        Part(PrimitiveType.Cube, t, new Vector3(0, 4.5f, -1), new Vector3(17, .4f, 8), new Color(.9f, .25f, .2f));
        foreach (float x in new[] { -8f, 8f }) Part(PrimitiveType.Cube, t, new Vector3(x, 2.25f, 1), new Vector3(.3f, 4.5f, .3f), Color.white, true);
        Part(PrimitiveType.Cube, t, new Vector3(0, 1.75f, 10), new Vector3(9, 3.5f, 4), new Color(1f, .85f, .5f), true);
        Part(PrimitiveType.Cube, t, new Vector3(0, 1.2f, 7.95f), new Vector3(1.4f, 2.4f, .1f), new Color(.2f, .4f, .7f));
        for (int i = -3; i <= 3; i++)
        {
            Part(PrimitiveType.Cylinder, t, new Vector3(i * 6, 1, 15), new Vector3(.5f, 1, .5f), new Color(.45f, .3f, .15f), true);
            Part(PrimitiveType.Sphere, t, new Vector3(i * 6, 3, 15), Vector3.one * 2.8f, new Color(.15f, .55f, .2f));
        }
        money = gameObject.AddComponent<MoneyManager>();
        economy = gameObject.AddComponent<EconomyManager>();
        SaveSystem.Load();
        joystick = gameObject.AddComponent<MobileJoystick>();
        ui = gameObject.AddComponent<UIManager>();
        for (int i = 0; i < 2; i++)
        {
            pumps[i] = new GameObject("Pump " + (i + 1)).AddComponent<PetrolPumpController>();
            pumps[i].Build(new Vector3(i == 0 ? -4 : 4, 0, 0));
        }
        pumps[1].gameObject.SetActive(economy.secondPump);
        var p = new GameObject("Player");
        p.transform.position = new Vector3(0, 1.1f, 5); p.transform.rotation = Quaternion.Euler(0, 180, 0);
        player = p.AddComponent<PlayerController>();
        interaction = p.AddComponent<PlayerInteraction>();
        customers = gameObject.AddComponent<CustomerManager>();
        spawner = gameObject.AddComponent<VehicleSpawner>();
    }

    void Update()
    {
        if (State != GameState.Playing) return;
        dayTime += Time.deltaTime;
        if (sun) sun.intensity = Mathf.Lerp(1.2f, .35f, Mathf.InverseLerp(.6f, 1f, dayTime / DayLength));
        if (dayTime >= DayLength) EndDay();
    }

    public void SetState(GameState s) { State = s; Time.timeScale = s == GameState.Paused ? 0 : 1; }

    void EndDay()
    {
        interaction.Drop(); spawner.Clear(); economy.CloseDay(); SaveSystem.Save();
        bool broke = money.Balance < 0 || (money.Balance < EconomyManager.Cost && economy.stock < 2);
        SetState(broke ? GameState.GameOver : GameState.Summary);
    }

    public void NextDay() { dayTime = 0; economy.NewDay(); SaveSystem.Save(); SetState(GameState.Playing); }

    public void ResetGame()
    {
        PlayerPrefs.DeleteAll(); Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += Reboot;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    static void Reboot(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= Reboot; Boot();
    }

    void OnApplicationPause(bool paused) { if (paused && economy) SaveSystem.Save(); }
}
