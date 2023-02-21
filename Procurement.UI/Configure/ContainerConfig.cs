using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Procurement.UI.Configure
{
        public class ContainerConfig
        {
            public static IContainer container;
            public static void Configure()
            {
                var builder = new ContainerBuilder();
                builder.RegisterModule<RegisterDependencyModule>();
                container = builder.Build();
            }
        }