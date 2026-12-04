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

    Public Class CategoryView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_categoryInterface As CategoryInterface

        Private Sub jfields_CategoryView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal categoryInterface_ As CategoryInterface)
            Me.jfields_CategoryView()
        Me.f_categoryInterface = categoryInterface_
        End Sub
    

        Public Overridable Overloads Function getCategoryInterface() As CategoryInterface
        Return Me.f_categoryInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(CategoryData.getInstance().f_NAME)
        Dim childCategoryVector As BasicArrayList = Me.f_categoryInterface.getChildNodes()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF("Number Of Children: " & JR.str(childCategoryVector.size()), Me, "toXmlNode")
        End If
        Dim size As Integer = childCategoryVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim anyType As Object = childCategoryVector.[get](i)
            Dim categoryPropertiesInterface_ As CategoryPropertiesInterface = Nothing
            If InterfaceUtil.isImplemented("CategoryPropertiesInterface", anyType) Then
                categoryPropertiesInterface_ = CType(anyType, CategoryPropertiesInterface)
            ElseIf InterfaceUtil.isImplemented("CategoryInterface", anyType) Then
                Dim categoryInterface_ As CategoryInterface = CType(anyType, CategoryInterface)
                categoryPropertiesInterface_ = categoryInterface_.getProperties()
            Else
                Dim isImpl As String = InterfaceUtil.viewAll(JR.getClass(anyType), CommonSeps.getInstance().f_NEW_LINE)
                Throw JR.toThrow(New JException(JR.str(("CategoryView found unknown object." & ChrW(10) & "")) & "Show Testing:" & JR.str(isImpl)))
            End If
            Dim childCategoryNode As Node = New CategoryPropertiesView(categoryPropertiesInterface_).toXmlNode(document_)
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

