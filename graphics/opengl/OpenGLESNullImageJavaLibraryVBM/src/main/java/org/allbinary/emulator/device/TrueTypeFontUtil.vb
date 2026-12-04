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

    Public Class TrueTypeFontUtil
        Inherits TrueTypeFontUtilBase
        Public f_fontImage As OpenGLESImage
        Public Shared f_instance As TrueTypeFontUtil

        Shared Sub New()
            TrueTypeFontUtil.f_instance = New TrueTypeFontUtil()
        End Sub

        Private Sub jfields_TrueTypeFontUtil()
            Me.f_fontImage = OpenGLESImage.f_NULL_OPENGL_IMAGE
        End Sub
    

        Public Shared Overloads Function getInstance() As TrueTypeFontUtil
        Return TrueTypeFontUtil.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(1)
            Me.jfields_TrueTypeFontUtil()
        
        End Sub
    

        Public Overloads Overrides Function getAsTextureSize(ByVal textureSize As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overloads Overrides Function getCellSize(ByVal cellSize As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getFontBitmap(ByVal filename As String, ByVal fontSize As Integer, ByVal cellSize As Integer, ByVal basicColor_ As BasicColor) As Image
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub saveFontAtlasAsFile()
        End Sub
    

        Public Overridable Overloads Function getFontBitmapGL(ByVal gl_ As GL10, ByVal filename As String, ByVal cellSize As Integer, ByVal basicColor_ As BasicColor) As Image
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getFontWidths(ByVal filename As String, ByVal fontSize As Integer) As Integer()
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

