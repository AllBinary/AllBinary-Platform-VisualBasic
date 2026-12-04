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

    Public Class MyFontProcessor
        Public Shared f_instance As MyFontProcessor

        Shared Sub New()
            MyFontProcessor.f_instance = New MyFontProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function defaultCharWidth(ByVal font_ As Font) As Integer
        Return font_.charWidth("C"c)
        End Function
    

        Public Shared Overloads Function defaultStringWidth(ByVal font_ As Font, ByVal size As Integer) As Integer
        Return MyFontProcessor.defaultCharWidth(font_) * size
        End Function
    

        Public Shared Overloads Function getInstance() As MyFontProcessor
        Return MyFontProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal graphics_ As Graphics)
        End Sub
    End Class

End Namespace

