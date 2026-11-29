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

    Public Class UsersTag
        Inherits StoreValidationTransformTag
        Public f_role As String
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setRole(ByVal value As String)
        Me.f_role = value
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            Me.setName("Generic Users View")
            Me.setObjectFile("views.generic.user.UsersValidationView")
            If Me.getCommand() IsNot Nothing Then
                Me.getPropertiesHashMap().put(UserRoleData.f_NAME, Me.f_role)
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
            Return UsersTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

