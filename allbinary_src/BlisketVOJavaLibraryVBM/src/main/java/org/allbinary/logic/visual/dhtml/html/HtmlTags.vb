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

    Public Class HtmlTags
        Public f_htmlTagVector As BasicArrayList
    

        Public Sub New()
        Me.f_htmlTagVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal index As Integer) As HtmlTag
        Return CType(Me.f_htmlTagVector.[get](index), HtmlTag)
        End Function
    

        Public Overridable Overloads Sub add(ByVal htmlTag_ As HtmlTag)
        Me.f_htmlTagVector.add(htmlTag_)
        End Sub
    

        Public Overridable Overloads Function size() As Integer
        Return Me.f_htmlTagVector.size()
        End Function
    End Class

End Namespace

