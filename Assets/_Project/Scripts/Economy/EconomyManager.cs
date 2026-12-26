using UnityEngine;
public class EconomyManager : MonoBehaviour
{
    public const int Price = 105, Cost = 90, Rent = 200, Goal = 5, Bonus = 500;
    public float stock = 200;
    public int day = 1, served, earned, profit;
    public bool secondPump, autoStop;
    MoneyManager Money => GameManager.I.money;

    public void Sale(int payment, float litres, bool happy)
    {
        Money.Add(payment); earned += payment; profit += payment - Mathf.RoundToInt(litres * Cost);
        if (happy && ++served == Goal) { Money.Add(Bonus); profit += Bonus; GameManager.I.ui.Say("Mission complete! +Rs " + Bonus); }
    }
    public void BuyFuel()
    {
        int litres = Mathf.Min(50, Money.Balance / Cost, (int)(500 - stock));
        if (litres > 0 && Money.Spend(litres * Cost)) stock += litres;
    }
    public void BuyPump()
    {
        if (secondPump || !Money.Spend(8000)) return;
        secondPump = true; GameManager.I.pumps[1].gameObject.SetActive(true);
    }
    public void BuyAutoStop() { if (!autoStop && Money.Spend(5000)) autoStop = true; }
    public void CloseDay() { Money.Balance -= Rent; profit -= Rent; }
    public void NewDay() { day++; served = earned = profit = 0; }
}
