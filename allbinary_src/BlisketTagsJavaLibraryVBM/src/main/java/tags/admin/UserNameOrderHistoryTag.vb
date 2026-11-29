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

    Public Class UserNameOrderHistoryTag
        Inherits StoreValidationTransformTag
        Public f_status As String
    

        Public Sub New()
            MyBase.New()
        
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal value As String)
        Me.f_status = value
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            Me.setName("Range Order History View")
            Me.setObjectFile("views.admin.orderhistory.UserNameOrderHistoryView")
            If Me.getCommand() IsNot Nothing Then
                If JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEW) = 0 Then
                Else
                    Throw JR.toThrow(New JException("No Such View Command: " & JR.str(Me.getCommand())))
                End If
                Return MyBase.doStartTag()
            End If
            Throw JR.toThrow(New JException("Command Null"))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return UserNameOrderHistoryTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

