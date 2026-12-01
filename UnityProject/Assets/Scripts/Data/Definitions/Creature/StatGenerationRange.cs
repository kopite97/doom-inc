using System;
namespace DoomInc.Prototype
{
    [Serializable]
    public struct StatGenerationRange
    {
        public int minimumHealth, maximumHealth;
        public float minimumSpeed, maximumSpeed;
        public void Validate()
        {
            new BaseStatValues(minimumHealth, minimumSpeed).Validate();
            new BaseStatValues(maximumHealth, maximumSpeed).Validate();
            if (minimumHealth > maximumHealth || maximumHealth == int.MaxValue || minimumSpeed > maximumSpeed)
                throw new ArgumentException("Invalid generation range.");
        }
        public bool Contains(BaseStatValues value) => value.maximumHealth >= minimumHealth && value.maximumHealth <= maximumHealth && value.movementSpeed >= minimumSpeed && value.movementSpeed <= maximumSpeed;
    }
}
