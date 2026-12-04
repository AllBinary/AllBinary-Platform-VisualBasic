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

    Public Class StoreThemeCategoriesView
        Implements DomNodeInterface
        Public f_categoryInterface As StoreThemeCategoryInterface
    

        Public Sub New(ByVal categoryInterface_ As StoreThemeCategoryInterface)
        Me.f_categoryInterface = categoryInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = New StoreThemeCategoryView(Me.f_categoryInterface).toXmlNode(document_)
        Dim childArray As Object() = Me.f_categoryInterface.getChildNodes().toArray()
        Dim size As Integer = childArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim childCategoryInterface As CategoryInterface = CType(childArray(i), CategoryInterface)
            Dim childCategoryNode As Node = New StoreThemeCategoriesView(CType(childCategoryInterface, StoreThemeCategoryInterface)).toXmlNode(document_)
            node_.appendChild(childCategoryNode)
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

