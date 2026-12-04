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

    Public Class ShaderUpdater
        Public f_commonStrings As CommonStrings
        Public f_rendererStrings As RendererStrings
        Public Shared f_instance As ShaderUpdater

        Shared Sub New()
            ShaderUpdater.f_instance = New ShaderUpdater()
        End Sub

        Public Sub New()
            Me.jfields_ShaderUpdater()
        End Sub

        Private Sub jfields_ShaderUpdater()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_rendererStrings = RendererStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ShaderUpdater
        Return ShaderUpdater.f_instance
        End Function
    

        Public Overridable Overloads Sub onSurfaceCreated(ByVal gl_ As GL10, ByVal eglConfig_ As EGLConfig)
        End Sub
    End Class

End Namespace

