using System.Collections.Generic;
using UnityEngine;
public class CustomerManager : MonoBehaviour
{
    // Object pool: each customer and vehicle is reused after leaving.
    readonly List<VehicleController> pool = new List<VehicleController>();
    public VehicleController Get()
    {
        int kind = Random.Range(0, 3);
        var v = pool.Find(x => x.type == kind && !x.gameObject.activeSelf);
        if (!v)
        {
            v = new GameObject(VehicleController.Names[kind]).AddComponent<VehicleController>();
            v.Build(kind); pool.Add(v);
        }
        v.gameObject.SetActive(true);
        return v;
    }
}
