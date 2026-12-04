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

    Public Class ShaderComposite
        Public f_disableProgramShaderOpenGLProcessor As OpenGLProcessor
        Public f_requiresOpenGLVersion As String
        Public f_shaderArray As Shader()
        Public f_shaderInitializer As ShaderInitializer
        Public f_compositeShaderUpdater As CompositeShaderUpdater
        Public f_modelViewProjection As ModelViewProjection
        Public f_colorOpenGLProcessor As OpenGLProcessor
        Public f_vertexOpenGLProcessor As OpenGLProcessor
        Public f_useProgramShaderOpenGLProcessor As OpenGLProcessor
        Public f_shaderMatrixOpenGLProcessor As OpenGLProcessor
        Public f_colorEnableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_normalEnableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_vertexEnableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_textureEnableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_colorDisableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_normalDisableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_vertexDisableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_textureDisableVertexAttribArrayOpenGLProcessor As OpenGLProcessor
        Public f_uniformLightPositionOpenGLProcessor As OpenGLObject3dProcessor
        Public f_uniformLightColorOpenGLProcessor As OpenGLObject3dProcessor
        Public f_uniformCameraPositionOpenGLProcessor As OpenGLObject3dProcessor
        Public f_uniformTextureUnitOpenGLProcessor As OpenGLObject3dProcessor
        Public f_programHandle As Integer

        Private Sub jfields_ShaderComposite()
            Me.f_useProgramShaderOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_shaderMatrixOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_colorEnableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_normalEnableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_vertexEnableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_textureEnableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_colorDisableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_normalDisableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_vertexDisableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_textureDisableVertexAttribArrayOpenGLProcessor = NullOpenGLProcessorFactory.getInstance()
            Me.f_uniformLightPositionOpenGLProcessor = NullOpenGLTextureProcessor.getInstance()
            Me.f_uniformLightColorOpenGLProcessor = NullOpenGLTextureProcessor.getInstance()
            Me.f_uniformCameraPositionOpenGLProcessor = NullOpenGLTextureProcessor.getInstance()
            Me.f_uniformTextureUnitOpenGLProcessor = NullOpenGLTextureProcessor.getInstance()
        End Sub
    

        Public Sub New(ByVal requiresOpenGLVersion As String, ByVal shaderArray As Shader(), ByVal compositeShaderUpdater_ As CompositeShaderUpdater, ByVal shaderInitializer_ As ShaderInitializer, ByVal modelViewProjection_ As ModelViewProjection, ByVal colorOpenGLProcessor As OpenGLProcessor, ByVal vertexOpenGLProcessor As OpenGLProcessor, ByVal disableProgramShaderOpenGLProcessor As OpenGLProcessor)
            Me.jfields_ShaderComposite()
        Me.f_requiresOpenGLVersion = requiresOpenGLVersion
        Me.f_shaderArray = shaderArray
        Me.f_shaderInitializer = shaderInitializer_
        Me.f_compositeShaderUpdater = compositeShaderUpdater_
        Me.f_modelViewProjection = modelViewProjection_
        Me.f_colorOpenGLProcessor = colorOpenGLProcessor
        Me.f_vertexOpenGLProcessor = vertexOpenGLProcessor
        Me.f_disableProgramShaderOpenGLProcessor = disableProgramShaderOpenGLProcessor
        End Sub
    

        Public Overridable Overloads Sub init(ByVal gl_ As GL10)
        Me.f_programHandle = Me.f_shaderInitializer.init(gl_, Me.f_shaderArray, Me.f_compositeShaderUpdater.f_attributeArray)
        End Sub
    End Class

End Namespace

