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

    Public Class UserRoleB
        Inherits UserRole
        Public Shared f_roleVector As BasicArrayList

        Shared Sub New()
            UserRoleB.f_roleVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal aBasicUserRole As BasicUserRole, ByVal aUserFactoryInterface As UserFactoryInterface)
            MyBase.New(aBasicUserRole, aUserFactoryInterface)
        
        UserRoleB.f_roleVector.add(Me)
        End Sub
    

        Public Shared Overloads Function getRole(ByVal role As String) As UserRole
        UserRoleFactory.getInstance()
        If Not (StringValidationUtil.getInstance().isEmpty(role)) Then
            Dim roleVector As BasicArrayList = UserRoleB.getAll()
            Dim size As Integer = roleVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim userRole_ As UserRole = CType(roleVector.[get](index), UserRole)
                If JString.compareTo(role, JR.toString(userRole_)) = 0 Then
                    Return userRole_
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Throw JR.toThrow(New JException("Unable to get role - Unknown Role = " & JR.str(role)))
        End Function
    

        Public Shared Overloads Function getAll() As BasicArrayList
        UserRoleFactory.getInstance()
        Return UserRoleB.f_roleVector
        End Function
    End Class

End Namespace

