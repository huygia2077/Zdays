using UnityEngine;

public class zombie_hit_event : MonoBehaviour
{
    [SerializeField] private zombie_attack zombieAttack;

    public void dealAttackDamage()
    {
        zombieAttack.dealAttackDamage();
    }
}