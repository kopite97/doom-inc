using System;
namespace DoomInc.Prototype
{
    [Serializable]
    public struct BaseStatValues
    {
        public int maximumHealth;
        public float movementSpeed;
        public BaseStatValues(int health, float speed) { maximumHealth = health; movementSpeed = speed; }
        public void Validate()
        {
            if (maximumHealth <= 0 || movementSpeed <= 0 || float.IsNaN(movementSpeed) || float.IsInfinity(movementSpeed))
                throw new ArgumentException("Invalid individual stats.");
        }
    }
}
