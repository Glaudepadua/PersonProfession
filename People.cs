using System;
using System.Collections.Generic;

namespace PersonProfession
{
    public class People
    {
        private Dictionary<string, string> nameToProfession;

        public People()
        {
            nameToProfession = new Dictionary<string, string>
            {
                { "John", "Engineer" },
                { "Mary", "Doctor" },
                { "Peter", "Teacher" },
                { "Anna", "Lawyer" }
            };
        }

        public string FindPerson(string name)
        {
            string profession;

            if(nameToProfession.TryGetValue(name, out profession))
            {
                return profession;
            }

            return "Person not found";
        }

    }
}
