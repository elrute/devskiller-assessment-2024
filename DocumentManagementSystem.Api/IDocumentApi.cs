using DocumentManagementSystem.Model;
using System;

namespace DocumentManagementSystem.Api
{
    /// <summary>
    /// Document API interface.
    /// Don't change the code below !!!
    /// </summary>
    public interface IDocumentApi
    {
        bool
            VerifyDocument(Document document);
    }
}
