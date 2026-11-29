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

    Public Class ImageStrings
        Public f_PNG As String
        Public f_PNG_EXTENSION As String
        Public Shared f_instance As ImageStrings

        Shared Sub New()
            ImageStrings.f_instance = New ImageStrings()
        End Sub

        Public Sub New()
            Me.jfields_ImageStrings()
        End Sub

        Private Sub jfields_ImageStrings()
            Me.f_PNG = "PNG"
            Me.f_PNG_EXTENSION = ".png"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageStrings
        Return ImageStrings.f_instance
        End Function
    End Class

End Namespace

