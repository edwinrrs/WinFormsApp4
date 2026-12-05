using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal interface IUnidOfWork
    {
        void commit();
    }
}
