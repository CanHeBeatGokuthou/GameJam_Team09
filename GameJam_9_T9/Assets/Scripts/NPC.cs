using System;

namespace DefaultNamespace
{
    public class NPC : Character
    {
        protected int trust = 0;
        protected String jobTitle = "";

        public int GetTrust()
        {
            return trust;
        }

        public void SetTrust(int value)
        {
            trust = value;
        }
        
        public void SetJobTitle(String name)
        {
            jobTitle = name;
        }
        
        public String GetJobTitle()
        {
            return jobTitle;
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