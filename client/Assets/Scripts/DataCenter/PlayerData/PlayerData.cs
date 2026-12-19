using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine.UIElements;

public class PlayerData
{
    public string account;
    public string password;

    public List<int> playerOwns;

    public int money = -1;

    public void AddHero(int id)
    {
        playerOwns.Add(id);
    }

    public bool CheakOwns(int id)
    {
        bool result = false;
        foreach(var item in playerOwns)
        {
            if(item == id)
            {
                result = true;
                break;
            }
        }
        return result;
    }
}