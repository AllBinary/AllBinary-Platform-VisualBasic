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

    Public Class AllBinaryRendererBase3
        Public f_list As BasicArrayList

        Public Sub New()
            Me.jfields_AllBinaryRendererBase3()
        End Sub

        Private Sub jfields_AllBinaryRendererBase3()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gl_ As GL10)
        Do While Me.f_list.size() > 0
            Dim openGLESImage_ As OpenGLESImage = CType(Me.f_list.removeAt(0), OpenGLESImage)
            If openGLESImage_ IsNot Nothing Then
                openGLESImage_.[set](gl_)
            End If
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub add(ByVal image_ As Image)
        Me.f_list.add(image_)
        End Sub
    End Class

End Namespace

