' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class ShaderStrings
        Public f_NO_PROGRAM_HANDLE As String
        Public f_UNIFORM_BLOCK_HANDLE As String
        Public f_UNIFORM_HANDLE As String
        Public f_UNIFORM_ATTRIBUTE_HANDLE As String
        Public Shared f_instance As ShaderStrings

        Shared Sub New()
            ShaderStrings.f_instance = New ShaderStrings()
        End Sub

        Public Sub New()
            Me.jfields_ShaderStrings()
        End Sub

        Private Sub jfields_ShaderStrings()
            Me.f_NO_PROGRAM_HANDLE = "No program handle"
            Me.f_UNIFORM_BLOCK_HANDLE = "Uniform Block Handle: "
            Me.f_UNIFORM_HANDLE = "Uniform Handle: "
            Me.f_UNIFORM_ATTRIBUTE_HANDLE = "Uniform Attribute Handle: "
        End Sub
    

        Public Shared Overloads Function getInstance() As ShaderStrings
        Return ShaderStrings.f_instance
        End Function
    End Class

End Namespace

