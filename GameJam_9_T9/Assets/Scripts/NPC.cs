namespace DefaultNamespace
{
    public class NPC : Character
    {
        protected int trust = 0;

        public int GetTrust()
        {
            return trust;
        }

        public void SetTrust(int value)
        {
            trust = value;
        }

        public void RiseTrust()
        {
            trust++;
        }

        public void LowerTrust()
        {
            trust--;
        }
    }
}