
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace DocumentManagementSystem.Tests
{
    /// <summary>
    /// !!! WARNING 
    /// !!! Project structure test.
    /// !!! DON'T CHANGE IT! 
    /// !!! Changes may cause the solution to be rejected.
    /// </summary>
    public class StructureTest
    {
        [SetUp]
        public void Setup()
        {
        }

        /// <summary>
        /// !!! WARNING 
        /// !!! Project structure test.
        /// !!! DON'T CHANGE IT! 
        /// !!! Changes may cause the solution to be rejected.
        /// </summary>
        [Test]
        public void DocumentApiImpl_StructureTest()
        {
            Assembly assembly;
            Type type;
            Type methodReturnType;
            MethodInfo method;
            ParameterInfo parameter;
            int parametersCount;
            List<string> constructorParameterNameTypeDictionary;
            ConstructorInfo constructor;
            PropertyInfo property;
            Type propertyReturnType;
            assembly = Assembly.Load(Decode("RG9jdW1lbnRNYW5hZ2VtZW50U3lzdGVtLkFwaS5JbXBsLCBWZXJzaW9uPTEuMC4wLjAsIEN1bHR1cmU9bmV1dHJhbCwgUHVibGljS2V5VG9rZW49bnVsbA==") /*"DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null"*/ );
            Assert.IsNotNull(assembly, "Missing  DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("RGVwZW5kZW5jeVJlc29sdmVy") /*"DependencyResolver"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver is not public class");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver() does not exists");
            property = type.GetProperties().Union(type.GetProperties().Where(x => type.GetInterfaces().SelectMany(y => y.GetProperties().Select(s => s.Name)).Any(y => y == x.Name))).FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnRBcGlJbnN0YW5jZQ==") /*"DocumentApiInstance"*/ );
            Assert.IsNotNull(property, "property: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.IDocumentApi DocumentApiInstance does not exists");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50QXBpSW5zdGFuY2U=") /*"get_DocumentApiInstance"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() is not public");
            Assert.IsTrue(method.IsStatic, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() is not static");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("DocumentManagementSystem.Api.IDocumentApi", methodReturnType.FullName, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() return type has changed");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50QXBpSW5zdGFuY2U=") /*"get_DocumentApiInstance"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() is not public");
            Assert.IsTrue(method.IsStatic, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() is not static");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("DocumentManagementSystem.Api.IDocumentApi", methodReturnType.FullName, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.get_DocumentApiInstance() return type has changed");
            propertyReturnType = property.PropertyType;
            Assert.AreEqual("DocumentManagementSystem.Api.IDocumentApi", propertyReturnType.FullName, "property: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DependencyResolver.IDocumentApi DocumentApiInstance  type has changed");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnRBcGk=") /*"DocumentApi"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi is not public class");
            method = type.GetMethods().Where(m => !m.IsSpecialName && m.GetParameters().Length == 1).FirstOrDefault(x => x.Name == Decode("VmVyaWZ5RG9jdW1lbnQ=") /*"VerifyDocument"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi.VerifyDocument(Document document) does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi.VerifyDocument(Document document) is not public");
            Assert.IsTrue(method.IsVirtual, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi.VerifyDocument(Document document) is not virtual");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.Boolean", methodReturnType.FullName, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi.VerifyDocument(Document document) return type has changed");
            parametersCount = method.GetParameters().Length;
            Assert.AreEqual(1, parametersCount, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi.VerifyDocument(Document document) parameters count has changed");
            parameter = method.GetParameters().FirstOrDefault(x => x.Name == Decode("ZG9jdW1lbnQ=") /*"document"*/  && x.ParameterType.FullName == "DocumentManagementSystem.Model.Document");
            Assert.IsNotNull(parameter, "method: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi.VerifyDocument(Document document) parameter document does not exists or does not have type DocumentManagementSystem.Model.Document");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.Api.Impl, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.Impl.DocumentApi() does not exists");
        }


        /// <summary>
        /// !!! WARNING 
        /// !!! Project structure test.
        /// !!! DON'T CHANGE IT! 
        /// !!! Changes may cause the solution to be rejected.
        /// </summary>
        [Test]
        public void DocumentApi_StructureTest()
        {            
            Assembly assembly;
            Type type;
            Type methodReturnType;
            MethodInfo method;
            ParameterInfo parameter;
            int parametersCount;
            assembly = Assembly.Load(Decode("RG9jdW1lbnRNYW5hZ2VtZW50U3lzdGVtLkFwaSwgVmVyc2lvbj0xLjAuMC4wLCBDdWx0dXJlPW5ldXRyYWwsIFB1YmxpY0tleVRva2VuPW51bGw=") /*"DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null"*/ );
            Assert.IsNotNull(assembly, "Missing  DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null");

                type = assembly.GetTypes().FirstOrDefault(x=>x.Name == Decode("SURvY3VtZW50QXBp") /*"IDocumentApi"*/ );
                Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi");
                    Assert.IsTrue(type.IsAbstract, "assembly: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi is not abstract class");
                    Assert.IsTrue(type.IsInterface, "assembly: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi is not interface");
                    Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi is not public class");
                            method = type.GetMethods().Where(m => !m.IsSpecialName && m.GetParameters().Length == 1).FirstOrDefault(x=>x.Name == Decode("VmVyaWZ5RG9jdW1lbnQ=") /*"VerifyDocument"*/ );                            Assert.IsNotNull(method, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) does not exists");
                            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) is not public");
                            Assert.IsTrue(method.IsAbstract, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) is not abstract");
                            Assert.IsTrue(method.IsVirtual, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) is not virtual");
                            methodReturnType = method.ReturnType;
                            Assert.AreEqual("System.Boolean",methodReturnType.FullName, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) return type has changed");
                                parametersCount = method.GetParameters().Length;
                                Assert.AreEqual(1,parametersCount, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) parameters count has changed");
                                parameter = method.GetParameters().FirstOrDefault(x=>x.Name == Decode("ZG9jdW1lbnQ=") /*"document"*/  && x.ParameterType.FullName == "DocumentManagementSystem.Model.Document");
                                Assert.IsNotNull(parameter, "method: DocumentManagementSystem.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Api.IDocumentApi.VerifyDocument(Document document) parameter document does not exists or does not have type DocumentManagementSystem.Model.Document");
        }

        /// <summary>
        /// !!! WARNING 
        /// !!! Project structure test.
        /// !!! DON'T CHANGE IT! 
        /// !!! Changes may cause the solution to be rejected.
        /// </summary>
        [Test]
        public void DocumentModel_StructureTest()
        {
            Assembly assembly;
            Type type;
            Type methodReturnType;
            MethodInfo method;
            List<string> constructorParameterNameTypeDictionary;
            ConstructorInfo constructor;
            PropertyInfo property;
            Type propertyReturnType;
            assembly = Assembly.Load(Decode("RG9jdW1lbnRNYW5hZ2VtZW50U3lzdGVtLk1vZGVsLCBWZXJzaW9uPTEuMC4wLjAsIEN1bHR1cmU9bmV1dHJhbCwgUHVibGljS2V5VG9rZW49bnVsbA==") /*"DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null"*/ );
            Assert.IsNotNull(assembly, "Missing  DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnQ=") /*"Document"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document is not public class");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document() does not exists");
            property = type.GetProperties().Union(type.GetProperties().Where(x => type.GetInterfaces().SelectMany(y => y.GetProperties().Select(s => s.Name)).Any(y => y == x.Name))).FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnROYW1l") /*"DocumentName"*/ );
            Assert.IsNotNull(property, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String DocumentName does not exists");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50TmFtZQ==") /*"get_DocumentName"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentName() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentName() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentName() return type has changed");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50TmFtZQ==") /*"get_DocumentName"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentName() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentName() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentName() return type has changed");
            propertyReturnType = property.PropertyType;
            Assert.AreEqual("System.String", propertyReturnType.FullName, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String DocumentName  type has changed");
            property = type.GetProperties().Union(type.GetProperties().Where(x => type.GetInterfaces().SelectMany(y => y.GetProperties().Select(s => s.Name)).Any(y => y == x.Name))).FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnREYXRh") /*"DocumentData"*/ );
            Assert.IsNotNull(property, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.Byte[] DocumentData does not exists");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50RGF0YQ==") /*"get_DocumentData"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentData() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentData() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.Byte[]", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentData() return type has changed");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50RGF0YQ==") /*"get_DocumentData"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentData() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentData() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.Byte[]", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentData() return type has changed");
            propertyReturnType = property.PropertyType;
            Assert.AreEqual("System.Byte[]", propertyReturnType.FullName, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.Byte[] DocumentData  type has changed");
            property = type.GetProperties().Union(type.GetProperties().Where(x => type.GetInterfaces().SelectMany(y => y.GetProperties().Select(s => s.Name)).Any(y => y == x.Name))).FirstOrDefault(x => x.Name == Decode("TUQ1") /*"MD5"*/ );
            Assert.IsNotNull(property, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String MD5 does not exists");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X01ENQ==") /*"get_MD5"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_MD5() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_MD5() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_MD5() return type has changed");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X01ENQ==") /*"get_MD5"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_MD5() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_MD5() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_MD5() return type has changed");
            propertyReturnType = property.PropertyType;
            Assert.AreEqual("System.String", propertyReturnType.FullName, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String MD5  type has changed");
            property = type.GetProperties().Union(type.GetProperties().Where(x => type.GetInterfaces().SelectMany(y => y.GetProperties().Select(s => s.Name)).Any(y => y == x.Name))).FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnRHdWlk") /*"DocumentGuid"*/ );
            Assert.IsNotNull(property, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String DocumentGuid does not exists");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50R3VpZA==") /*"get_DocumentGuid"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentGuid() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentGuid() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentGuid() return type has changed");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0RvY3VtZW50R3VpZA==") /*"get_DocumentGuid"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentGuid() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentGuid() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_DocumentGuid() return type has changed");
            propertyReturnType = property.PropertyType;
            Assert.AreEqual("System.String", propertyReturnType.FullName, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String DocumentGuid  type has changed");
            property = type.GetProperties().Union(type.GetProperties().Where(x => type.GetInterfaces().SelectMany(y => y.GetProperties().Select(s => s.Name)).Any(y => y == x.Name))).FirstOrDefault(x => x.Name == Decode("RXh0ZXJuYWxSZWZlcmVuY2U=") /*"ExternalReference"*/ );
            Assert.IsNotNull(property, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String ExternalReference does not exists");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0V4dGVybmFsUmVmZXJlbmNl") /*"get_ExternalReference"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_ExternalReference() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_ExternalReference() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_ExternalReference() return type has changed");
            method = type.GetMethods().FirstOrDefault(x => x.Name == Decode("Z2V0X0V4dGVybmFsUmVmZXJlbmNl") /*"get_ExternalReference"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_ExternalReference() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_ExternalReference() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.String", methodReturnType.FullName, "method: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.get_ExternalReference() return type has changed");
            propertyReturnType = property.PropertyType;
            Assert.AreEqual("System.String", propertyReturnType.FullName, "property: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.Document.String ExternalReference  type has changed");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("SW5jb3JyZWN0RGF0YUV4Y2VwdGlvbg==") /*"IncorrectDataException"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.IncorrectDataException");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.IncorrectDataException is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.IncorrectDataException is not public class");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.Model, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.Model.IncorrectDataException() does not exists");
        }

        /// <summary>
        /// !!! WARNING 
        /// !!! Project structure test.
        /// !!! DON'T CHANGE IT! 
        /// !!! Changes may cause the solution to be rejected.
        /// </summary>
        [Test]
        public void DocumentUnitTests_StructureTest()
        {
            Assembly assembly;
            Type type;
            Type methodReturnType;
            MethodInfo method;
            int methodsCount;
            ParameterInfo parameter;
            int parametersCount;
            int constructorsCount;
            List<string> constructorParameterNameTypeDictionary;
            ConstructorInfo constructor;
            int fieldsCount;
            FieldInfo field;
            Type fieldReturnType;
            PropertyInfo property;
            int propertiesCount;
            Type propertyReturnType;
            assembly = Assembly.Load(Decode("RG9jdW1lbnRNYW5hZ2VtZW50U3lzdGVtLlVuaXRUZXN0cywgVmVyc2lvbj0xLjAuMC4wLCBDdWx0dXJlPW5ldXRyYWwsIFB1YmxpY0tleVRva2VuPW51bGw=") /*"DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null"*/ );
            Assert.IsNotNull(assembly, "Missing  DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnRBcGlQZXJmb3JtYW5jZVRlc3Q=") /*"DocumentApiPerformanceTest"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest is not public class");
            method = type.GetMethods().Where(m => !m.IsSpecialName && m.GetParameters().Length == 1).FirstOrDefault(x => x.Name == Decode("VmVyaWZ5RG9jdW1lbnRQZXJmb3JtYW5jZVRlc3Q=") /*"VerifyDocumentPerformanceTest"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.VerifyDocumentPerformanceTest(Document document) does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.VerifyDocumentPerformanceTest(Document document) is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.Void", methodReturnType.FullName, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.VerifyDocumentPerformanceTest(Document document) return type has changed");
            parametersCount = method.GetParameters().Length;
            Assert.AreEqual(1, parametersCount, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.VerifyDocumentPerformanceTest(Document document) parameters count has changed");
            parameter = method.GetParameters().FirstOrDefault(x => x.Name == Decode("ZG9jdW1lbnQ=") /*"document"*/  && x.ParameterType.FullName == "DocumentManagementSystem.Model.Document");
            Assert.IsNotNull(parameter, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.VerifyDocumentPerformanceTest(Document document) parameter document does not exists or does not have type DocumentManagementSystem.Model.Document");
            method = type.GetMethods().Where(m => !m.IsSpecialName && m.GetParameters().Length == 0).FirstOrDefault(x => x.Name == Decode("U3RhcnRMb2c=") /*"StartLog"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.StartLog() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.StartLog() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.Void", methodReturnType.FullName, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.StartLog() return type has changed");
            method = type.GetMethods().Where(m => !m.IsSpecialName && m.GetParameters().Length == 0).FirstOrDefault(x => x.Name == Decode("U3RvcExvZw==") /*"StopLog"*/ ); Assert.IsNotNull(method, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.StopLog() does not exists");
            Assert.IsTrue(method.IsPublic, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.StopLog() is not public");
            methodReturnType = method.ReturnType;
            Assert.AreEqual("System.Void", methodReturnType.FullName, "method: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest.StopLog() return type has changed");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiPerformanceTest() does not exists");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("RG9jdW1lbnRBcGlUZXN0cw==") /*"DocumentApiTests"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiTests");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiTests is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiTests is not public class");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.DocumentApiTests() does not exists");

            type = assembly.GetTypes().FirstOrDefault(x => x.Name == Decode("VmVyaWZ5RG9jdW1lbnRUZXN0RGF0YQ==") /*"VerifyDocumentTestData"*/ );
            Assert.IsNotNull(type, "Missing assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData");
            Assert.IsTrue(type.IsClass, "assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData is not class");
            Assert.IsTrue(type.IsPublic, "assembly: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData is not public class");
            constructorParameterNameTypeDictionary = new List<string>();
            constructor = type.GetConstructors().FirstOrDefault(x => x.GetParameters().Select(y => y.ParameterType.FullName).SequenceEqual(constructorParameterNameTypeDictionary));
            Assert.IsNotNull(constructor, "constructor: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData() does not exists");
            field = type.GetFields().FirstOrDefault(x => x.Name == Decode("VGVzdGVkRG9jdW1lbnRz") /*"TestedDocuments"*/ );
            Assert.IsNotNull(field, "field: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData.Document[] TestedDocuments does not exists");
            Assert.IsTrue(field.IsPublic, "field: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData.Document[] TestedDocuments is not public");
            Assert.IsTrue(field.IsStatic, "field: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData.Document[] TestedDocuments is not static");
            fieldReturnType = field.FieldType;
            Assert.AreEqual("DocumentManagementSystem.Model.Document[]", fieldReturnType.FullName, "field: DocumentManagementSystem.UnitTests, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null:DocumentManagementSystem.UnitTests.VerifyDocumentTestData.Document[] TestedDocuments  type has changed");


        }

        /// <summary>
        /// !!! WARNING 
        /// !!! Project structure test.
        /// !!! DON'T CHANGE IT! 
        /// !!! Changes may cause the solution to be rejected.
        /// </summary>
        private string Decode(string text)
        {
            return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(text));
        }
    }
}
