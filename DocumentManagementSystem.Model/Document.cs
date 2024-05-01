using System;

namespace DocumentManagementSystem.Model
{
    /// <summary>
    /// Document.
    /// Don't change the code below !!!
    /// </summary>
    public class Document
    {
        public string DocumentName { get; set; }
        public byte[] DocumentData { get; set; }
        public string MD5 { get; set; }
        public string DocumentGuid { get; set; }
        public string ExternalReference { get; set; }
    }
}
