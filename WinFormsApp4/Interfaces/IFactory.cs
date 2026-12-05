using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal interface IFactory<T>
    {
        static abstract T Create();
        static abstract T Create(string textCsv);

    }
}
