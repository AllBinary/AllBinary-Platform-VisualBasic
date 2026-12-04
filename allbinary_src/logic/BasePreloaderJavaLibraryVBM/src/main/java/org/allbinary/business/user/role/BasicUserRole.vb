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

    Public Class BasicUserRole
        Implements Serializable
        Public f_m_int_RoleId As Integer
        Public f_role As String
        Public f_displayValue As String
        Public f_sessionTimeout As Long
        Public f_sessionInactivityTimeout As Long
    

        Public Sub New(ByVal aRole As String, ByVal a_int_RoleId As Integer, ByVal aSessionTimeout As Long, ByVal aSessionInactivityTimeout As Long)
            Me.New(aRole, aRole, a_int_RoleId, aSessionTimeout, aSessionInactivityTimeout)
        
        End Sub
    

        Public Sub New(ByVal aRole As String, ByVal aDisplayValue As String, ByVal a_int_RoleId As Integer, ByVal aSessionTimeout As Long, ByVal aSessionInactivityTimeout As Long)
        Me.f_m_int_RoleId = a_int_RoleId
        Me.f_role = aRole
        Me.f_displayValue = aDisplayValue
        Me.f_sessionTimeout = aSessionTimeout
        Me.f_sessionInactivityTimeout = aSessionInactivityTimeout
        BasicUserRoles.getInstance().f_roleVector.add(Me)
        End Sub
    

        Public Overloads Function getRoleId() As Integer
        Return Me.f_m_int_RoleId
        End Function
    

        Public Overridable Overloads Function getRole() As String
        Return Me.f_role
        End Function
    

        Public Overridable Overloads Function getSessionTimeout() As Long
        Return Me.f_sessionTimeout
        End Function
    

        Public Overridable Overloads Function getSessionInactivityTimeout() As Long
        Return Me.f_sessionInactivityTimeout
        End Function
    

        Public Overridable Overloads Function equals(ByVal basicUserRole_ As BasicUserRole) As Boolean
        If Me.getRoleId() = basicUserRole_.getRoleId() Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.getRole()
        End Function
    End Class

End Namespace

