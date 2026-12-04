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

    Public Class XslHelper
        Public Shared f_instance As XslHelper

        Shared Sub New()
            XslHelper.f_instance = New XslHelper()
        End Sub
    

        Public Shared Overloads Function getInstance() As XslHelper
        Return XslHelper.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function translate(ByVal xsltStreamSource As StreamSource, ByVal xmlStreamSource As StreamSource, ByVal streamResult As StreamResult) As OutputStream
        Try
            Dim transformerFactory As TransformerFactory = TransformerFactory.newInstance()
            Dim transformer As Transformer = transformerFactory.newTransformer(xsltStreamSource)
            transformer.transform(xmlStreamSource, streamResult)
            Return streamResult.getOutputStream()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function translate(ByVal resolver As URIResolver, ByVal xsltStreamSource As StreamSource, ByVal xmlStreamSource As StreamSource, ByVal streamResult As StreamResult) As OutputStream
        Try
            Dim tFactory As TransformerFactory = TransformerFactory.newInstance()
            tFactory.setURIResolver(resolver)
            Dim transformer As Transformer = tFactory.newTransformer(xsltStreamSource)
            transformer.transform(xmlStreamSource, streamResult)
            Return streamResult.getOutputStream()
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
    

        Public Overridable Overloads Function translateTemplate(ByVal templates As Templates, ByVal xmlStreamSource As StreamSource) As String
        Try
            Dim outputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim streamResult As StreamResult = New StreamResult(outputStream_)
            templates.newTransformer().transform(xmlStreamSource, streamResult)
            Return JR.toString(streamResult.getOutputStream())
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
    

        Public Overridable Overloads Function translate(ByVal xsltStreamSource As StreamSource, ByVal xmlDocument As Document) As String
        Try
            Dim outputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Return JR.toString(Me.translate(xsltStreamSource, New StreamSource(New StringBufferInputStream(XmlDocumentHelper.toString(xmlDocument))), New StreamResult(outputStream_)))
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function translate(ByVal xsltStreamSource As StreamSource, ByVal xmlStreamSource As StreamSource) As String
        Try
            Dim outputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Return JR.toString(Me.translate(xsltStreamSource, xmlStreamSource, New StreamResult(outputStream_)))
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function translate(ByVal resolver As URIResolver, ByVal xsltStreamSource As StreamSource, ByVal xmlStreamSource As StreamSource) As String
        Try
            Dim outputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Return JR.toString(Me.translate(resolver, xsltStreamSource, xmlStreamSource, New StreamResult(outputStream_)))
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub export(ByVal outputFile As File, ByVal xsltFilePath As String, ByVal xmlDocument As Document)
        Try
            outputFile.createNewFile()
            Me.translate(New StreamSource(xsltFilePath), New StreamSource(New StringBufferInputStream(XmlDocumentHelper.toString(xmlDocument))), New StreamResult(outputFile))
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

