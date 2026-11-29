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

    Public Class TransformDocument
        Implements TransformDocumentInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_baseNode As Node
        Public f_document As Document

        Private Sub jfields_TransformDocument()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TransformDocument()
        Try
            Me.f_document = DomDocumentHelper.create()
            Dim allbinaryNode As Node = Me.f_document.createElement("allbinary")
            Me.f_baseNode = allbinaryNode
            Me.f_document.appendChild(Me.f_baseNode)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.putF(Me.log(), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getBaseNode() As Node
        Return Me.f_baseNode
        End Function
    

        Public Overridable Overloads Function getDoc() As Document
        Return Me.f_document
        End Function
    

        Public Overridable Overloads Function log() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If Me.f_baseNode IsNot Nothing Then
            stringBuffer.append("BaseNode: ")
            stringBuffer.append(Me.f_baseNode.getNodeName())
        Else
            stringBuffer.append("Log-Error: BaseNode is Null")
        End If
        stringBuffer.append(("" & ChrW(10) & "Document: "))
        stringBuffer.append(XmlDocumentHelper.toString(Me.f_document))
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_TransformDocumentInterface_getBaseNode_1() As Node Implements TransformDocumentInterface.getBaseNode
            Return Me.getBaseNode()
        End Function

        Private Function jimpl_TransformDocumentInterface_getDoc_2() As Document Implements TransformDocumentInterface.getDoc
            Return Me.getDoc()
        End Function
    End Class

End Namespace

