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

    Public Class HtmlMetaAttributesData
        Public f_NAME_VALUE As String
        Public f_HTTP_EQUIV_VALUE As String
        Public Shared f_instance As HtmlMetaAttributesData

        Shared Sub New()
            HtmlMetaAttributesData.f_instance = New HtmlMetaAttributesData()
        End Sub

        Private Sub jfields_HtmlMetaAttributesData()
            Me.f_NAME_VALUE = "name"
            Me.f_HTTP_EQUIV_VALUE = "http-equiv"
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlMetaAttributesData
        Return HtmlMetaAttributesData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HtmlMetaAttributesData()
        End Sub
    End Class

End Namespace

