using UnityEngine;

namespace Player
{
    public class WeaponHandler : MonoBehaviour
    {
        [SerializeField] private WeaponSO _currentWeapon;
        public string GetWeaponName()
        {
            return _currentWeapon.name;
        }

        public string GetWeaponType()
        {
            return _currentWeapon.type;
        }
        public void EquipWeapon(WeaponSO weapon)
        {
            _currentWeapon = weapon;
        }

        public void Attack()
        {
            if (_currentWeapon == null) return;
        }
    }
}