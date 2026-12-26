using UnityEngine;
public class PlayerInteraction : MonoBehaviour
{
    PetrolPumpController held;
    public VehicleController Target;
    public string Action { get; private set; }
    public bool Filling;
    AudioSource hum;

    void Start()
    {
        hum = gameObject.AddComponent<AudioSource>();
        var data = new float[22050];
        for (int i = 0; i < data.Length; i++) data[i] = Mathf.Sin(i * 2 * Mathf.PI * 120 / 22050f) * .15f;
        hum.clip = AudioClip.Create("pump", data.Length, 1, 22050, false);
        hum.clip.SetData(data, 0); hum.loop = true;
    }
    bool Near(Vector3 p) { var d = p - transform.position; d.y = 0; return d.magnitude < 2.5f; }

    void Update()
    {
        var g = GameManager.I; Action = null;
        if (g.State != GameState.Playing) { hum.Stop(); return; }
        if (!held)
        {
            foreach (var p in g.pumps)
                if (p.gameObject.activeSelf && Near(p.transform.position)) Action = "Take nozzle";
        }
        else if (!Target)
        {
            var v = held.vehicle;
            Action = v && v.Arrived && !v.customer.leaving && Near(v.tank.cap.position) ? "Insert nozzle" : Near(held.transform.position) ? "Put back" : null;
        }
        else Action = "Finish & bill";

        bool fill = Filling && Target && g.economy.stock > 0;
        if (fill)
        {
            var t = Target.tank;
            float amount = Mathf.Min(8 * Time.deltaTime, g.economy.stock);
            if (g.economy.autoStop) amount = Mathf.Min(amount, t.requested - t.filled);
            t.filled += amount; g.economy.stock -= amount;
        }
        if (fill && !hum.isPlaying) hum.Play();
        if (!fill) hum.Stop();
    }
    public void Press()
    {
        var g = GameManager.I;
        if (Action == "Take nozzle")
        {
            foreach (var p in g.pumps) if (p.gameObject.activeSelf && Near(p.transform.position)) held = p;
            held.nozzle.Attach(g.player.Hand, new Vector3(.3f, -.3f, .7f));
        }
        else if (Action == "Insert nozzle") { Target = held.vehicle; held.nozzle.Attach(Target.tank.cap, Vector3.zero); }
        else if (Action == "Put back") Drop();
        else if (Action == "Finish & bill") { var v = Target; Drop(); v.customer.Pay(); }
    }
    public void Drop() { if (held) held.nozzle.Return(); held = null; Target = null; Filling = false; }
}
