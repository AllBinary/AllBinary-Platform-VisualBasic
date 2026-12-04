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

    Public Class OpenGLImageUtilBase

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function paint(ByVal alphaBitmap As OpenGLBitmap, ByVal originalBitmap As OpenGLBitmap, ByVal index As Integer) As OpenGLBitmap
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function paint(ByVal colorBitmap As OpenGLBitmap, ByVal originalBitmap As OpenGLBitmap, ByVal alpha As Integer, ByVal basicColor_ As BasicColor) As OpenGLBitmap
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function createImage(ByVal name As String) As OpenGLBitmap
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function createImageFromInputStream(ByVal inputStream_ As InputStream) As OpenGLBitmap
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

