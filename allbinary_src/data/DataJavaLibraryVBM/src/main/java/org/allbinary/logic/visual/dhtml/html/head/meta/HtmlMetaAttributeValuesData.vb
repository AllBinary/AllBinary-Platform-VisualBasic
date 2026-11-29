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

    Public Class HtmlMetaAttributeValuesData
        Public f_ABSTRACT As String
        Public f_DESCRIPTION As String
        Public f_KEYWORDS As String
        Public Shared f_instance As HtmlMetaAttributeValuesData

        Shared Sub New()
            HtmlMetaAttributeValuesData.f_instance = New HtmlMetaAttributeValuesData()
        End Sub

        Private Sub jfields_HtmlMetaAttributeValuesData()
            Me.f_ABSTRACT = "abstract"
            Me.f_DESCRIPTION = "description"
            Me.f_KEYWORDS = "keywords"
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlMetaAttributeValuesData
        Return HtmlMetaAttributeValuesData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HtmlMetaAttributeValuesData()
        End Sub
    End Class

End Namespace

