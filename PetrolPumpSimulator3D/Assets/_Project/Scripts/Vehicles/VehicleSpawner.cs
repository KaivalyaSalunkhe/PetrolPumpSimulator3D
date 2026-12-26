using UnityEngine;
public class VehicleSpawner : MonoBehaviour
{
    float timer = 2;
    void Update()
    {
        var g = GameManager.I;
        if (g.State != GameState.Playing || (timer -= Time.deltaTime) > 0) return;
        foreach (var pump in g.pumps)
        {
            if (!pump.gameObject.activeSelf || pump.vehicle) continue;
            var v = g.customers.Get();
            float x = pump.transform.position.x;
            v.transform.position = new Vector3(-32, 0, -12);
            v.Drive(new Vector3(x - 8, 0, -12), new Vector3(x - 3, 0, -2.2f), new Vector3(x, 0, -2.2f));
            v.customer.Begin(pump);
            timer = 5; return;
        }
    }
    public void Clear()
    {
        foreach (var p in GameManager.I.pumps) if (p.vehicle) { p.vehicle.gameObject.SetActive(false); p.vehicle = null; }
        timer = 2;
    }
}
