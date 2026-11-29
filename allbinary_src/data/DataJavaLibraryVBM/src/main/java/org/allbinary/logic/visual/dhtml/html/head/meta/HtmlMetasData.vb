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

    Public Class HtmlMetasData
        Public f_NAME As String
        Public Shared f_instance As HtmlMetasData

        Shared Sub New()
            HtmlMetasData.f_instance = New HtmlMetasData()
        End Sub

        Private Sub jfields_HtmlMetasData()
            Me.f_NAME = "HTMLMETAS_NAME"
        End Sub
    

        Public Sub New()
            Me.jfields_HtmlMetasData()
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlMetasData
        Return HtmlMetasData.f_instance
        End Function
    End Class

End Namespace

