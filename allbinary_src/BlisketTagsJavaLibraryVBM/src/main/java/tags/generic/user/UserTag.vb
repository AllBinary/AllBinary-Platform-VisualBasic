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

    Public Class UserTag
        Inherits StoreValidationTransformTag
        Public f_role As String
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setRole(ByVal value As String)
        Me.f_role = value
        Me.getPropertiesHashMap().put(UserRoleData.f_NAME, Me.f_role)
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.getCommand() IsNot Nothing Then
                If JString.compareTo(Me.getCommand(), JR.str(GLOBALS2.f_EDIT) & JR.str(GLOBALS2.f_EDIT)) = 0 Then
                    Me.setName("Edit Session Validation User View - i.e. User Profile Edit")
                    Me.setObjectFile("views.generic.user.EditValidationView")
                End If
                If JString.compareTo(Me.getCommand(), GLOBALS2.f_NEW) = 0 Then
                    Me.setName("New User View")
                    Me.setObjectFile("views.generic.user.NewUserView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_INSERT) = 0 Then
                    Me.setName("Add Validation User View")
                    Me.setObjectFile("views.generic.user.AddValidationUserView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEW) = 0 Then
                    Me.setName("Validation User View")
                    Me.setObjectFile("views.generic.user.ViewValidationUserView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_EDIT) = 0 Then
                    Me.setName("Validation User View")
                    Me.setObjectFile("views.generic.user.EditValidationUserView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_UPDATE) = 0 Then
                    Me.setName("Update Validation User View")
                    Me.setObjectFile("views.generic.user.UpdateValidationUserView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DELETE_u6) = 0 Then
                    Me.setName("Delete Validation User View")
                    Me.setObjectFile("views.generic.user.DeleteValidationUserView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_BACKUP) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_RESTORE) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DROP) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_CREATE) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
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
            Return UserTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

