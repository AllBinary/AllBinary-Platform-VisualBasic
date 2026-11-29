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
        Inherits TableTag
        Public f_role As String
        Public f_enable As String
    

        Public Sub New()
        Me.setTagHelperFactory(New UserHelperFactory())
        Me.setTagRequestHelperFactory(New UserHelperFactory())
        End Sub
    

        Public Overridable Overloads Sub setRole(ByVal value As String)
        Me.f_role = value
        Me.getPropertiesHashMap().put(UserRoleData.f_NAME, Me.f_role)
        End Sub
    

        Public Overridable Overloads Sub setEnable(ByVal value As String)
        Me.f_enable = value
        Me.getPropertiesHashMap().put(EntryData.getInstance().f_ENABLE, Me.f_enable)
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.isEnabled() Then
                Return MyBase.doStartTag()
            End If
            Return UserTag.f_SKIP_BODY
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

