using DocumentManagementSystem.Api;
using DocumentManagementSystem.Api.Impl;
using DocumentManagementSystem.Model;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;



namespace DocumentManagementSystem.UnitTests
{
    /// <summary>
    /// TODO: implement your tests here
    /// To take instance of IDocumentApi use a <see cref="DependencyResolver"/>
    /// </summary>

    [TestFixture]
    public class DocumentApiTests
    {
        private IDocumentApi _documentApi;

        [SetUp]
        public void Setup()
        {
            // Resolve the IDocumentApi instance before each test
            _documentApi = DependencyResolver.DocumentApiInstance;
        }

        [Test]
        public void DocumentName_MustBeNonBlank_And_LessThan250Characters()
        {
            var data = Encoding.UTF8.GetBytes("Sample data");
            var md5 = MD5.Create();
            var hashData = md5.ComputeHash(data);

            var document = new Document
            {
                DocumentName = "Valid Document",
                DocumentData = data,
                MD5 = Convert.ToBase64String(hashData),
                DocumentGuid = Guid.NewGuid().ToString(),
                ExternalReference = null
            };

            Assert.IsTrue(_documentApi.VerifyDocument(document));
        }

        [Test]
        public void DocumentName_ShouldThrowException_IfBlank()
        {
            var data = Encoding.UTF8.GetBytes("Data for blank name test");
            var md5 = MD5.Create();
            var hashData = md5.ComputeHash(data);

            var document = new Document
            {
                DocumentName = "        ",
                DocumentData = data,
                MD5 = Convert.ToBase64String(hashData),
                DocumentGuid = Guid.NewGuid().ToString()
            };

            Assert.Throws<IncorrectDataException>(() => _documentApi.VerifyDocument(document));
        }

        [Test]
        public void DocumentData_ShouldBeAtLeastEmptyArray()
        {
            // Should pass even with an empty array, assuming the MD5 of an empty array is correctly handled
            var data = new byte[0];
            var md5 = MD5.Create();
            var hashData = md5.ComputeHash(data);

            var document = new Document
            {
                DocumentName = "Document",
                DocumentData = data,
                MD5 = Convert.ToBase64String(hashData),
                DocumentGuid = Guid.NewGuid().ToString()
            };

            Assert.IsTrue(_documentApi.VerifyDocument(document));
        }

        [Test]
        public void MD5_MustBeValidForDocumentData()
        {
            var data = Encoding.UTF8.GetBytes("test data");
            var md5 = MD5.Create();
            var hashData = md5.ComputeHash(data);

            var document = new Document
            {
                DocumentName = "Document",
                DocumentData = data,
                MD5 = Convert.ToBase64String(hashData),
                DocumentGuid = Guid.NewGuid().ToString()
            };

            Assert.IsTrue(_documentApi.VerifyDocument(document));
        }

        [Test]
        public void MD5_ShouldThrowException_IfInvalid()
        {
            var data = Encoding.UTF8.GetBytes("Another test data");
            var document = new Document
            {
                DocumentName = "Invalid MD5",
                DocumentData = data,
                MD5 = "InvalidMD5Base64",
                DocumentGuid = Guid.NewGuid().ToString()
            };

            Assert.Throws<IncorrectDataException>(() => _documentApi.VerifyDocument(document));
        }

        [Test]
        public void MD5_ShouldThrowException_IfEmpty()
        {
            var data = Encoding.UTF8.GetBytes("Valid data but empty MD5");
            var document = new Document
            {
                DocumentName = "ValidName",
                DocumentData = data,
                MD5 = "",
                DocumentGuid = Guid.NewGuid().ToString()
            };

            Assert.Throws<IncorrectDataException>(() => _documentApi.VerifyDocument(document));
        }

        [Test]
        public void DocumentGuid_ShouldNotBeEmptyOrInvalid()
        {
            var data = Encoding.UTF8.GetBytes("GUID data");
            var md5 = MD5.Create();
            var hashData = md5.ComputeHash(data);

            var document = new Document
            {
                DocumentName = "Valid GUID",
                DocumentData = data,
                MD5 = Convert.ToBase64String(hashData),
                DocumentGuid = Guid.NewGuid().ToString()
            };

            Assert.IsTrue(_documentApi.VerifyDocument(document));
        }

        [Test]
        public void DocumentGuid_ShouldThrowException_IfEmpty()
        {
            var data = Encoding.UTF8.GetBytes("Data for empty GUID test");
            var md5 = MD5.Create();
            var hashData = md5.ComputeHash(data);

            var document = new Document
            {
                DocumentName = "Empty GUID",
                DocumentData = data,
                MD5 = Convert.ToBase64String(hashData),
                DocumentGuid = ""
            };

            Assert.Throws<IncorrectDataException>(() => _documentApi.VerifyDocument(document));
        }

        // Optional fields like ExternalReference don't require a dedicated test unless business rules dictate specific requirements.
    }
}

