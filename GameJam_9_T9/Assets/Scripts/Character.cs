using System.Collections.Generic;

namespace DefaultNamespace
{
    public abstract class Character
    {
        private Dictionary<string, Dictionary<string, string>> _dialogue =
            new Dictionary<string, Dictionary<string, string>>();

        public Dictionary<string, Dictionary<string, string>> GetDialogue()
        {
            return _dialogue;
        }

        public void SetDialogue(Dictionary<string, Dictionary<string, string>> dialogue)
        {
            _dialogue = dialogue;
        }
    }
}