using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public string characterName; //player name (useful later?)
    public int maxHP; //max health (see if character is already damaged)
    public int currentHP; //current health - used for most checks
    public int damage; //how much damage can the character do


    public bool Damaged(int dmgTkn) // take damage and then checks health of the character. if is 0 the character has died
    {
        currentHP -= dmgTkn;

        if(currentHP <= 0)
        {
            return true;
        }
        else
        {

            return false;
        }

    }
}
