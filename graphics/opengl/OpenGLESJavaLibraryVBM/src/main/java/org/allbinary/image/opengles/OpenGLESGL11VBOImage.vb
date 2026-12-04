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

    Public Class OpenGLESGL11VBOImage
        Inherits OpenGLESImage
        Public f_glUtil As GLUtil
        Public f_textureVertexFloatBuffer As FloatBuffer
        Public f_regionRectangleFloatArray As Single()
        Public f_regionRectangleVertexFloatBuffer As FloatBuffer
        Public f_regionTextureRectangleFloatArray As Single()
        Public f_regionTextureVertexFloatBuffer As FloatBuffer

        Private Sub jfields_OpenGLESGL11VBOImage()
            Me.f_glUtil = GLUtil.getInstance()
            Me.f_textureVertexFloatBuffer = ByteBuffer.allocateDirect((4 * 4) * 2).order(ByteOrder.nativeOrder()).asFloatBuffer()
            Me.f_regionRectangleFloatArray = New Single() {0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F, 0.0F}
            Me.f_regionRectangleVertexFloatBuffer = ByteBuffer.allocateDirect((4 * 4) * 3).order(ByteOrder.nativeOrder()).asFloatBuffer()
            Me.f_regionTextureRectangleFloatArray = New Single((8) - 1) {}
            Me.f_regionTextureVertexFloatBuffer = ByteBuffer.allocateDirect((4 * 4) * 2).order(ByteOrder.nativeOrder()).asFloatBuffer()
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory)
            MyBase.New(image_, bitmapFactory, textureFactory)
            Me.jfields_OpenGLESGL11VBOImage()
        
        Me.initVertices()
        Me.f_regionRectangleVertexFloatBuffer.put(FloatBuffer.wrap(Me.f_regionRectangleFloatArray))
        Me.f_regionTextureVertexFloatBuffer.put(FloatBuffer.wrap(Me.f_regionTextureRectangleFloatArray))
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
    

        Public Overloads Overrides Sub [set](ByVal gl_ As GL)
        Dim gl10_ As GL10 = CType(gl_, GL10)
        If MyBase.initTexture(gl10_) Then
            Me.f_textureFactory.load(gl10_, GL10.JStatic.f_GL_TEXTURE_2D, 0, Me, 0, True)
            gl10_.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
            OpenGLLogUtil.getInstance().logError(gl10_, Me)
        End If
        End Sub
    

        Public Overloads Overrides Sub drawRegion(ByVal gl_ As GL10, ByVal viewHeight As Integer, ByVal x_src As Single, ByVal y_src As Single, ByVal width As Single, ByVal height As Single, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_regionRectangleFloatArray(0) = x
        Me.f_regionRectangleFloatArray(7) = viewHeight - y
        Me.f_regionRectangleFloatArray(1) = Me.f_regionRectangleFloatArray(7) - height
        Me.f_regionRectangleFloatArray(3) = x + width
        Me.f_regionRectangleFloatArray(4) = Me.f_regionRectangleFloatArray(1)
        Me.f_regionRectangleFloatArray(6) = x
        Me.f_regionRectangleFloatArray(9) = Me.f_regionRectangleFloatArray(3)
        Me.f_regionRectangleFloatArray(10) = Me.f_regionRectangleFloatArray(7)
        Me.f_regionTextureRectangleFloatArray(0) = x_src / Me.getWidth()
        Me.f_regionTextureRectangleFloatArray(1) = (y_src + height) / Me.getHeight()
        Me.f_regionTextureRectangleFloatArray(2) = (x_src + width) / Me.getWidth()
        Me.f_regionTextureRectangleFloatArray(3) = Me.f_regionTextureRectangleFloatArray(1)
        Me.f_regionTextureRectangleFloatArray(4) = Me.f_regionTextureRectangleFloatArray(0)
        Me.f_regionTextureRectangleFloatArray(5) = y_src / Me.getHeight()
        Me.f_regionTextureRectangleFloatArray(6) = Me.f_regionTextureRectangleFloatArray(2)
        Me.f_regionTextureRectangleFloatArray(7) = Me.f_regionTextureRectangleFloatArray(5)
        Me.f_glUtil.position(Me.f_regionRectangleVertexFloatBuffer, 0)
        gl_.glVertexPointer(3, GL10.JStatic.f_GL_FLOAT, 0, Me.f_regionRectangleVertexFloatBuffer)
        gl_.glEnableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
        gl_.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
        gl_.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
        gl_.glEnableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
        Me.f_glUtil.position(Me.f_regionTextureVertexFloatBuffer, 0)
        gl_.glTexCoordPointer(2, GL10.JStatic.f_GL_FLOAT, 0, Me.f_regionTextureVertexFloatBuffer)
        gl_.glDrawArrays(GL10.JStatic.f_GL_TRIANGLE_STRIP, 0, 4)
        gl_.glDisableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
        gl_.glDisableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
        gl_.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
        End Sub
    

        Public Overloads Overrides Sub draw(ByVal gl_ As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_regionRectangleFloatArray(0) = x
        Me.f_regionRectangleFloatArray(7) = CSng((DisplayInfoSingleton.getInstance().getLastHeight() - y))
        Me.f_regionRectangleFloatArray(1) = Me.f_regionRectangleFloatArray(7) - Me.getHeight()
        Me.f_regionRectangleFloatArray(3) = CSng((x + Me.getWidth()))
        Me.f_regionRectangleFloatArray(4) = Me.f_regionRectangleFloatArray(1)
        Me.f_regionRectangleFloatArray(6) = x
        Me.f_regionRectangleFloatArray(9) = Me.f_regionRectangleFloatArray(3)
        Me.f_regionRectangleFloatArray(10) = Me.f_regionRectangleFloatArray(7)
        Me.f_glUtil.position(Me.f_regionRectangleVertexFloatBuffer, 0)
        gl_.glVertexPointer(3, GL10.JStatic.f_GL_FLOAT, 0, Me.f_regionRectangleVertexFloatBuffer)
        gl_.glEnableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
        gl_.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
        gl_.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
        gl_.glEnableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
        Me.f_glUtil.position(Me.f_textureVertexFloatBuffer, 0)
        gl_.glTexCoordPointer(2, GL10.JStatic.f_GL_FLOAT, 0, Me.f_textureVertexFloatBuffer)
        gl_.glDrawArrays(GL10.JStatic.f_GL_TRIANGLE_STRIP, 0, 4)
        gl_.glDisableClientState(GL10.JStatic.f_GL_VERTEX_ARRAY)
        gl_.glDisableClientState(GL10.JStatic.f_GL_TEXTURE_COORD_ARRAY)
        gl_.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
        End Sub
    End Class

End Namespace

