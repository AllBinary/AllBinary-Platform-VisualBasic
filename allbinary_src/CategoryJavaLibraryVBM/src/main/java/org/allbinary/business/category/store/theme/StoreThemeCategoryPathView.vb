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

    Public Class StoreThemeCategoryPathView
        Inherits CategoryView
        Implements DomNodeInterface
    

        Public Sub New(ByVal categoryInterface_ As StoreThemeCategoryInterface)
            MyBase.New(CType(categoryInterface_, StoreThemeCategoryInterface))
        
        End Sub
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        Dim storeThemeCategoryInterface_ As StoreThemeCategoryInterface = CType(Me.getCategoryInterface(), StoreThemeCategoryInterface)
        Dim themeArray As Object() = storeThemeCategoryInterface_.getThemes().toArray()
        Dim size As Integer = themeArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim themeValidation_ As ThemeValidation = CType(themeArray(i), ThemeValidation)
            Dim domNodeInterface_ As DomNodeInterface = CType(New ThemePropertiesView(CType(themeValidation_, ThemeInterface)), DomNodeInterface)
            node_.appendChild(domNodeInterface_.toXmlNode(document_))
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

