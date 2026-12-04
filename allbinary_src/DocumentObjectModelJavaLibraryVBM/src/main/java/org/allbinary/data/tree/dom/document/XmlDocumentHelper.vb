' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class XmlDocumentHelper
        Public f_logUtil As LogUtil
        Public f_INDENT_NUMBER As String
        Public f_indent As Integer
        Public f_ignoreDeclaration As Boolean
        Public Shared f_instance As XmlDocumentHelper

        Shared Sub New()
            XmlDocumentHelper.f_instance = New XmlDocumentHelper()
        End Sub

        Private Sub jfields_XmlDocumentHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_INDENT_NUMBER = "indent-number"
        End Sub
    

        Public Shared Overloads Function getInstance() As XmlDocumentHelper
        Return XmlDocumentHelper.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_XmlDocumentHelper()
        Me.init(4, True)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal indent As Integer, ByVal ignoreDeclaration As Boolean)
        Me.f_indent = indent
        Me.f_ignoreDeclaration = ignoreDeclaration
        End Sub
    

        Public Overloads Function createTransformer(ByVal indent As Integer, ByVal ignoreDeclaration As Boolean) As Transformer
        Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
        Dim transformerFactory As TransformerFactory = TransformerFactory.newInstance()
        transformerFactory.setAttribute(Me.f_INDENT_NUMBER, indent)
        Dim transformer As Transformer = transformerFactory.newTransformer()
        transformer.setOutputProperty(OutputKeys.f_ENCODING, CharacterSetData.getInstance().f_UTF_8)
        transformer.setOutputProperty(OutputKeys.f_OMIT_XML_DECLARATION, If(ignoreDeclaration, booleanFactory_.f_YES, booleanFactory_.f_NO))
        transformer.setOutputProperty(OutputKeys.f_INDENT, booleanFactory_.f_YES)
        Return transformer
        End Function
    

        Public Overridable Overloads Function createTransformer() As Transformer
        Dim currentIndent As Integer = 0
        Dim currentIgnoreDeclaration As Boolean = False
        If True Then
            currentIndent = Me.f_indent
            currentIgnoreDeclaration = Me.f_ignoreDeclaration
        End If
        Return Me.createTransformer(currentIndent, currentIgnoreDeclaration)
        End Function
    

        Public Overridable Overloads Function format(ByVal xmlString As String) As String
        Return Me.formatWithTransformer(xmlString, Me.createTransformer())
        End Function
    

        Public Overridable Overloads Function formatWithTransformer(ByVal xmlString As String, ByVal transformer As Transformer) As String
        Dim src As InputSource = New InputSource(New StringReader(xmlString))
        Dim document_ As Document = DocumentBuilderFactory.newInstance().newDocumentBuilder().parse(src)
        Dim out As Writer = New StringWriter()
        transformer.transform(New DOMSource(document_), New StreamResult(out))
        Return JR.toString(out)
        End Function
    

        Public Shared Overloads Function toString(ByVal document_ As Document) As String
        Try
            Dim domSource As DOMSource = New DOMSource(document_)
            Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim streamResult As StreamResult = New StreamResult(byteArrayOutputStream_)
            Dim copyTransformerFactory As TransformerFactory = TransformerFactory.newInstance()
            Dim copyTransformer As Transformer = copyTransformerFactory.newTransformer()
            copyTransformer.transform(domSource, streamResult)
            Return JR.toString(byteArrayOutputStream_)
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
    End Class

End Namespace

