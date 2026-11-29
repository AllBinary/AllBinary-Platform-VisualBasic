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

    Public Class CreateUserFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap) As UserInterface
        If hashMap IsNot Nothing Then
            Dim roleString As String = CType(hashMap.[get](JString.toString(UserRoleData.f_NAME)), String)
            If Not (StringValidationUtil.getInstance().isEmpty(roleString)) Then
                Dim role As UserRole = UserRoleB.getRole(roleString)
                Return role.getUserFactory().getInstance(hashMap)
            Else
                Throw JR.toThrow(New JException("No Role Specified"))
            End If
        Else
            Throw JR.toThrow(New JException("Null HashMap"))
        End If
        End Function
    End Class

End Namespace

