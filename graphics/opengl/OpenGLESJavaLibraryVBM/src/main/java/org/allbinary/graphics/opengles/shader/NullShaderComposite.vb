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

    Public Class NullShaderComposite
        Inherits ShaderComposite
        Public Shared f_instance As NullShaderComposite

        Shared Sub New()
            NullShaderComposite.f_instance = New NullShaderComposite_jAnon1(OpenGLCapabilities.getInstance().f_VERSION_2_0, New Shader() {New Shader(), New Shader()}, CompositeShaderUpdater.getInstance(), ShaderInitializer.getInstance(), ModelViewProjection.getInstance(), NullOpenGLProcessorFactory.getInstance(), NullOpenGLProcessorFactory.getInstance(), NullOpenGLProcessorFactory.getInstance())
        End Sub
    

        Public Shared Overloads Function getInstance() As ShaderComposite
        Return NullShaderComposite.f_instance
        End Function
    

        Public Sub New(ByVal requiresOpenGLVersion As String, ByVal shaderArray As Shader(), ByVal compositeShaderUpdater_ As CompositeShaderUpdater, ByVal shaderInitializer_ As ShaderInitializer, ByVal modelViewProjection_ As ModelViewProjection, ByVal colorOpenGLProcessor As OpenGLProcessor, ByVal vertexOpenGLProcessor As OpenGLProcessor, ByVal disableProgramShaderOpenGLProcessor As OpenGLProcessor)
            MyBase.New(requiresOpenGLVersion, shaderArray, compositeShaderUpdater_, shaderInitializer_, modelViewProjection_, colorOpenGLProcessor, vertexOpenGLProcessor, disableProgramShaderOpenGLProcessor)
        
        Me.f_useProgramShaderOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
        End Sub
    End Class

    Public Class NullShaderComposite_jAnon1
        Inherits NullShaderComposite

        Public Sub New(ByVal ja1 As String, ByVal ja2 As Shader(), ByVal ja3 As CompositeShaderUpdater, ByVal ja4 As ShaderInitializer, ByVal ja5 As ModelViewProjection, ByVal ja6 As OpenGLProcessor, ByVal ja7 As OpenGLProcessor, ByVal ja8 As OpenGLProcessor)
            MyBase.New(ja1, ja2, ja3, ja4, ja5, ja6, ja7, ja8)
        End Sub

        Public Overloads Overrides Sub init(ByVal gl_ As GL10)
        End Sub
    End Class

End Namespace

