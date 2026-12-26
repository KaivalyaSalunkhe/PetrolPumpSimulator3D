using UnityEngine;
public class MoneyManager : MonoBehaviour
{
    public int Balance = 5000;
    public void Add(int amount) => Balance += amount;
    public bool Spend(int amount) { if (Balance < amount) return false; Balance -= amount; return true; }
}
