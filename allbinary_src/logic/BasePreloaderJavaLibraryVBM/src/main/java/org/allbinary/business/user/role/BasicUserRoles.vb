' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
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

    Public Class BasicUserRoles
        Public f_roleVector As BasicArrayList
        Public Shared f_instance As BasicUserRoles

        Shared Sub New()
            BasicUserRoles.f_instance = New BasicUserRoles()
        End Sub

        Public Sub New()
            Me.jfields_BasicUserRoles()
        End Sub

        Private Sub jfields_BasicUserRoles()
            Me.f_roleVector = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicUserRoles
        Return BasicUserRoles.f_instance
        End Function
    

        Public Overridable Overloads Function getRole(ByVal role As String) As BasicUserRole
        Dim roleVector As BasicArrayList = Me.getAll()
        Dim size As Integer = roleVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userRole As BasicUserRole = CType(roleVector.[get](index), BasicUserRole)
            If JString.compareTo(role, JR.toString(userRole)) = 0 Then
                Return userRole
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException("Unable to get role - Unknown Role"))
        End Function
    

        Public Overridable Overloads Function getAll() As BasicArrayList
        Return Me.f_roleVector
        End Function
    End Class

End Namespace

