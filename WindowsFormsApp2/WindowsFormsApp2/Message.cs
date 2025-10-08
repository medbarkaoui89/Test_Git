using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    public enum TypeMessage
    {
        system, common
    }
    public class Message
    {
        public string Name { get; set; }
        public DateTime dateTime {  get; set; }
        public TypeMessage type { get; set; }
        public string texte {  get; set; }

        public Message(string name, DateTime dateTime, TypeMessage type, string texte)
        {
            Name = name;
            this.dateTime = dateTime;
            this.type = type;
            this.texte = texte;
        }
    }
   
}
