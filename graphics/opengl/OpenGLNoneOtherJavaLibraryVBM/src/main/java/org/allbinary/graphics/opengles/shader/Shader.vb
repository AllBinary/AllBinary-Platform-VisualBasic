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

    Public Class Shader
        Public f_shaderName As String
        Public f_shaderStringList As BasicArrayList
        Public f_shaderAsString As String
        Public f_shaderHandle As Integer

        Public Sub New()
            Me.jfields_Shader()
        End Sub

        Private Sub jfields_Shader()
            Me.f_shaderName = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_shaderStringList = BasicArrayListUtil.getInstance().getImmutableInstance()
            Me.f_shaderAsString = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    End Class

End Namespace

