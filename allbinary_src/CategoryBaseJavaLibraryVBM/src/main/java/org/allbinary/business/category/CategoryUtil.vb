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

    Public Class CategoryUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getPathLevel(ByVal categoryPath As AbPath) As Integer
        Dim count As Integer = StringUtils.countMatches(JR.toString(categoryPath), AbPathData.getInstance().f_SEPARATOR)
        Return count
        End Function
    

        Public Shared Overloads Function getNameFromNode(ByVal node_ As Node) As String
        Dim attributes As NamedNodeMap = node_.getAttributes()
        Dim attrNode As Attr = CType(attributes.getNamedItem(CategoryData.getInstance().f_LABEL), Attr)
        If attrNode IsNot Nothing Then
            Return attrNode.getValue()
        Else
            Dim labelNode As Node = DomSearchHelper.getNodeNoThrow(CategoryData.getInstance().f_LABEL, node_.getChildNodes())
            If labelNode IsNot Nothing Then
                Return DomNodeHelper.getTextNodeValue(labelNode)
            End If
        End If
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    End Class

End Namespace

