using UnityEngine;
public class FuelTank : MonoBehaviour
{
    public float requested, filled;
    public Transform cap;
    public void NewRequest(int min, int max) { requested = Random.Range(min, max + 1); filled = 0; }
}
