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

    Public Class EmailsNotUsed
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_emailInfoVector As BasicArrayList

        Private Sub jfields_EmailsNotUsed()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_EmailsNotUsed()
        Me.f_emailInfoVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "toXmlNode")
            End If
            Dim node_ As Node = document_.createElement(EmailData.f_NAME)
            Dim size As Integer = Me.f_emailInfoVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim email_ As Email = CType(Me.f_emailInfoVector.[get](index), Email)
                Dim emailNode As Node = email_.toXmlNode(document_)
                If emailNode IsNot Nothing Then
                    node_.appendChild(emailNode)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, "toXmlNode()")
            End If
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toXmlNode()", e)
            End If
            Dim [error] As String = "Error Processing Order.  Please contact us if error persists.<p/>"
            Return BasicErrorNodeUtil.[get](document_, [error])
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

