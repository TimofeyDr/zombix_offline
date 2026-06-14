using UnityEngine;
using UnityEngine.Events;

namespace Player
{
    public class Stats : MonoBehaviour
    {
        [SerializeField] private int _hp = 100;
        [SerializeField] private int _maxHp = 100;
        [SerializeField] private string _nickname = "Player";
        [SerializeField] private int _level = 1;
        [SerializeField] private int _exp = 0;

        public UnityAction<int, int> OnHealthChanged;
        public UnityAction<int, int> OnDamage;
        public UnityAction<int, int> OnHeal;
        public event UnityAction<int> OnLevelChanged;
        public event UnityAction<int, int> OnExpChanged;
        public event UnityAction<string> OnNicknameChanged;

        public int Hp
        {
            get => _hp;
            private set
            {
                int oldHp = _hp;
                _hp = Mathf.Clamp(value, 0, MaxHp);

                if(_hp > oldHp)
                {
                    int healAmount = _hp - oldHp;
                    OnHeal?.Invoke(healAmount, _hp);
                }
                else if (_hp < oldHp)
                {
                    int damageAmount = oldHp - _hp;
                    OnDamage?.Invoke(damageAmount, _hp);
                }

                OnHealthChanged?.Invoke(_hp, MaxHp);

                if (_hp <= 0)
                {
                    Die();
                }
            }
        }

        public int MaxHp
        {
            get => _maxHp;
            private set
            {
                _maxHp = value;
                OnHealthChanged?.Invoke(Hp, _maxHp);
            }
        }

        public string Nickname
        {
            get => _nickname;
            private set
            {
                _nickname = value;
                OnNicknameChanged?.Invoke(_nickname);
            }
        }

        public int Level
        {
            get => _level;
            private set
            {
                _level = value;
                OnLevelChanged?.Invoke(_level);
            }
        }

        public int Exp
        {
            get => _exp;
            private set
            {
                _exp = value;
                int requiredExp = GetRequiredExp();
                OnExpChanged?.Invoke(_exp, requiredExp);
            }
        }

        public void Initialize(string nickname, int level, int hp, int maxHp, int exp)
        {
            _nickname = nickname;
            _level = level;
            _maxHp = maxHp;
            _hp = Mathf.Clamp(hp, 0, maxHp);
            _exp = exp;

            OnNicknameChanged?.Invoke(_nickname);
            OnLevelChanged?.Invoke(_level);
            OnHealthChanged?.Invoke(_hp, _maxHp);
            OnExpChanged?.Invoke(_exp, GetRequiredExp());
        }

        public void Initialize() =>
            Initialize(_nickname, _level, _hp, _maxHp, _exp);

        public void TakeDamage(int damage)
        {
            Hp -= damage;
        }

        public void Heal(int amount)
        {
            Hp += amount;
        }

        public void AddExp(int amount)
        {
            Exp += amount;
            while (Exp >= GetRequiredExp())
            {
                Exp -= GetRequiredExp();
                LevelUp();
            }
        }

        private void LevelUp()
        {
            Level++;
            MaxHp += 10;
            Hp = MaxHp;
        }

        private int GetRequiredExp()
        {
            return Level * 100;
        }

        public void SetNickname(string nickname)
        {
            Nickname = nickname;
        }

        private void Die()
        {
            Debug.Log("Player died");
            Heal(_maxHp);
        }
    }
}
