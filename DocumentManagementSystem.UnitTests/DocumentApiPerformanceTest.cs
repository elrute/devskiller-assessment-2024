using NUnit.Framework;
using DocumentManagementSystem.Api;
using System;
using System.Diagnostics;
using DocumentManagementSystem.Api.Impl;

namespace DocumentManagementSystem.UnitTests
{
    [TestFixture]
    public class DocumentApiPerformanceTest
    {
        private IDocumentApi _documentApi;

        [SetUp]
        public void Setup()
        {
            _documentApi = DependencyResolver.DocumentApiInstance;
        }

        [TestCaseSource(typeof(VerifyDocumentTestData), nameof(VerifyDocumentTestData.TestedDocuments))]
        public void VerifyDocumentPerformanceTest(Model.Document document)
        {
            StartLog();
            var stopwatch = Stopwatch.StartNew();
            Assert.IsTrue(_documentApi.VerifyDocument(document));
            stopwatch.Stop();
            Assert.LessOrEqual(stopwatch.ElapsedMilliseconds, 5000, "Verification should take less than 5 seconds.");
            StopLog();
        }

        public void StartLog()
        {            
        }

        public void StopLog()
        {            
        }
    }
}
