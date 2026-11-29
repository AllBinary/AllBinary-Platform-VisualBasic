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

    Public Class HtmlMetaAttributeDataFactory
        Public f_NAME As HtmlMetaAttributeData
        Public f_HTTP_EQUIV As HtmlMetaAttributeData
        Public f_CONTENT As HtmlMetaAttributeData
        Public Shared f_instance As HtmlMetaAttributeDataFactory

        Shared Sub New()
            HtmlMetaAttributeDataFactory.f_instance = New HtmlMetaAttributeDataFactory()
        End Sub

        Private Sub jfields_HtmlMetaAttributeDataFactory()
            Me.f_NAME = New HtmlMetaAttributeData(0, "HTMLMETA_ATTRIBUTE_NAME")
            Me.f_HTTP_EQUIV = New HtmlMetaAttributeData(1, "HTMLMETA_ATTRIBUTE_HTTPEQUIV")
            Me.f_CONTENT = New HtmlMetaAttributeData(2, "HTMLMETA_ATTRIBUTE_CONTENT")
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlMetaAttributeDataFactory
        Return HtmlMetaAttributeDataFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HtmlMetaAttributeDataFactory()
        End Sub
    End Class

End Namespace

