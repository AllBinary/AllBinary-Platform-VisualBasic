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

    Public Class AbEmail
        Implements EmailInterface
        Public f_email As Email
    

        Public Sub New(ByVal server As String, ByVal from As String, ByVal [to] As String, ByVal subject As String, ByVal textBody As String, ByVal htmlAttachment As String, ByVal contentBase As String)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
            Me.f_email = New Email(from, [to], subject, server, textBody, htmlAttachment, contentBase, True)
        Else
            Me.f_email = New Email(from, [to], subject, server, textBody, htmlAttachment, contentBase)
        End If
        End Sub
    

        Public Overridable Overloads Function getMimeMessage() As MimeMessage
        Return Me.f_email.getMimeMessage()
        End Function
    

        Public Overridable Overloads Function getDebugInfo() As String
        Return Me.f_email.getDebugInfo()
        End Function
    

        Public Overridable Overloads Function log() As String
        Return Me.f_email.log()
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Return Me.f_email.toHashMap()
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Return Me.f_email.toXmlNode(document_)
        End Function
    

        Public Overridable Overloads Function getEmail() As Email
        Return CType(Me.f_email, Email)
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Me.f_email.toXmlDoc()
        End Function

        Private Function jimpl_EmailInterface_getDebugInfo_1() As String Implements EmailInterface.getDebugInfo
            Return Me.getDebugInfo()
        End Function

        Private Function jimpl_EmailInterface_getMimeMessage_2() As MimeMessage Implements EmailInterface.getMimeMessage
            Return Me.getMimeMessage()
        End Function

        Private Function jimpl_EmailInterface_log_3() As String Implements EmailInterface.log
            Return Me.log()
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function
    End Class

End Namespace

