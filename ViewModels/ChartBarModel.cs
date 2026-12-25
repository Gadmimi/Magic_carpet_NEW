using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic_carpet.ViewModels
{
    public class ChartBarModel
    {
        public string Label { get; set; }       
        public double Value { get; set; }       
        public double Height { get; set; }       
        public string ValueText { get; set; }   
        public string Tooltip { get; set; }      
    }
}
