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

    Public Class StoreThemeCategoryView
        Inherits CategoryView
        Implements DomNodeInterface
    

        Public Sub New(ByVal categoryInterface As StoreThemeCategoryInterface)
            MyBase.New(CType(categoryInterface, StoreThemeCategoryInterface))
        
        End Sub
    

        Public Overloads Overrides Function toXmlNode(ByVal document As Document) As Node
        Dim node As Node = MyBase.toXmlNode(document)
        Dim storeThemeCategoryInterface As StoreThemeCategoryInterface = CType(Me.getCategoryInterface(), StoreThemeCategoryInterface)
        Dim themeValidationArray As ThemeValidation() = CType(storeThemeCategoryInterface.getThemes().toArray(), ThemeValidation())
        Arrays.sort(themeValidationArray, New ThemeComparator())
        Dim size As Integer = themeValidationArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim themeValidation As ThemeValidation = CType(themeValidationArray(index), ThemeValidation)
            node.appendChild(themeValidation.toXmlNode(document))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return node
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

