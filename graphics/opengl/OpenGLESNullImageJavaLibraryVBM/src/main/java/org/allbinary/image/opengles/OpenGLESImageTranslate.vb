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

    Public Class OpenGLESImageTranslate
        Public Shared f_instance As OpenGLESImageTranslate

        Shared Sub New()
            OpenGLESImageTranslate.f_instance = New OpenGLESImageTranslate()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESImageTranslate
        Return OpenGLESImageTranslate.f_instance
        End Function
    

        Public Overridable Overloads Sub translate(ByVal gl_ As GL10, ByVal openGLESImage_ As OpenGLESImage, ByVal x As Single, ByVal y As Single)
        openGLESImage_.f_imageProcessor.translate(gl_, x, y)
        End Sub
    

        Public Overridable Overloads Sub translate2(ByVal gl_ As GL10, ByVal openGLESImage_ As OpenGLESImage)
        End Sub
    End Class

End Namespace

