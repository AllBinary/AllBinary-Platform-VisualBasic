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

    Public Class OpenGLImageCache
        Inherits ImageCache
        Public f_imageCache As ImageCache
        Public f_preResourceImageUtil As PreResourceImageUtil
        Public f_gl As GL10
        Public f_lock As SynchObject
        Public f_list As BasicArrayList
        Public f_renderer As AllBinaryRendererBase3

        Private Sub jfields_OpenGLImageCache()
            Me.f_imageCache = ImageCacheFactory.getInstance()
            Me.f_preResourceImageUtil = PreResourceImageUtil.getInstance()
            Me.f_gl = NullGL10.f_NULL_GL10
            Me.f_lock = New SynchObject()
            Me.f_list = New BasicArrayListD()
            Me.f_renderer = New AllBinaryRendererBase3()
        End Sub
    

        Public Sub New()
            Me.jfields_OpenGLImageCache()
        End Sub
    

        Public Overloads Overrides Sub addListener(ByVal renderer As Object)
        Me.f_renderer = CType(renderer, AllBinaryRendererBase3)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gl_ As GL10)
        Me.f_gl = gl_
        If True Then
            If True Then
            Dim index As Integer = Me.f_list.size() - 1
            Do While index >= 0
                Dim openGLESImage_ As OpenGLESImage = (CType(Me.f_list.f_objectArray(index), OpenGLESImage))
                If Not JR.same(openGLESImage_, OpenGLESImage.f_NULL_OPENGL_IMAGE) Then
                    openGLESImage_.[set](gl_)
                End If
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overloads Overrides Function createImage(ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Dim textureSize As Integer = width
        If height > width Then
            textureSize = height
        End If
        Do While (textureSize Mod 4) <> 0
            textureSize += 1
        jcontinue2:
        Loop
        jbreak2:
        width = textureSize
        height = textureSize
        Dim image2 As Image = Me.f_imageCache.[get](caller, width, height)
        Dim image_ As Image = Me.f_preResourceImageUtil.encapsulate(image2)
        If True Then
            If Not JR.same(image_, NullImage.f_NULL_IMAGE) Then
                Me.f_list.add(image_)
            End If
        End If
        Return image_
        End Function
    

        Public Overloads Overrides Function createImageFromInputStream(ByVal key As Object, ByVal inputStream_ As InputStream) As Image
        Dim cachedImage As Image = Me.f_imageCache.getWithKey(key)
        Dim image_ As Image = Me.f_preResourceImageUtil.encapsulate(cachedImage)
        If True Then
            If Not JR.same(image_, NullImage.f_NULL_IMAGE) Then
                Me.f_list.add(image_)
            End If
        End If
        Return image_
        End Function
    

        Public Overridable Overloads Function getGlP() As GL10
        Return Me.f_gl
        End Function
    

        Public Overloads Overrides Sub init(ByVal image_ As Image)
        Try
            If True Then
                If Me.f_list.contains(image_) Then
                    Throw JR.toThrow(New JRuntimeException())
                End If
                Me.f_list.add(image_)
            End If
            Me.f_renderer.add(image_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

