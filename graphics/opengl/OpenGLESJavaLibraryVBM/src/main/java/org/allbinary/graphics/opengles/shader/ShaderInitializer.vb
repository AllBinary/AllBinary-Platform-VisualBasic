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

    Public Class ShaderInitializer
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As ShaderInitializer

        Shared Sub New()
            ShaderInitializer.f_instance = New ShaderInitializer()
        End Sub

        Public Sub New()
            Me.jfields_ShaderInitializer()
        End Sub

        Private Sub jfields_ShaderInitializer()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ShaderInitializer
        Return ShaderInitializer.f_instance
        End Function
    

        Public Overridable Overloads Function init(ByVal gl_ As GL10, ByVal shader_ As Shader(), ByVal attributeArray As String()) As Integer
        Return -1
        End Function
    End Class

End Namespace

