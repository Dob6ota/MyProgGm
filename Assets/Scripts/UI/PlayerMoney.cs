using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    public int Coins = 0;

    public void AddCoins(int amount)
    {
        Coins += amount;
    }

    public bool SpendCoins(int amount)
    {
        if (Coins < amount)
            return false;

        Coins -= amount;
        return true;
    }
}