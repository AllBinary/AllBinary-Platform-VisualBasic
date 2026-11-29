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

    Public Class ThemeData
        Public f_NAME As String
        Public f_PATH As String
        Public f_PREVIEW_IMAGE_NAME As String
        Public f_PREVIEW_IMAGE_PATH As String
        Public Shared f_instance As ThemeData

        Shared Sub New()
            ThemeData.f_instance = New ThemeData()
        End Sub

        Private Sub jfields_ThemeData()
            Me.f_NAME = "THEME_NAME"
            Me.f_PATH = "THEME_PATH"
            Me.f_PREVIEW_IMAGE_NAME = "THEME_PREVIEW_IMAGE_NAME"
            Me.f_PREVIEW_IMAGE_PATH = "THEME_PREVIEW_IMAGE_PATH"
        End Sub
    

        Public Shared Overloads Function getInstance() As ThemeData
        Return ThemeData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ThemeData()
        End Sub
    End Class

End Namespace

