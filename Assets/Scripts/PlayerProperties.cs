using UnityEngine;

public class PlayerProperties : MonoBehaviour
{
    private int health=1;
    private int damage;

    public int Health{
    
    get
    {
        return health;
    }
    set
     {
        health = value;
     }
     
     
     }
     public void TakeDamage(){
        health--;
     }

}
