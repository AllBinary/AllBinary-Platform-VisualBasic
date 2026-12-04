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

    Public Class OpenGLESDeviceImageTranslate
        Inherits OpenGLESImageTranslate
        Public f_translateX As Single
        Public f_translateY As Single
        Public f_translateX2 As Single
        Public f_translateY2 As Single

        Public Sub New()
            Me.jfields_OpenGLESDeviceImageTranslate()
        End Sub

        Private Sub jfields_OpenGLESDeviceImageTranslate()
            Me.f_translateX = 0.0F
            Me.f_translateY = 0.0F
            Me.f_translateX2 = 0.0F
            Me.f_translateY2 = 0.0F
        End Sub
    

        Public Overloads Overrides Sub translate(ByVal gl_ As GL10, ByVal openGLESImage_ As OpenGLESImage, ByVal x As Single, ByVal y As Single)
        openGLESImage_.f_imageProcessor.translate(gl_, Me.f_translateX + (openGLESImage_.f_openGLESImageProperties.f_scaleX * x), Me.f_translateY + (openGLESImage_.f_openGLESImageProperties.f_scaleY * y))
        End Sub
    

        Public Overloads Overrides Sub translate2(ByVal gl_ As GL10, ByVal openGLESImage_ As OpenGLESImage)
        openGLESImage_.f_imageProcessor.translate(gl_, Me.f_translateX2, Me.f_translateY2)
        End Sub
    End Class

End Namespace

