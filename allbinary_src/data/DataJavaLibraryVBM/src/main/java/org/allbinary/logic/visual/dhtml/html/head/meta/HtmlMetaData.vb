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

    Public Class HtmlMetaData
        Public f_NAME As String
        Public f_LABEL As String
        Public f_VALUE As String
        Public Shared f_instance As HtmlMetaData

        Shared Sub New()
            HtmlMetaData.f_instance = New HtmlMetaData()
        End Sub

        Private Sub jfields_HtmlMetaData()
            Me.f_NAME = "HTMLMETA_NAME"
            Me.f_LABEL = "HTMLMETA_LABEL"
            Me.f_VALUE = "meta"
        End Sub
    

        Public Sub New()
            Me.jfields_HtmlMetaData()
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlMetaData
        Return HtmlMetaData.f_instance
        End Function
    End Class

End Namespace

