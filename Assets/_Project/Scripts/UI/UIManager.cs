using System.Collections.Generic;
using UnityEngine;
public class UIManager : MonoBehaviour
{
    class Btn { public Rect r; public string label; public System.Action tap; }
    readonly List<Btn> buttons = new List<Btn>();
    string message = ""; float messageUntil;
    float W => Screen.width / GameManager.I.joystick.Scale;
    public void Say(string s) { message = s; messageUntil = Time.time + 3; }
    public bool OverButton(Vector2 p) => buttons.Exists(b => b.r.Contains(p));
    void Add(float x, float y, string label, System.Action tap) => buttons.Add(new Btn { r = new Rect(x, y, 260, 72), label = label, tap = tap });

    void Update()
    {
        var g = GameManager.I; var e = g.economy; float mid = W / 2 - 130;
        buttons.Clear();
        if (g.State == GameState.Menu)
        {
            Add(mid, 300, "PLAY", () => g.SetState(GameState.Playing));
            Add(mid, 390, "Reset save", g.ResetGame);
        }
        else if (g.State == GameState.Paused)
        {
            Add(mid, 250, "Resume", () => g.SetState(GameState.Playing));
            Add(mid, 340, AudioListener.volume > 0 ? "Sound: ON" : "Sound: OFF", () => AudioListener.volume = AudioListener.volume > 0 ? 0 : 1);
            Add(mid, 430, "Buy 50 L fuel", e.BuyFuel);
            Add(mid, 520, e.secondPump ? "Pump 2 owned" : "Pump 2: Rs 8000", e.BuyPump);
            Add(mid, 610, e.autoStop ? "Auto-stop owned" : "Auto-stop: Rs 5000", e.BuyAutoStop);
        }
        else if (g.State == GameState.Summary) Add(mid, 480, "Next day", g.NextDay);
        else if (g.State == GameState.GameOver) Add(mid, 480, "New game", g.ResetGame);
        else
        {
            Add(W - 280, 20, "Pause / Shop", () => { g.interaction.Filling = false; g.SetState(GameState.Paused); });
            if (g.interaction.Action != null) Add(W - 290, 500, g.interaction.Action, g.interaction.Press);
            if (g.interaction.Target) Add(W - 290, 600, "HOLD TO FILL", null);
        }
        bool filling = false; System.Action tapped = null;
        foreach (var p in g.joystick.pointers)
            foreach (var b in buttons)
                if (b.r.Contains(p.pos)) { if (b.tap == null) filling = true; else if (p.began) tapped = b.tap; }
        g.interaction.Filling = filling;
        tapped?.Invoke();
    }

    void OnGUI()
    {
        var g = GameManager.I; var e = g.economy;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * g.joystick.Scale);
        GUI.skin.box.fontSize = 26; GUI.skin.box.alignment = TextAnchor.MiddleCenter; GUI.skin.box.wordWrap = true;
        foreach (var b in buttons) GUI.Box(b.r, b.label);
        var panel = new Rect(W / 2 - 300, 40, 600, 190);
        if (g.State == GameState.Menu) GUI.Box(panel, "PETROL PUMP SIMULATOR 3D");
        if (g.State == GameState.Paused) GUI.Box(panel, "Money Rs " + g.money.Balance + "\nStock " + (int)e.stock + " L");
        if (g.State == GameState.Summary || g.State == GameState.GameOver)
            GUI.Box(panel, (g.State == GameState.GameOver ? "GAME OVER" : "Day " + e.day + " complete") + "\nSales Rs " + e.earned + "\nProfit after rent Rs " + e.profit + "\nMoney Rs " + g.money.Balance);
        if (g.State != GameState.Playing) return;
        GUI.Box(new Rect(20, 20, 420, 130), "Rs " + g.money.Balance + "   Stock " + (int)e.stock + " L\nDay " + e.day + "   Time " + (int)(GameManager.DayLength - g.dayTime) + "s\nToday Rs " + e.earned + "   Served " + e.served + "/" + EconomyManager.Goal);
        string requests = "";
        for (int i = 0; i < 2; i++)
        {
            var v = g.pumps[i].vehicle;
            if (v && v.Arrived && !v.customer.leaving) requests += "Pump " + (i + 1) + ": " + VehicleController.Names[v.type] + " wants " + v.tank.requested + " L (" + (int)v.customer.patience + "s)\n";
        }
        if (requests != "") GUI.Box(new Rect(W / 2 - 200, 100 + 60, 400, 90), requests.Trim());
        var t = g.interaction.Target;
        if (t) GUI.Box(new Rect(W / 2 - 200, 500, 400, 110), t.tank.filled.ToString("0.0") + " / " + t.tank.requested + " L\nRs " + (int)(t.tank.filled * EconomyManager.Price) + "  (Rs " + EconomyManager.Price + "/L)");
        if (Time.time < messageUntil) GUI.Box(new Rect(W / 2 - 250, 620, 500, 60), message);
        if (g.joystick.Moving) { GUI.Box(new Rect(g.joystick.origin - Vector2.one * 80, Vector2.one * 160), ""); GUI.Box(new Rect(g.joystick.knob - Vector2.one * 35, Vector2.one * 70), ""); }
    }
}
