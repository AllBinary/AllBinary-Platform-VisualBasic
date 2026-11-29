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

    Public Class AppRendererShaderUpdaterFactory
        Inherits ShaderUpdater
        Public f_NULL_SHADER_COMPOSITE_ARRAY As ShaderComposite()
        Public f_shaderCompositeArray As ShaderComposite()
        Public f_shaderOpenGLProcessorArray As ShaderOpenGLProcessor()
        Public Shared f_instanceC As AppRendererShaderUpdaterFactory

        Shared Sub New()
            AppRendererShaderUpdaterFactory.f_instanceC = New AppRendererShaderUpdaterFactory()
        End Sub

        Public Sub New()
            Me.jfields_AppRendererShaderUpdaterFactory()
        End Sub

        Private Sub jfields_AppRendererShaderUpdaterFactory()
            Me.f_NULL_SHADER_COMPOSITE_ARRAY = New ShaderComposite((0) - 1) {}
            Me.f_shaderCompositeArray = Me.f_NULL_SHADER_COMPOSITE_ARRAY
            Me.f_shaderOpenGLProcessorArray = New ShaderOpenGLProcessor((0) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As AppRendererShaderUpdaterFactory
        Return AppRendererShaderUpdaterFactory.f_instanceC
        End Function
    

        Public Overridable Overloads Function getTestShaders() As ShaderOpenGLProcessor()
        Return Me.f_shaderOpenGLProcessorArray
        End Function
    

        Public Overridable Overloads Sub setShaderComposite(ByVal object3d As Object)
        End Sub
    End Class

End Namespace

