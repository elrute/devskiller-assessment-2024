using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Api.Impl
{

    /// <summary>
    /// Don't change the code below !!!
    /// </summary>
    public class DependencyResolver
    {
        /// <summary>
        /// Returns instance of IDocumentApi
        /// </summary>
        public static IDocumentApi DocumentApiInstance { get; set; } = new DocumentApi();
    }
}
