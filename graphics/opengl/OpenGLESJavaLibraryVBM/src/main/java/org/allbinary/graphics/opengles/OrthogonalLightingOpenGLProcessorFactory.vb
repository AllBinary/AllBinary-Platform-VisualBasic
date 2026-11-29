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

    Public Class OrthogonalLightingOpenGLProcessorFactory
        Public f_sceneLightingOrthogonalModeOpenGLProcessor As OpenGLProcessor
        Public f_sceneLightsOrthogonalModeOpenGLProcessor As OpenGLProcessor
        Public Shared f_instance As OrthogonalLightingOpenGLProcessorFactory

        Shared Sub New()
            OrthogonalLightingOpenGLProcessorFactory.f_instance = New OrthogonalLightingOpenGLProcessorFactory()
        End Sub

        Public Sub New()
            Me.jfields_OrthogonalLightingOpenGLProcessorFactory()
        End Sub

        Private Sub jfields_OrthogonalLightingOpenGLProcessorFactory()
            Me.f_sceneLightingOrthogonalModeOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_sceneLightsOrthogonalModeOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As OrthogonalLightingOpenGLProcessorFactory
        Return OrthogonalLightingOpenGLProcessorFactory.f_instance
        End Function
    End Class

End Namespace

