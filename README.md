# NUnit tests for Document Management System - Document API

## Introduction
You are participating in a project for one of the clients that creates a system for automating the flow of electronic documents in the company. The server-side (backend) application provides an API for the front-end application. The backend is created in C# .NET 6.  You are responsible for creating unit tests for the implemented API. The API implementation should realize business requirements described below. The project uses NUnit for unit tests.

## Problem Statement
### Business requirements for API
`IDocumentApi` interface contains `VerifyDocument` function. 
As a parameter it takes a `Document` structure containing information about the added document:
|Parameter|Description|Is required|
|-|-|-|
|DocumentName | Document name (maximum 250 characters). Must contain at least one non-blank character. | yes |
|DocumentData | File content as byte[]. File can be empty. Must be at least empty array | yes |
|MD5| Valid MD5 sum as Base64 for data passed to DocumentData | yes |
|DocumentGuid| Valid, any, frontend generated GUID  | yes |
|ExternalReference| Additional reference from the system sending the document | no |

The function should throw an `IncorrectDataException` exception if data into `Document` are incorrect. If the document is correct, the function should return `true`.
**Important:** The instance of `IDocumentApi` should be taken using `DocumentManagementSystem.Api.Impl.DependencyResolver`

## Your task

Your task is:
1. To write own NUnit tests in the `DocumentManagementSystem.UnitTests.DocumentApiTests` class that check the correctness of the interface implementation as accurately as possible. 
	The tests should cover the business requirements. 
	In case of any irregularities, the `VerifyDocument` method should throw an `IncorrectDataException` exception.
2. Complete the implementation of the `VerifyDocumentPerformanceTest` test (into `DocumentApiPerformanceTest.cs`) using only the appropriate NUnit capabilities:
	a. The test should check (3 times) that the `VerifyDocumentPerformanceTest` function verifies documents in less than 5 seconds.
	b. The function for testing should use the documents defined in the `VerifyDocumentTestData` class in the `TestedDocuments` property.
	c. Before calling each `VerifyDocumentPerformanceTest`, the`StartLog` method should be called. 
	d. After executing each `VerifyDocumentPerformanceTest`, the` StopLog` method should be called.
		
**Important:** The solution must pass all the tests you have implemented in `DocumentManagementSystem.UnitTests`. 
Your solution should also try to pass all tests from the `DocumentManagementSystem.Tests`. 
 
## Hints
1. Check the `TODO` comments.
