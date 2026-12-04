' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class DomDocumentHelper
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init()
        Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        JSystem.setProperty("jdk.xml.maxElementDepth", commonPhoneStrings_.f_ZERO)
        JSystem.setProperty("jdk.xml.xpathExprOpLimit", commonPhoneStrings_.f_ZERO)
        JSystem.setProperty("jdk.xml.xpathTotalOpLimit", commonPhoneStrings_.f_ZERO)
        Dim LIMIT As String = "500000"
        JSystem.setProperty("jdk.xml.maxGeneralEntitySizeLimit", LIMIT)
        JSystem.setProperty("jdk.xml.totalEntitySizeLimit", LIMIT)
        End Sub
    

        Public Shared Overloads Function create() As Document
        Try
            Dim factory As DocumentBuilderFactory = DocumentBuilderFactory.newInstance()
            Dim builder As DocumentBuilder = factory.newDocumentBuilder()
            Dim document_ As Document = builder.newDocument()
            Return document_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function create(ByVal inputStream_ As InputStream) As Document
        Try
            Dim factory As DocumentBuilderFactory = DocumentBuilderFactory.newInstance()
            Dim builder As DocumentBuilder = factory.newDocumentBuilder()
            Dim document_ As Document = builder.parse(inputStream_)
            Return document_
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function create(ByVal xmlString As String) As Document
        Try
            Dim factory As DocumentBuilderFactory = DocumentBuilderFactory.newInstance()
            Dim builder As DocumentBuilder = factory.newDocumentBuilder()
            Dim document_ As Document = builder.parse(New StringBufferInputStream(xmlString))
            Return document_
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

