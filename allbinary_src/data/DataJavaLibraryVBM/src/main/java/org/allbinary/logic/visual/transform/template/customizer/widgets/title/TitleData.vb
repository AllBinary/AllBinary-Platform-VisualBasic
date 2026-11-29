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

    Public Class TitleData
        Public f_NAME As String
        Public f_TEXT As String
        Public f_VIEWNAMEKEY As String
        Public f_MAXLEN As Integer
        Public Shared f_instance As TitleData

        Shared Sub New()
            TitleData.f_instance = New TitleData()
        End Sub

        Private Sub jfields_TitleData()
            Me.f_NAME = "TITLE_NAME"
            Me.f_TEXT = "TITLE_TEXT"
            Me.f_VIEWNAMEKEY = "Title"
            Me.f_MAXLEN = 255
        End Sub
    

        Public Shared Overloads Function getInstance() As TitleData
        Return TitleData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TitleData()
        End Sub
    End Class

End Namespace

