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

    Public Class ThemesData
        Public f_NAME As String
        Public Shared f_instance As ThemesData

        Shared Sub New()
            ThemesData.f_instance = New ThemesData()
        End Sub

        Private Sub jfields_ThemesData()
            Me.f_NAME = "THEMES_NAME"
        End Sub
    

        Public Shared Overloads Function getInstance() As ThemesData
        Return ThemesData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ThemesData()
        End Sub
    End Class

End Namespace

