using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal interface ISerialize<T>
    {
        static abstract string Serialize(T obj);
        static abstract T Deserialize(string textCsv);
    }
}
