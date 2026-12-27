using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic_carpet.Util
{
    public interface IDialogService
    {
        void ShowMessage(string message);   
        string FilePath { get; set; }       
        bool SaveFileDialog();            
        bool Confirm(string message);       
    }
}
