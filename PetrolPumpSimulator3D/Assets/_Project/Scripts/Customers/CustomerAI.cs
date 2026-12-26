using UnityEngine;
public class CustomerAI : MonoBehaviour
{
    public float patience;
    public bool leaving;
    PetrolPumpController pump;
    VehicleController Car => GetComponent<VehicleController>();

    public void Begin(PetrolPumpController p)
    {
        pump = p; p.vehicle = Car; leaving = false; patience = 60;
        int[] min = { 10, 3, 25 }, max = { 25, 8, 45 };
        Car.tank.NewRequest(min[Car.type], max[Car.type]);
    }
    public void Leave()
    {
        leaving = true;
        float x = pump.transform.position.x;
        Car.Drive(new Vector3(x + 3, 0, -2.2f), new Vector3(x + 8, 0, -12), new Vector3(32, 0, -12));
    }
    public void Pay()
    {
        var t = Car.tank; var g = GameManager.I;
        float diff = Mathf.Abs(t.filled - t.requested);
        bool happy = t.filled >= t.requested * .9f;
        int pay = Mathf.RoundToInt(Mathf.Min(t.filled, t.requested) * EconomyManager.Price);
        int tip = diff <= .5f ? 20 + Mathf.RoundToInt(patience) : 0;
        g.economy.Sale(pay + tip, t.filled, happy);
        g.ui.Say(happy ? "Paid Rs " + pay + (tip > 0 ? " + tip Rs " + tip : "") : "Angry! Not enough fuel. Paid Rs " + pay);
        Leave();
    }
    void Update()
    {
        var g = GameManager.I;
        if (g.State != GameState.Playing) return;
        if (leaving)
        {
            if (Car.Arrived) { pump.vehicle = null; gameObject.SetActive(false); }
        }
        else if (Car.Arrived && g.interaction.Target != Car && (patience -= Time.deltaTime) <= 0)
        {
            g.ui.Say("A customer got angry and left!"); Leave();
        }
    }
}
