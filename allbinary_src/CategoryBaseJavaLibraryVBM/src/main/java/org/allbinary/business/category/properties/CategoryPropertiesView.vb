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

    Public Class CategoryPropertiesView
        Implements DomNodeInterface
        Public f_categoryPropertiesInterface As CategoryPropertiesInterface
    

        Public Sub New(ByVal categoryPropertiesInterface_ As CategoryPropertiesInterface)
        Me.f_categoryPropertiesInterface = categoryPropertiesInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim categoryNode As Node = document_.createElement(CategoryData.getInstance().f_NAME)
        Dim newCategoryNode As Element = CType(categoryNode, Element)
        newCategoryNode.setAttribute(CategoryData.getInstance().f_LABEL, Me.f_categoryPropertiesInterface.getValue())
        Return categoryNode
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

