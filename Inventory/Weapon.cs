using System.ComponentModel.DataAnnotations;

public class Weapon : Item
{
    public int MinDamage;
    public int MaxDamage;
    public int Attack()
    {
        return 3;
    }
    
}
