using UnityEngine;
public static class SaveSystem
{
    [System.Serializable] class Data { public int money, day; public float stock; public bool pump2, autoStop; }
    public static void Save()
    {
        var g = GameManager.I; var e = g.economy;
        PlayerPrefs.SetString("save", JsonUtility.ToJson(new Data { money = g.money.Balance, day = e.day, stock = e.stock, pump2 = e.secondPump, autoStop = e.autoStop }));
        PlayerPrefs.Save();
    }
    public static void Load()
    {
        if (!PlayerPrefs.HasKey("save")) return;
        var d = JsonUtility.FromJson<Data>(PlayerPrefs.GetString("save"));
        var g = GameManager.I; var e = g.economy;
        g.money.Balance = d.money; e.day = d.day; e.stock = d.stock; e.secondPump = d.pump2; e.autoStop = d.autoStop;
    }
}
