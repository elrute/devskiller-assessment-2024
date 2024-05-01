using DocumentManagementSystem.Api.Impl;
using DocumentManagementSystem.UnitTests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework.Api;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Reflection;

namespace DocumentManagementSystem.Tests
{
    /// <summary>
    /// Tests for <see cref="DocumentApiTests"/>
    /// Don't change the code below !!!
    /// </summary>
    [TestClass]
    public class DocumentApiTestsTest
    {
        private static ITestAssemblyRunner NUnitTestAssemblyRunner = null;

        [ClassInitialize]
        public static void SetupTestClass(TestContext context)
        {
            NUnitTestAssemblyRunner = new NUnitTestAssemblyRunner(new DefaultTestAssemblyBuilder());
            NUnitTestAssemblyRunner.Load(Assembly.GetAssembly(typeof(DocumentApiTests)), new Dictionary<string, object>());
        }

        [TestMethod]
        public void CheckUserTests()
        {
            DependencyResolver.DocumentApiInstance = new DocumentApi(); 
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiTests</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Passed, testResult.ResultState.Status);
            Assert.AreEqual(0, testResult.FailCount, "All your tests should pass for the `DocumentApi` implementation (because it is correct)!");
            Assert.IsTrue(testResult.PassCount > 0);
        }

        #region Document-tests

        [TestMethod]
        public void VerifyUserTests_Document_NoTest_IsDocumentNull()
        {
            DependencyResolver.DocumentApiInstance = new DocumentCustomApi(false);
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiTests</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Failed, testResult.ResultState.Status);
            Assert.IsTrue(testResult.FailCount > 0, "There is no test to verify that the document structure has been passed"); // at least one should fail
            Assert.IsTrue(testResult.PassCount > 0);
        }

        #endregion Document-tests

        #region DocumentName-tests

        [TestMethod]
        public void VerifyUserTests_DocumentName_NoTest_IsNameEmpty()
        {
            DependencyResolver.DocumentApiInstance = new DocumentCustomApi(true, true, false);
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiTests</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Failed, testResult.ResultState.Status);
            Assert.IsTrue(testResult.FailCount > 0, "There is no test to verify that the document name is filled in"); // at least one should fail
            Assert.IsTrue(testResult.PassCount > 0); // at least one should pass
        }

        [TestMethod]
        public void VerifyUserTests_DocumentName_NoTest_AtLeastNonBlankCharacter()
        {
            DependencyResolver.DocumentApiInstance = new DocumentCustomApi(true, true, true, false);
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiTests</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Failed, testResult.ResultState.Status);
            Assert.IsTrue(testResult.FailCount > 0, "There is no test to verify that the document name contains only whitespaces"); // at least one should fail
            Assert.IsTrue(testResult.PassCount > 0); // at least one should pass
        }

        [TestMethod]
        public void VerifyUserTests_DocumentName_NoTest_IsNameNull()
        {
            DependencyResolver.DocumentApiInstance = new DocumentCustomApi(true, false);
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiTests</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Failed, testResult.ResultState.Status);
            Assert.IsTrue(testResult.FailCount > 0, "There is no test to verify that the document name is not null"); // at least one should fail
            Assert.IsTrue(testResult.PassCount > 0); // at least one should pass
        }


        #endregion DocumentName-tests

        #region DocumentData-tests

        [TestMethod]
        public void VerifyUserTests_DocumentData_NoTest_DataNull()
        {
            DependencyResolver.DocumentApiInstance = new DocumentCustomApi(true, true, true, true, false); // skip check DocumentData and MD5 
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiTests</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Failed, testResult.ResultState.Status);
            Assert.IsTrue(testResult.FailCount > 0, "There is no test to verify that the document data are passed or contains at least empty array"); // at least one should fail
            Assert.IsTrue(testResult.PassCount > 0); // at least one should pass
        }

        #endregion DocumentData-tests

        #region DocumentApiPerformance-tests

        [TestMethod]
        public void VerifyUserTests_DocumentApiPerformanceTest()
        {
            DependencyResolver.DocumentApiInstance = new DocumentCustomApi();
            var testResult = (TestSuiteResult)NUnitTestAssemblyRunner.Run(null, TestFilter.FromXml("<filter><test>DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest</test></filter>"));
            Assert.AreEqual(NUnit.Framework.Interfaces.TestStatus.Passed, testResult.ResultState.Status);
            Assert.AreEqual(2, testResult.PassCount); 
        }

        #endregion DocumentApiPerformance-tests
    }
}
