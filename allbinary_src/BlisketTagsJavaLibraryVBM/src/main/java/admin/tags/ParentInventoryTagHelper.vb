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

    Public Class ParentInventoryTagHelper
        Public Shared f_instance As ParentInventoryTagHelper

        Shared Sub New()
            ParentInventoryTagHelper.f_instance = New ParentInventoryTagHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ParentInventoryTagHelper
        Return ParentInventoryTagHelper.f_instance
        End Function
    

        Public Overridable Overloads Sub isValid(ByVal tagClass As Object, ByVal parentTag As Tag)
        If parentTag Is Nothing Then
            Throw JR.toThrow(New JException("Must have parent tag."))
        ElseIf Not ((TypeOf parentTag Is HelperTag)) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Must have at least a ")
            stringBuffer.append("tags.HelperTag")
            stringBuffer.append(" as parent")
            stringBuffer.append("and not: ")
            stringBuffer.append(JR.getClass(parentTag))
            Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
        End If
        End Sub
    End Class

End Namespace

