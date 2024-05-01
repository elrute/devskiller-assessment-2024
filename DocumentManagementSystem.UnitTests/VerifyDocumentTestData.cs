using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementSystem.UnitTests
{
    public class VerifyDocumentTestData
    {
        private static byte[] Data = UTF8Encoding.UTF8.GetBytes("Data from file");

        public static Model.Document[] TestedDocuments = new[] {
            new Model.Document()
            {
                DocumentName = "Document1",
                DocumentData = Data,
                DocumentGuid = Guid.NewGuid().ToString(),
                ExternalReference = "Reference1",
                MD5 = Convert.ToBase64String(MD5.HashData(Data))
            },
            new Model.Document()
            {
                DocumentName = "Document2",
                DocumentData = Data,
                DocumentGuid = Guid.NewGuid().ToString(),
                ExternalReference = "Reference2",
                MD5 = Convert.ToBase64String(MD5.HashData(Data))
            }
        };
    }
}
