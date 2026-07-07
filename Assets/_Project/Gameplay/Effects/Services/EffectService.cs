using System.Collections.Generic;
using _Project.Gameplay.Effects.Runtime;
using UnityEngine;
using Zenject;

namespace _Project.Gameplay.Effects.Services
{
    public class EffectService : ITickable
    {
        private readonly List<DamageOverTimeEffect> _effects = new List<DamageOverTimeEffect>();
        private readonly List<DamageOverTimeEffect> _toRemove = new List<DamageOverTimeEffect>();

        public void AddEffect(DamageOverTimeEffect effect)
        {
            _effects.Add(effect);
        }

        public void Tick()
        {
            _toRemove.Clear();
            foreach (var effect in _effects)
            {
                effect.Tick(Time.deltaTime);
                if (effect.IsFinished)
                    _toRemove.Add(effect);
            }

            foreach (var effect in _toRemove)
                _effects.Remove(effect);
        }
    }
}