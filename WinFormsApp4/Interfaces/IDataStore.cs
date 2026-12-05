using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal interface IDataStore<T>
    {
        IEnumerable<T> LoadAll();
        void SaveAll(IEnumerable<T> items);
    }
}
