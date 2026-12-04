' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class OpenGLESImageDraw
        Public Shared f_instance As OpenGLESImageDraw

        Shared Sub New()
            OpenGLESImageDraw.f_instance = New OpenGLESImageDraw()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESImageDraw
        Return OpenGLESImageDraw.f_instance
        End Function
    

        Public Overridable Overloads Sub drawRegion(ByVal gl_ As GL10, ByVal viewHeight As Integer, ByVal x_src As Single, ByVal y_src As Single, ByVal width As Single, ByVal height As Single, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overridable Overloads Sub draw(ByVal gl_ As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    End Class

End Namespace

