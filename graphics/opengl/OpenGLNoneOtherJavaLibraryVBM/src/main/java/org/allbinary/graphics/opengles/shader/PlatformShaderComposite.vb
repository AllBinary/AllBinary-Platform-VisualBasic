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

    Public Class PlatformShaderComposite
        Inherits ShaderComposite
    

        Public Sub New(ByVal requiresOpenGLVersion As String, ByVal shaderArray As Shader(), ByVal compositeShaderUpdater_ As CompositeShaderUpdater, ByVal shaderInitializer_ As ShaderInitializer, ByVal modelViewProjection_ As ModelViewProjection, ByVal colorOpenGLProcessor As OpenGLProcessor, ByVal vertexOpenGLProcessor As OpenGLProcessor)
            MyBase.New(requiresOpenGLVersion, shaderArray, compositeShaderUpdater_, shaderInitializer_, modelViewProjection_, colorOpenGLProcessor, vertexOpenGLProcessor, NullOpenGLProcessorFactory.getInstance())
        
        End Sub
    End Class

End Namespace

