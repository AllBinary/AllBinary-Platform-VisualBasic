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

    Public Class CompositeShaderUpdater
        Inherits ShaderUpdater
        Public f_commonSeps As CommonSeps
        Public f_shaderStrings As ShaderStrings
        Public f_uniformBlockHandleArray As Integer()
        Public f_uniformBlockArray As String()
        Public f_uniformHandleArray As Integer()
        Public f_uniformArray As String()
        Public f_attributeHandleArray As Integer()
        Public f_attributeArray As String()
        Public Shared f_instanceC As CompositeShaderUpdater

        Shared Sub New()
            CompositeShaderUpdater.f_instanceC = New CompositeShaderUpdater(StringUtil.getInstance().getArrayInstance(), StringUtil.getInstance().getArrayInstance(), StringUtil.getInstance().getArrayInstance(), NullUtil.getInstance().f_NULL_INT_ARRAY)
        End Sub

        Private Sub jfields_CompositeShaderUpdater()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_shaderStrings = ShaderStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CompositeShaderUpdater
        Return CompositeShaderUpdater.f_instanceC
        End Function
    

        Public Sub New(ByVal uniformBlockArray As String(), ByVal uniformArray As String(), ByVal attributeArray As String(), ByVal attributeHandleArray As Integer())
            Me.jfields_CompositeShaderUpdater()
        Me.f_uniformBlockArray = uniformBlockArray
        Me.f_uniformBlockHandleArray = New Integer((Me.f_uniformBlockArray.Length) - 1) {}
        Me.f_uniformArray = uniformArray
        Me.f_uniformHandleArray = New Integer((Me.f_uniformArray.Length) - 1) {}
        Me.f_attributeArray = attributeArray
        Me.f_attributeHandleArray = attributeHandleArray
        End Sub
    

        Public Overridable Overloads Sub onSurfaceCreated(ByVal gl_ As GL10, ByVal eglConfig_ As EGLConfig, ByVal programHandle As Integer)
        End Sub
    

        Public Overridable Overloads Sub onSurfaceDestroyed(ByVal gl_ As GL10)
        End Sub
    End Class

End Namespace

