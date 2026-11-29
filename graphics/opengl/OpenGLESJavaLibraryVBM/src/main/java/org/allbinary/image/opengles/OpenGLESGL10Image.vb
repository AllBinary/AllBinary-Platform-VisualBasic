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

    Public Class OpenGLESGL10Image
        Inherits OpenGLESImage
        Public f_textureVertexFloatBuffer As FloatBuffer
        Public f_realOpenGLESImageDraw As OpenGLESImageDraw
        Public f_openGLESImageDraw As OpenGLESImageDraw

        Private Sub jfields_OpenGLESGL10Image()
            Me.f_textureVertexFloatBuffer = ByteBuffer.allocateDirect((4 * 4) * 2).order(ByteOrder.nativeOrder()).asFloatBuffer()
            Me.f_realOpenGLESImageDraw = New OpenGLESGL10Image_jAnon1(Me)
            Me.f_openGLESImageDraw = OpenGLESImageDraw.getInstance()
        End Sub
    

        Public Sub New(ByVal image As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory)
            MyBase.New(image, bitmapFactory, textureFactory)
            Me.jfields_OpenGLESGL10Image()
        
        Me.initVertices()
        End Sub
    

        Public Overridable Overloads Sub initVertices()
        Me.f_textureVertexFloatBuffer.put(0.0F)
        Me.f_textureVertexFloatBuffer.put(1.0F)
        Me.f_textureVertexFloatBuffer.put(1.0F)
        Me.f_textureVertexFloatBuffer.put(1.0F)
        Me.f_textureVertexFloatBuffer.put(0.0F)
        Me.f_textureVertexFloatBuffer.put(0.0F)
        Me.f_textureVertexFloatBuffer.put(1.0F)
        Me.f_textureVertexFloatBuffer.put(0.0F)
        Me.f_textureVertexFloatBuffer.rewind()
        End Sub
    

        Public Overloads Overrides Sub [set](ByVal gl As GL)
        Dim gl10 As GL10 = CType(gl, GL10)
        If MyBase.initTexture(gl10) Then
            Me.f_textureFactory.load(gl10, GL10.JStatic.f_GL_TEXTURE_2D, 0, Me, 0, True)
            gl10.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
            Me.f_openGLESImageDraw = Me.f_realOpenGLESImageDraw
            OpenGLLogUtil.getInstance().logError(gl10, Me)
        End If
        End Sub
    

        Public Overloads Overrides Sub drawRegion(ByVal gl As GL10, ByVal viewHeight As Integer, ByVal x_src As Single, ByVal y_src As Single, ByVal width As Single, ByVal height As Single, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_openGLESImageDraw.drawRegion(gl, viewHeight, x_src, y_src, width, height, x, y, z)
        End Sub
    

        Public Overloads Overrides Sub draw(ByVal gl As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_openGLESImageDraw.draw(gl, x, y, z)
        End Sub
    End Class

    Public Class OpenGLESGL10Image_jAnon1
        Inherits OpenGLESImageDraw
        Public jouter As OpenGLESGL10Image
        Public f_glUtil As GLUtil
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_textureVertexFloatBuffer As FloatBuffer
        Public f_regionTextureRectangleFloatArray As Single()
        Public f_regionTextureVertexFloatBuffer As FloatBuffer
        Public f_regionRectangleFloatArray As Single()
        Public f_regionRectangleVertexFloatBuffer As FloatBuffer
        Public f_openGLESImageProperties As OpenGLESImageProperties

        Public Sub New(ByVal jouter As OpenGLESGL10Image)
            MyBase.New()
            Me.jouter = jouter
            Me.f_glUtil = GLUtil.getInstance()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_textureVertexFloatBuffer = Me.jouter.f_textureVertexFloatBuffer
            Me.f_regionTextureRectangleFloatArray = New Single((8) - 1) {}
            Me.f_regionTextureVertexFloatBuffer = ByteBuffer.allocateDirect((4 * 4) * 2).order(ByteOrder.nativeOrder()).asFloatBuffer()
            Me.f_regionRectangleFloatArray = New Single() {0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F}
            Me.f_regionRectangleVertexFloatBuffer = ByteBuffer.allocateDirect((4 * 4) * 3).order(ByteOrder.nativeOrder()).asFloatBuffer()
            Me.f_openGLESImageProperties = Me.jouter.f_openGLESImageProperties
        End Sub

        Public Overloads Overrides Sub drawRegion(ByVal gl As GL10, ByVal viewHeight As Integer, ByVal x_src As Single, ByVal y_src As Single, ByVal width As Single, ByVal height As Single, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
            Dim imageWidth As Integer = Me.jouter.getWidth()
            Dim imageHeight As Integer = Me.jouter.getHeight()
            Me.f_regionRectangleFloatArray(7) = CSng(viewHeight)
            Me.f_regionRectangleFloatArray(1) = Me.f_regionRectangleFloatArray(7) - height
            Me.f_regionRectangleFloatArray(3) = width
            Me.f_regionRectangleFloatArray(4) = Me.f_regionRectangleFloatArray(1)
            Me.f_regionRectangleFloatArray(9) = Me.f_regionRectangleFloatArray(3)
            Me.f_regionRectangleFloatArray(10) = Me.f_regionRectangleFloatArray(7)
            Me.f_regionTextureRectangleFloatArray(0) = x_src \ imageWidth
            Me.f_regionTextureRectangleFloatArray(1) = (y_src + height) \ imageHeight
            Me.f_regionTextureRectangleFloatArray(2) = (x_src + width) \ imageWidth
            Me.f_regionTextureRectangleFloatArray(3) = Me.f_regionTextureRectangleFloatArray(1)
            Me.f_regionTextureRectangleFloatArray(4) = Me.f_regionTextureRectangleFloatArray(0)
            Me.f_regionTextureRectangleFloatArray(5) = y_src \ imageHeight
            Me.f_regionTextureRectangleFloatArray(6) = Me.f_regionTextureRectangleFloatArray(2)
            Me.f_regionTextureRectangleFloatArray(7) = Me.f_regionTextureRectangleFloatArray(5)
            Dim u_center As Single = (Me.f_regionTextureRectangleFloatArray(0) + Me.f_regionTextureRectangleFloatArray(2)) / 2.0F
            Dim v_center As Single = (Me.f_regionTextureRectangleFloatArray(5) + Me.f_regionTextureRectangleFloatArray(1)) / 2.0F
            Me.f_glUtil.rotateUVs(Me.f_regionTextureRectangleFloatArray, CSng(-(Me.f_openGLESImageProperties.f_angle)), u_center, v_center)
            gl.glPushMatrix()
            Dim imageProcessor As OpenGLESImageProcessor = Me.jouter.f_imageProcessor
            Me.jouter.f_openGLESImageTranslate.translate(gl, Me.jouter, CSng(x), CSng(-(y)))
            imageProcessor.scale(gl, Me.f_openGLESImageProperties.f_scaleX, Me.f_openGLESImageProperties.f_scaleY)
            imageProcessor.colorMask(gl, Me.f_openGLESImageProperties.f_redf, Me.f_openGLESImageProperties.f_greenf, Me.f_openGLESImageProperties.f_bluef, Me.f_openGLESImageProperties.f_alphaf)
            Me.jouter.f_openGLESImageTranslate.translate2(gl, Me.jouter)
            Me.f_regionRectangleVertexFloatBuffer.put(Me.f_regionRectangleFloatArray)
            Me.f_glUtil.position(Me.f_regionRectangleVertexFloatBuffer, 0)
            gl.glVertexPointer(3, GL10.JStatic.f_GL_FLOAT, 0, Me.f_regionRectangleVertexFloatBuffer)
            gl.glEnableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
            gl.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
            gl.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
            gl.glEnableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
            Me.f_regionTextureVertexFloatBuffer.put(Me.f_regionTextureRectangleFloatArray)
            Me.f_glUtil.position(Me.f_regionTextureVertexFloatBuffer, 0)
            gl.glTexCoordPointer(2, GL10.JStatic.f_GL_FLOAT, 0, Me.f_regionTextureVertexFloatBuffer)
            gl.glDrawArrays(GL10.JStatic.f_GL_TRIANGLE_STRIP, 0, 4)
            gl.glDisableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
            gl.glDisableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
            gl.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
            gl.glPopMatrix()
        End Sub

        Public Overloads Overrides Sub draw(ByVal gl As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
            Dim width As Integer = Me.jouter.getWidth()
            Dim height As Integer = Me.jouter.getHeight()
            Me.f_regionRectangleFloatArray(7) = CSng(Me.f_displayInfoSingleton.getLastHeight())
            Me.f_regionRectangleFloatArray(1) = Me.f_regionRectangleFloatArray(7) - height
            Me.f_regionRectangleFloatArray(3) = CSng(width)
            Me.f_regionRectangleFloatArray(4) = Me.f_regionRectangleFloatArray(1)
            Me.f_regionRectangleFloatArray(9) = Me.f_regionRectangleFloatArray(3)
            Me.f_regionRectangleFloatArray(10) = Me.f_regionRectangleFloatArray(7)
            Me.f_regionTextureRectangleFloatArray(0) = 0.0F
            Me.f_regionTextureRectangleFloatArray(1) = 1.0F
            Me.f_regionTextureRectangleFloatArray(2) = 1.0F
            Me.f_regionTextureRectangleFloatArray(3) = 1.0F
            Me.f_regionTextureRectangleFloatArray(4) = 0.0F
            Me.f_regionTextureRectangleFloatArray(5) = 0.0F
            Me.f_regionTextureRectangleFloatArray(6) = 1.0F
            Me.f_regionTextureRectangleFloatArray(7) = 0.0F
            gl.glPushMatrix()
            Me.jouter.f_openGLESImageTranslate.translate(gl, Me.jouter, CSng(x), CSng(-(y)))
            Dim imageProcessor As OpenGLESImageProcessor = Me.jouter.f_imageProcessor
            imageProcessor.scale(gl, Me.f_openGLESImageProperties.f_scaleX, Me.f_openGLESImageProperties.f_scaleY)
            imageProcessor.colorMask(gl, Me.f_openGLESImageProperties.f_redf, Me.f_openGLESImageProperties.f_greenf, Me.f_openGLESImageProperties.f_bluef, Me.f_openGLESImageProperties.f_alphaf)
            Me.jouter.f_openGLESImageTranslate.translate2(gl, Me.jouter)
            Me.f_regionRectangleVertexFloatBuffer.put(Me.f_regionRectangleFloatArray)
            Me.f_glUtil.position(Me.f_regionRectangleVertexFloatBuffer, 0)
            gl.glVertexPointer(3, GL10.JStatic.f_GL_FLOAT, 0, Me.f_regionRectangleVertexFloatBuffer)
            gl.glEnableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
            gl.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
            gl.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
            gl.glEnableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
            Me.f_glUtil.rotateUVs(Me.f_regionTextureRectangleFloatArray, CSng(-(Me.f_openGLESImageProperties.f_angle)), 0.5F, 0.5F)
            Me.f_glUtil.position(Me.f_textureVertexFloatBuffer, 0)
            Me.f_textureVertexFloatBuffer.put(Me.f_regionTextureRectangleFloatArray)
            Me.f_glUtil.position(Me.f_textureVertexFloatBuffer, 0)
            gl.glTexCoordPointer(2, GL10.JStatic.f_GL_FLOAT, 0, Me.f_textureVertexFloatBuffer)
            gl.glDrawArrays(GL10.JStatic.f_GL_TRIANGLE_STRIP, 0, 4)
            gl.glDisableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
            gl.glDisableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
            gl.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
            gl.glPopMatrix()
        End Sub
    End Class

End Namespace

