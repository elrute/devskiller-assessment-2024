using DocumentManagementSystem.Api.Impl;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementSystem.UnitTests
{
    public class DocumentApiPerformanceTest
    {
        public void VerifyDocumentPerformanceTest(Model.Document document)
        {
            Assert.IsTrue(DependencyResolver.DocumentApiInstance.VerifyDocument(document));
        }

        public void StartLog()
        {
        }

        public void StopLog()
        {
        }
    }
}
