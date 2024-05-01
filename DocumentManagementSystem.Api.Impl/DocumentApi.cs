using DocumentManagementSystem.Model;
using System;
using System.Security.Cryptography;

namespace DocumentManagementSystem.Api.Impl
{
    /// <summary>
    /// Don't change the code below !!!
    /// </summary>
    public class DocumentApi : IDocumentApi
    {
        public bool VerifyDocument(Document document)
        {
            if (document == null)
                throw new IncorrectDataException();
            
            if (string.IsNullOrWhiteSpace(document.DocumentName) || document.DocumentName.Length > 250)
                throw new IncorrectDataException();
            
            if (string.IsNullOrWhiteSpace(document.MD5))
                throw new IncorrectDataException();

            if (document.DocumentData == null)
                throw new IncorrectDataException();
            
            // check MD5
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(document.DocumentData);
                var base64 = Convert.ToBase64String(hash);

                if (document.MD5 != base64)
                    throw new IncorrectDataException();
            }

            if (string.IsNullOrWhiteSpace(document.DocumentGuid) || !Guid.TryParse(document.DocumentGuid, out Guid guid))
                throw new IncorrectDataException();

            return true;
        }
    }
}
