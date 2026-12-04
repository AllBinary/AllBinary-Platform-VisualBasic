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

    Public Class OpenGLESImage
        Inherits Image
        Implements OpenGLSurfaceChangedInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_textureFactory As PlatformTextureBaseFactory
        Public f_openGLBitmap As PlatformBitmapBase
        Public f_imageProcessor As OpenGLESImageProcessor
        Public f_openGLESImageTranslate As OpenGLESImageTranslate
        Public f_openGLESImageProperties As OpenGLESImageProperties
        Public Shared f_NULL_OPENGL_IMAGE As OpenGLESImage
        Public Shared f_texture2dList As BasicArrayList
        Public Const f_TYPE As Integer = 4

        Shared Sub New()
            OpenGLESImage.f_NULL_OPENGL_IMAGE = New OpenGLESImage(NullImage.f_NULL_IMAGE, PlatformBitmapBaseFactory.f_NULL_PLATFORM_BITMAP_BASE_FACTORY, PlatformTextureBaseFactory.f_NULL_PLATFORM_TEXTURE_BASE_FACTORY)
            OpenGLESImage.f_texture2dList = New BasicArrayListD()
        End Sub

        Private Sub jfields_OpenGLESImage()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageProcessor = OpenGLESImageProcessor.getInstance()
            Me.f_openGLESImageTranslate = OpenGLESImageTranslate.getInstance()
            Me.f_openGLESImageProperties = New OpenGLESImageProperties()
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory)
            MyBase.New(image_.getName(), PostLoadImageProcessor.f_NULL_POST_LOAD_IMAGE_PROCESSOR)
            Me.jfields_OpenGLESImage()
        
        Me.f_openGLBitmap = bitmapFactory.createBitmap(image_)
        Me.f_textureFactory = textureFactory
        OpenGLImageCacheFactory.getInstance().init(Me)
        Me.f_platformImage = OpenGLESPostLoadPlatformImage.getInstance()
        End Sub
    

        Public Overloads Overrides Function getHeight() As Integer
        Return CInt((Me.f_openGLBitmap.getHeight() * Me.f_openGLESImageProperties.f_scaleY2))
        End Function
    

        Public Overloads Overrides Function getWidth() As Integer
        Return CInt((Me.f_openGLBitmap.getWidth() * Me.f_openGLESImageProperties.f_scaleX2))
        End Function
    

        Public Overridable Overloads Sub [set](ByVal gl_ As GL)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function initTexture(ByVal gl_ As GL10) As Boolean
        If Not (OpenGLESImage.f_texture2dList.contains(Me)) Then
            OpenGLESImage.f_texture2dList.add(Me)
            Dim textures As Integer() = New Integer((1) - 1) {}
            gl_.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
            If Me.f_openGLESImageProperties.f_textureID <> (-1) Then
                textures(0) = Me.f_openGLESImageProperties.f_textureID
                gl_.glDeleteTextures(1, textures, 0)
            End If
            gl_.glGenTextures(1, textures, 0)
            Me.f_openGLESImageProperties.f_textureID = textures(0)
            gl_.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
            gl_.glTexParameterf(GL10.JStatic.f_GL_TEXTURE_2D, GL10.JStatic.f_GL_TEXTURE_MIN_FILTER, GL10.JStatic.f_GL_NEAREST)
            gl_.glTexParameterf(GL10.JStatic.f_GL_TEXTURE_2D, GL10.JStatic.f_GL_TEXTURE_WRAP_S, GL10.JStatic.f_GL_CLAMP_TO_EDGE)
            gl_.glTexParameterf(GL10.JStatic.f_GL_TEXTURE_2D, GL10.JStatic.f_GL_TEXTURE_WRAP_T, GL10.JStatic.f_GL_CLAMP_TO_EDGE)
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub drawRegion(ByVal gl_ As GL10, ByVal viewHeight As Integer, ByVal x_src As Single, ByVal y_src As Single, ByVal width As Single, ByVal height As Single, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overridable Overloads Sub draw(ByVal gl_ As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overloads Overrides Function [getType]() As Integer
        Return OpenGLESImage.f_TYPE
        End Function
    

        Public Overrides Function ToString() As String
        Dim graphicsStrings_ As GraphicsStrings = GraphicsStrings.getInstance()
        Return JR.toString(New StringMaker().append(Me.getName()).append(MyBase.ToString()).append(graphicsStrings_.f_OPACITY).appendfloat(Me.f_openGLESImageProperties.f_alphaf))
        End Function

        Private Sub jimpl_OpenGLSurfaceChangedInterface_set_1(ByVal jp0 As GL) Implements OpenGLSurfaceChangedInterface.[set]
            Me.[set](jp0)
        End Sub
    End Class

End Namespace

