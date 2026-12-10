using UnityEngine;

public class AttackController : BaseMonoBehaviour
{
    [SerializeField] private WeaponEquipmentController _weaponEquipmentController;

    public WeaponController CurrentWeapon => _weaponEquipmentController != null
        ? _weaponEquipmentController.CurrentWeapon
        : null;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadWeaponEquipmentController();
    }

    public bool TryAttack()
    {
        return this.CurrentWeapon != null && this.CurrentWeapon.TryAttack();
    }

    private void LoadWeaponEquipmentController()
    {
        if (_weaponEquipmentController != null)
            return;

        _weaponEquipmentController = GetComponentInParent<WeaponEquipmentController>();
        if (_weaponEquipmentController != null)
            return;

        _weaponEquipmentController = transform.root.GetComponentInChildren<WeaponEquipmentController>(true);
    }
}
