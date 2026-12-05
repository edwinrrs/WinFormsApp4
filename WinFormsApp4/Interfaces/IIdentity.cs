using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal interface IIdentity<TId>
    {
        TId Id { get; set; }
    }
}
