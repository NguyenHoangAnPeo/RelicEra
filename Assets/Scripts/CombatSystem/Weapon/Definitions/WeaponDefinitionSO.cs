using UnityEngine;

public abstract class WeaponDefinitionSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] protected string _id;
    [SerializeField] protected string _weaponName;
    [SerializeField] protected Sprite _icon;

    public string Id => _id;
    public string WeaponName => _weaponName;
    public Sprite Icon => _icon;

    [Header("Combat")]
    [SerializeField] protected float _damage = 10f;

    public float Damage => _damage;
    [Header("Attack Timing")]
    [SerializeField] private float _attackDuration = 0.6f;
    [SerializeField] private float _hitboxStartTime = 0.15f;
    [SerializeField] private float _hitboxDuration = 0.2f;
    [SerializeField] private float _attackCooldown = 2f;

    public float AttackDuration => _attackDuration;
    public float HitboxStartTime => _hitboxStartTime;
    public float HitboxDuration => _hitboxDuration;
    public float AttackCooldown => _attackCooldown;

    [Header("Visual")]
    [SerializeField] protected GameObject _weaponPrefab;

    public GameObject WeaponPrefab => _weaponPrefab;

    //Attack Behaviour
    public abstract IWeaponAttackBehavior CreateAttackBehavior();
}