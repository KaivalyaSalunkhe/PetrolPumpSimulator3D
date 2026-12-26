using UnityEngine;
public class PetrolPumpController : MonoBehaviour
{
    public FuelNozzle nozzle;
    public VehicleController vehicle;
    public void Build(Vector3 pos)
    {
        transform.position = pos;
        GameManager.Part(PrimitiveType.Cube, transform, new Vector3(0, .1f, 0), new Vector3(2.2f, .2f, 1), Color.yellow, true);
        GameManager.Part(PrimitiveType.Cube, transform, new Vector3(0, 1, 0), new Vector3(.9f, 1.8f, .6f), new Color(.1f, .5f, .9f), true);
        GameManager.Part(PrimitiveType.Cube, transform, new Vector3(0, 1.45f, .32f), new Vector3(.65f, .4f, .05f), Color.black);
        nozzle = gameObject.AddComponent<FuelNozzle>();
        nozzle.Build();
    }
}
