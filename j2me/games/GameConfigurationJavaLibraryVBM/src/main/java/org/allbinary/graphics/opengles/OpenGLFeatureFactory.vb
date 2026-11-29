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

    Public Class OpenGLFeatureFactory
        Public f_OPENGL_OPTIONS As OpenGLFeature
        Public f_OPENGL As OpenGLFeature
        Public f_OPENGL_SURFACE_VIEW As OpenGLFeature
        Public f_OPENGL_2D As OpenGLFeature
        Public f_OPENGL_3D As OpenGLFeature
        Public f_OPENGL_2D_AND_3D As OpenGLFeature
        Public f_OPENGL_AUTO_SELECT As OpenGLFeature
        Public f_OPENGL_MINIMUM As OpenGLFeature
        Public f_OPENGL_AS_GAME_THREAD As OpenGLFeature
        Public f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS As OpenGLFeature
        Public f_IMAGE_COLOR_DEPTH_4444 As OpenGLFeature
        Public f_IMAGE_COLOR_DEPTH_8888 As OpenGLFeature
        Public f_IMAGE_COLOR_DEPTH_565 As OpenGLFeature
        Public f_OPENGL_COLOR_DEPTH_4444 As OpenGLFeature
        Public f_OPENGL_COLOR_DEPTH_8888 As OpenGLFeature
        Public f_OPENGL_COLOR_DEPTH_565 As OpenGLFeature
        Public f_OPENGL_DRAW_TEXTURE As OpenGLFeature
        Public f_OPENGL_VERTEX_BUFFER_OBJECT As OpenGLFeature
        Public f_OPENGL_SIMPLE_OBJECT3D_PROCESSOR As OpenGLFeature
        Public f_OPENGL_COMPLEX_OBJECT3D_PROCESSOR As OpenGLFeature
        Public f_OPENGL_SIMPLE_TEXTURE_PROCESSOR As OpenGLFeature
        Public f_OPENGL_COMPLEX_TEXTURE_PROCESSOR As OpenGLFeature
        Public Shared f_instance As OpenGLFeatureFactory

        Shared Sub New()
            OpenGLFeatureFactory.f_instance = New OpenGLFeatureFactory()
        End Sub

        Private Sub jfields_OpenGLFeatureFactory()
            Me.f_OPENGL_OPTIONS = New OpenGLFeature("OpenGL Options")
            Me.f_OPENGL = New OpenGLFeature("OpenGL")
            Me.f_OPENGL_SURFACE_VIEW = New OpenGLFeature("GLSurfaceView")
            Me.f_OPENGL_2D = New OpenGLFeature("OpenGL 2D")
            Me.f_OPENGL_3D = New OpenGLFeature("OpenGL 3D")
            Me.f_OPENGL_2D_AND_3D = New OpenGLFeature("OpenGL 2D/3D")
            Me.f_OPENGL_AUTO_SELECT = New OpenGLFeature("Auto Select")
            Me.f_OPENGL_MINIMUM = New OpenGLFeature("Minimum")
            Me.f_OPENGL_AS_GAME_THREAD = New OpenGLFeature("As game thread")
            Me.f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS = New OpenGLFeature("As different threads")
            Me.f_IMAGE_COLOR_DEPTH_4444 = New OpenGLFeature("4444")
            Me.f_IMAGE_COLOR_DEPTH_8888 = New OpenGLFeature("8888")
            Me.f_IMAGE_COLOR_DEPTH_565 = New OpenGLFeature("565")
            Me.f_OPENGL_COLOR_DEPTH_4444 = New OpenGLFeature("4444")
            Me.f_OPENGL_COLOR_DEPTH_8888 = New OpenGLFeature("8888")
            Me.f_OPENGL_COLOR_DEPTH_565 = New OpenGLFeature("565")
            Me.f_OPENGL_DRAW_TEXTURE = New OpenGLFeature("GL_OES_draw_texture")
            Me.f_OPENGL_VERTEX_BUFFER_OBJECT = New OpenGLFeature("vertex_buffer_object")
            Me.f_OPENGL_SIMPLE_OBJECT3D_PROCESSOR = New OpenGLFeature("Simple Object3d Processor")
            Me.f_OPENGL_COMPLEX_OBJECT3D_PROCESSOR = New OpenGLFeature("Complex Object3d Processor")
            Me.f_OPENGL_SIMPLE_TEXTURE_PROCESSOR = New OpenGLFeature("Simple Texture Processor")
            Me.f_OPENGL_COMPLEX_TEXTURE_PROCESSOR = New OpenGLFeature("Complex Texture Processor")
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLFeatureFactory
        Return OpenGLFeatureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OpenGLFeatureFactory()
        End Sub
    End Class

End Namespace

