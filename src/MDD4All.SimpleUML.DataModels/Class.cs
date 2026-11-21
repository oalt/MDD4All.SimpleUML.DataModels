using System.Collections.Generic;

namespace MDD4All.SimpleUML.DataModels
{
    public class Class : Classifier
    {
        public List<Attribute> Attributes { get; set; } = new List<Attribute>();
    }
}
