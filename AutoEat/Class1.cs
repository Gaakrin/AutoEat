using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

[BepInPlugin("gaakrin.autoeat", "AutoEat", "1.2.0")]
public class AutoEat : BaseUnityPlugin
{
    private ConfigEntry<bool> enableAutoEat;

    private void Awake()
    {
        enableAutoEat = Config.Bind(
            "General",              
            "EnableAutoEat",        
            true,                   
            "Enable/disable AutoEat" 
        );
    }

    float[] autoEatCountdowns = new float[8];
    bool[] hasShown = new bool[8];

    private void Update()
    {
        if (!enableAutoEat.Value) return;

        var player = Player.m_localPlayer;
        if (player == null) return;

        var foods = player.GetFoods();

        for (int i = 0; i < foods.Count; i++)
        {
            var food = foods[i];
            var inv = player.GetInventory();
            var item = inv.GetItem(food.m_item.m_shared.m_name);
            if (item == null) continue;

            if (food.CanEatAgain()) 
            {
                if (!hasShown[i])
                {
                    MessageHud.instance.ShowMessage(
                        MessageHud.MessageType.Center,
                        $"Auto eating {food.m_item.m_shared.m_name} in 5 mins"
                    );
                    hasShown[i] = true;
                }

                autoEatCountdowns[i] += Time.deltaTime;

                if (autoEatCountdowns[i] >= 290f)
                {
                    player.ConsumeItem(inv, item);
                    autoEatCountdowns[i] = 0f;
                    hasShown[i] = false;
                }
            } 
        }
    }
}