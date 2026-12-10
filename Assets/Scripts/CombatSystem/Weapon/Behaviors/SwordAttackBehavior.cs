public class SwordAttackBehavior : IWeaponAttackBehavior
{
    public bool Attack(WeaponController weaponController)
    {
        if (weaponController == null || weaponController.WeaponData == null)
            return false;

        var swordHitBox = weaponController.WeaponHitbox as SwordHitBox;
        if (swordHitBox == null)
            return false;

        var weaponData = weaponController.WeaponData;
        swordHitBox.BeginAttack(
            weaponData.Damage,
            weaponData.HitboxStartTime,
            weaponData.HitboxDuration);
        return true;
    }
}
