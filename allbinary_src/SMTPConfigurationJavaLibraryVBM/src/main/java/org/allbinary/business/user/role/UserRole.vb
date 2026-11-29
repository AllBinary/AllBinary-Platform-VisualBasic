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

    Public Class UserRole
        Implements Serializable
        Public f_basicUserRole As BasicUserRole
        Public f_userFactoryInterface As UserFactoryInterface
    

        Public Sub New(ByVal aBasicUserRole As BasicUserRole, ByVal aUserFactoryInterface As UserFactoryInterface)
        Me.f_basicUserRole = aBasicUserRole
        Me.f_userFactoryInterface = aUserFactoryInterface
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(Me.f_basicUserRole)
        End Function
    

        Public Overridable Overloads Function getBasicUserRole() As BasicUserRole
        Return Me.f_basicUserRole
        End Function
    

        Public Overridable Overloads Function getUserFactory() As UserFactoryInterface
        Return Me.f_userFactoryInterface
        End Function
    

        Public Overridable Overloads Function getSessionTimeout() As Long
        Return Me.f_basicUserRole.getSessionTimeout()
        End Function
    

        Public Overridable Overloads Function getSessionInactivityTimeout() As Long
        Return Me.f_basicUserRole.getSessionInactivityTimeout()
        End Function
    End Class

End Namespace

