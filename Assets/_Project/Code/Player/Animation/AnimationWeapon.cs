using UnityEngine;

namespace Player
{
    public class AnimationWeapon : MonoBehaviour
    {
        [SerializeField] private WeaponHandler weaponHandler;
        [SerializeField] private Movement playerMovement;
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject weaponGO;

        [SerializeField] private RuntimeAnimatorController glockController;
        [SerializeField] private RuntimeAnimatorController deagleController;
        [SerializeField] private RuntimeAnimatorController akController;
        [SerializeField] private RuntimeAnimatorController m4Controller;
        [SerializeField] private RuntimeAnimatorController avpController;

        private string _currentWeapon = "";
        private bool _isShooting;
        [SerializeField] private string _currentAnimation = "";

        public bool right = true;

        private void Start()
        {
            SetWeapon(4);
        }

        private void Update()
        {
            updateWeaponAnimation();
        }

        private void updateWeaponAnimation()
        {
            Vector2 input = playerMovement.MoveInput;
            if (input.x != 0)
            {
                bool shouldFaceRight = input.x > 0;
                if (shouldFaceRight != right)
                {
                    FlipAll();
                }
            }

            string animName = getAnimationName(input);

            if (_currentAnimation == animName) return;

            animator.Play(animName);
            _currentAnimation = animName;
        }

        private string getAnimationName(Vector2 dir)
        {
            string animName = dir.magnitude < 0.1f ? "idle" : "run";

            if (dir.magnitude >= 0.1f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                if (angle < 0) angle += 360f;

                if (angle >= 337.5f || angle < 22.5f) animName += "_right";
                else if (angle >= 22.5f && angle < 67.5f) animName += "_up-right";
                else if (angle >= 67.5f && angle < 112.5f) animName += "_up";
                else if (angle >= 112.5f && angle < 157.5f) animName += "_up-right";
                else if (angle >= 157.5f && angle < 202.5f) animName += "_right";
                else if (angle >= 202.5f && angle < 247.5f) animName += "_down-right";
                else if (angle >= 247.5f && angle < 292.5f) animName += "_down";
                else if (angle >= 292.5f && angle < 337.5f) animName += "_down-right";
            }
            else
            {
                // For idle using last dir
                animName += getVectorAnim(_currentAnimation);
            }

            return animName;
        }

        private string getVectorAnim(string anim)
        {
            string[] parts = anim.Split('_');
            if (parts.Length > 1) return "_" + parts[parts.Length - 1];
            return "_down";
        }

        public void Shoot()
        {
            _isShooting = true;
            Invoke(nameof(stopShoot), 0.5f);
        }

        private void stopShoot()
        {
            _isShooting = false;
        }

        public void SetWeapon(int weaponIndex)
        {
            RuntimeAnimatorController controller = getWeaponController(weaponIndex);

            if (controller != null)
            {
                animator.runtimeAnimatorController = controller;
                _currentWeapon = weaponHandler.GetWeaponType();
            }
        }

        private RuntimeAnimatorController getWeaponController(int index)
        {
            switch (index)
            {
                case 0: return glockController;
                case 1: return deagleController;
                case 2: return akController;
                case 3: return m4Controller;
                case 4: return avpController;
                default: return null;
            }
        }

        private void FlipAll()
        {
            right = !right;

            Vector3 weapon = weaponGO.transform.localScale;
            weapon.x *= -1;
            weaponGO.transform.localScale = weapon;
        }
    }
}
