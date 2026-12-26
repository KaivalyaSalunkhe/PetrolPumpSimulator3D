using System.Collections.Generic;
using UnityEngine;
public class VehicleController : MonoBehaviour
{
    public int type;
    public FuelTank tank;
    public CustomerAI customer;
    readonly Queue<Vector3> path = new Queue<Vector3>();
    public bool Arrived => path.Count == 0;
    public static readonly string[] Names = { "Car", "Bike", "Truck" };

    public void Build(int kind)
    {
        type = kind;
        float len = new[] { 3.2f, 1.6f, 5f }[kind], wide = new[] { 1.6f, .4f, 2f }[kind], high = new[] { .7f, .5f, 1.6f }[kind];
        var body = new Color(Random.value, Random.value, Random.value);
        GameManager.Part(PrimitiveType.Cube, transform, new Vector3(0, .4f + high / 2, 0), new Vector3(len, high, wide), body);
        if (kind == 0) GameManager.Part(PrimitiveType.Cube, transform, new Vector3(-.2f, 1.35f, 0), new Vector3(1.6f, .5f, 1.4f), Color.cyan);
        foreach (float x in new[] { -len * .35f, len * .35f })
            GameManager.Part(PrimitiveType.Cylinder, transform, new Vector3(x, .4f, 0), new Vector3(.8f, wide / 2 + .05f, .8f), Color.black).transform.localRotation = Quaternion.Euler(90, 0, 0);
        GameManager.Part(PrimitiveType.Sphere, transform, new Vector3(len * .2f, high + .8f, 0), Vector3.one * .45f, new Color(.85f, .6f, .45f));
        tank = gameObject.AddComponent<FuelTank>();
        tank.cap = GameManager.Part(PrimitiveType.Sphere, transform, new Vector3(-len * .25f, .4f + high * .7f, wide / 2), Vector3.one * .2f, Color.yellow).transform;
        customer = gameObject.AddComponent<CustomerAI>();
    }
    public void Drive(params Vector3[] points) { path.Clear(); foreach (var p in points) path.Enqueue(p); }
    void Update()
    {
        if (path.Count == 0) return;
        transform.position = Vector3.MoveTowards(transform.position, path.Peek(), 9 * Time.deltaTime);
        if (transform.position == path.Peek()) path.Dequeue();
    }
}
