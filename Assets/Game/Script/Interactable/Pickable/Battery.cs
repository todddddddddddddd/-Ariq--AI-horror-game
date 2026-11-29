using UnityEngine;

public class Battery : Item
{
    public override void Pickup(PlayerCharacter character)
    {
        base.Pickup(character);
        character.Flashlight.RefillBatteryLevel();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
