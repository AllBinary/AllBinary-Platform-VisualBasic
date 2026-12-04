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
        Public f_commonStrings As CommonStrings
        Public f_textureFactory As PlatformTextureBaseFactory
        Public f_openGLBitmap As PlatformBitmapBase
        Public f_openGLESImageProperties As OpenGLESImageProperties
        Public f_imageProcessor As OpenGLESImageProcessor
        Public f_openGLESImageTranslate As OpenGLESImageTranslate
        Public Shared f_NULL_OPENGL_IMAGE As OpenGLESImage
        Public Shared f_texture2dList As BasicArrayList
        Public Const f_TYPE As Integer = 4

        Shared Sub New()
            OpenGLESImage.f_NULL_OPENGL_IMAGE = New OpenGLESImage(NullImage.f_NULL_IMAGE, PlatformBitmapBaseFactory.f_NULL_PLATFORM_BITMAP_BASE_FACTORY, PlatformTextureBaseFactory.f_NULL_PLATFORM_TEXTURE_BASE_FACTORY)
            OpenGLESImage.f_texture2dList = New BasicArrayListD()
        End Sub

        Private Sub jfields_OpenGLESImage()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_openGLESImageProperties = New OpenGLESImageProperties()
            Me.f_imageProcessor = OpenGLESImageProcessor.getInstance()
            Me.f_openGLESImageTranslate = OpenGLESImageTranslate.getInstance()
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory)
            Me.jfields_OpenGLESImage()
        Me.f_openGLBitmap = bitmapFactory.createBitmap(image_)
        Me.f_textureFactory = textureFactory
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal gl_ As GL)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function initTexture(ByVal gl_ As GL10) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub drawRegion(ByVal gl_ As GL10, ByVal viewHeight As Integer, ByVal x_src As Single, ByVal y_src As Single, ByVal width As Single, ByVal height As Single, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overridable Overloads Sub draw(ByVal gl_ As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overloads Overrides Function [getType]() As Integer
        Return OpenGLESImage.f_TYPE
        End Function

        Private Sub jimpl_OpenGLSurfaceChangedInterface_set_1(ByVal jp0 As GL) Implements OpenGLSurfaceChangedInterface.[set]
            Me.[set](jp0)
        End Sub
    End Class

End Namespace

