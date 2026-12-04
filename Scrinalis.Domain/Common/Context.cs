using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Scrinalis.Domain.Common
{
    public sealed class Context
    {
        private static readonly Lazy<Context> _instance = new Lazy<Context>(() => new Context());

        public static Context Instance => _instance.Value;

        private Context() { }


    }
}
