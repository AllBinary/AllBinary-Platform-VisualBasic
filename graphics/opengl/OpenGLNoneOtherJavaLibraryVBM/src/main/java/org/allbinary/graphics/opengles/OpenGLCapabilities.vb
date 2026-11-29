' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class OpenGLCapabilities
        Public f_CUSTOM_GL_SURFACE_VIEW As Boolean
        Public f_VERSION_1_0 As String
        Public f_VERSION_1_1 As String
        Public f_VERSION_2_0 As String
        Public f_VERSION_3_0 As String
        Public f_VERSION_3_1 As String
        Public f_VERSION_3_2 As String
        Public f_VERSION_HIGHER_THAN_EXISTS As String
        Public f_glVersion As String
        Public f_shaderVersion As Integer
        Public f_glInstanceVersion As String
        Public f_maxTextureSize As Integer
        Public Shared f_instance As OpenGLCapabilities

        Shared Sub New()
            OpenGLCapabilities.f_instance = New OpenGLCapabilities()
        End Sub

        Private Sub jfields_OpenGLCapabilities()
            Me.f_CUSTOM_GL_SURFACE_VIEW = True
            Me.f_VERSION_1_0 = "1.0"
            Me.f_VERSION_1_1 = "1.1"
            Me.f_VERSION_2_0 = "2.0"
            Me.f_VERSION_3_0 = "3.0"
            Me.f_VERSION_3_1 = "3.1"
            Me.f_VERSION_3_2 = "3.2"
            Me.f_VERSION_HIGHER_THAN_EXISTS = "999.999"
            Me.f_glVersion = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_shaderVersion = 0
            Me.f_glInstanceVersion = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_maxTextureSize = 64
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLCapabilities
        Return OpenGLCapabilities.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OpenGLCapabilities()
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Sub initCapabilities(ByVal gl As Object)
        End Sub
    

        Public Overridable Overloads Function isGlExtensionDrawTexture() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getGlVersion() As String
        Return Me.f_glVersion
        End Function
    

        Public Overridable Overloads Function isVertexBufferObjectSupport() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isTextureSizeValid(ByVal widthAndHeight As Integer) As Boolean
        Return True
        End Function
    End Class

End Namespace

