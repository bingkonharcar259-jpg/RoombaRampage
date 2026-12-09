using UnityEngine;

public static class ScrapCoinWallet
{
    private const string BalanceKey = "ScrapCoinBalance";
    private const int StartingBalance = 120;

    public static int Balance
    {
        get { return Mathf.Max(0, PlayerPrefs.GetInt(BalanceKey, StartingBalance)); }
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        PlayerPrefs.SetInt(BalanceKey, Balance + amount);
        PlayerPrefs.Save();
    }

    public static bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || Balance < amount)
            return false;

        PlayerPrefs.SetInt(BalanceKey, Balance - amount);
        PlayerPrefs.Save();
        return true;
    }
}
