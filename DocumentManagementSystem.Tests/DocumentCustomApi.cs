using DocumentManagementSystem.Api;
using DocumentManagementSystem.Model;
using System;
using System.Security.Cryptography;

namespace DocumentManagementSystem.Tests
{
    /// <summary>
    /// Don't change the code below !!!
    /// </summary>
    public class DocumentCustomApi : IDocumentApi
    {
        private bool checkDocumentNameNull;
        private bool checkDocumentNameEmpty;
        private bool checkDocumentNameEmptyWhitespaces;
        private bool checkDocumentData;
        private bool checkDocument;

        /// <summary>
        /// Configure the validator behavior 
        /// </summary>
        /// <param name="checkDocument"></param>
        /// <param name="checkDocumentNameNull"></param>
        /// <param name="checkDocumentNameEmpty"></param>
        /// <param name="checkDocumentNameEmptyWhitespaces"></param>
        /// <param name="allowedDocumentLength"></param>
        /// <param name="checkDocumentData"></param>
        public DocumentCustomApi(bool checkDocument = true, bool checkDocumentNameNull = true, bool checkDocumentNameEmpty = true, bool checkDocumentNameEmptyWhitespaces = true, 
            bool checkDocumentData = true)
        {
            this.checkDocument = checkDocument;
            this.checkDocumentNameNull = checkDocumentNameNull;
            this.checkDocumentNameEmpty = checkDocumentNameEmpty;
            this.checkDocumentNameEmptyWhitespaces = checkDocumentNameEmptyWhitespaces;
            this.checkDocumentData = checkDocumentData;
        }

        public bool VerifyDocument(Document document)
        {
            if (document == null && checkDocument)
                throw new IncorrectDataException();
            else if (document == null)
                return true;
            
            if (document.DocumentName == null && checkDocumentNameNull)
                throw new IncorrectDataException();

            if (document.DocumentName == "" && checkDocumentNameEmpty)
                throw new IncorrectDataException();

            if (string.IsNullOrWhiteSpace(document.DocumentName) && document.DocumentName?.Length > 0 && checkDocumentNameEmpty && checkDocumentNameEmptyWhitespaces)
                throw new IncorrectDataException();
            
            if (document.DocumentName?.Length > 250)
                throw new IncorrectDataException();            

            if (document.DocumentData == null && checkDocumentData)
                throw new IncorrectDataException();

            if (string.IsNullOrWhiteSpace(document.MD5))
                throw new IncorrectDataException();

            // check MD5
            if (document.DocumentData != null)
                using (var md5 = MD5.Create())
                {
                    var hash = md5.ComputeHash(document.DocumentData);
                    var base64 = Convert.ToBase64String(hash);

                    if (document.MD5 != base64)
                        throw new IncorrectDataException();
                }

            return true;
        }
    }
}
