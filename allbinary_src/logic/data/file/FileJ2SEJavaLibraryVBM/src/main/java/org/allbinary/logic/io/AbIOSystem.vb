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

    Public Class AbIOSystem
        Public f_type As String
        Public Shared f_instance As AbIOSystem

        Shared Sub New()
            AbIOSystem.f_instance = New AbIOSystem()
        End Sub

        Public Sub New()
            Me.jfields_AbIOSystem()
        End Sub

        Private Sub jfields_AbIOSystem()
            Me.f_type = "java.io"
        End Sub
    

        Public Shared Overloads Function getInstance() As AbIOSystem
        Return AbIOSystem.f_instance
        End Function
    

        Public Overridable Overloads Function [getType]() As String
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Function isType(ByVal type As String) As Boolean
        If JString.compareTo(Me.f_type, type) = 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

