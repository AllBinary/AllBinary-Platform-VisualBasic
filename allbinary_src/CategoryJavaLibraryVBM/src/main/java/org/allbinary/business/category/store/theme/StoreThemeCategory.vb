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

    Public Class StoreThemeCategory
        Inherits Category
        Implements StoreThemeCategoryInterface
        Public f_transformInfoInterface As TransformInfoInterface
        Public f_themeVector As BasicArrayList
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface, ByVal level As Integer)
            MyBase.New(categoryPropertiesFactoryInterface_, level)
        
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_themeVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface)
            MyBase.New(rootCategoryInterface, parentCategoryInterface, categoryPropertiesFactoryInterface_)
        
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_themeVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal node_ As Node, ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface, ByVal level As Integer)
            MyBase.New(categoryPropertiesFactoryInterface_, level)
        
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_themeVector = New BasicArrayListD()
        Me.addThemes(node_)
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal node_ As Node, ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface)
            MyBase.New(rootCategoryInterface, parentCategoryInterface, categoryPropertiesFactoryInterface_)
        
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_themeVector = New BasicArrayListD()
        Me.addThemes(node_)
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_transformInfoInterface
        End Function
    

        Public Overridable Overloads Sub addThemes(ByVal node_ As Node)
        Dim themesNode As Node = DomSearchHelper.getNode(ThemesData.getInstance().f_NAME, node_.getChildNodes())
        Dim nodeList As NodeList = themesNode.getChildNodes()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim themeNode As Node = nodeList.item(index)
            If themeNode.getNodeName().compareTo(ThemeData.getInstance().f_NAME) = 0 Then
                Me.f_themeVector.add(New ThemeValidation(Me, themeNode))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub addTheme(ByVal themeValidation_ As ThemeValidation)
        Me.f_themeVector.add(themeValidation_)
        End Sub
    

        Public Overridable Overloads Function getThemes() As BasicArrayList
        Return Me.f_themeVector
        End Function
    

        Public Overloads Overrides Function isValid() As Object
        If Not (MyBase.isValid().booleanValue()) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overloads Overrides Function toHashMap() As HashMap
        Dim categoryHashMap As HashMap = MyBase.toHashMap()
        categoryHashMap.put(ThemesData.getInstance().f_NAME, Me.f_themeVector)
        Return categoryHashMap
        End Function
    

        Public Overloads Overrides Function toVector() As BasicArrayList
        Dim categoryVector As BasicArrayList = MyBase.toVector()
        Return categoryVector
        End Function

        Private Sub jimpl_StoreThemeCategoryInterface_addTheme_1(ByVal jp0 As ThemeValidation) Implements StoreThemeCategoryInterface.addTheme
            Me.addTheme(jp0)
        End Sub

        Private Function jimpl_StoreThemeCategoryInterface_getThemes_2() As BasicArrayList Implements StoreThemeCategoryInterface.getThemes
            Return Me.getThemes()
        End Function

        Private Function jimpl_CategoryInterface_getChildNodes_1() As BasicArrayList Implements CategoryInterface.getChildNodes
            Return Me.getChildNodes()
        End Function

        Private Function jimpl_CategoryInterface_addChildProperty_2(ByVal jp0 As CategoryPropertiesInterface) As Boolean Implements CategoryInterface.addChildProperty
            Return Me.addChildProperty(jp0)
        End Function

        Private Function jimpl_CategoryInterface_addChild_3(ByVal jp0 As CategoryInterface) As Boolean Implements CategoryInterface.addChild
            Return Me.addChild(jp0)
        End Function

        Private Function jimpl_CategoryInterface_removeChild_4(ByVal jp0 As CategoryInterface) As Boolean Implements CategoryInterface.removeChild
            Return Me.removeChild(jp0)
        End Function

        Private Function jimpl_CategoryInterface_isLeaf_5() As Boolean Implements CategoryInterface.isLeaf
            Return Me.isLeaf()
        End Function

        Private Function jimpl_CategoryInterface_getProperties_6() As CategoryPropertiesInterface Implements CategoryInterface.getProperties
            Return Me.getProperties()
        End Function

        Private Sub jimpl_CategoryInterface_setProperties_7(ByVal jp0 As CategoryPropertiesInterface) Implements CategoryInterface.setProperties
            Me.setProperties(jp0)
        End Sub

        Private Function jimpl_CategoryInterface_getHierarchy_8() As CategoryHierarchyInterface Implements CategoryInterface.getHierarchy
            Return Me.getHierarchy()
        End Function

        Private Sub jimpl_CategoryInterface_setHierarchy_9(ByVal jp0 As CategoryHierarchyInterface) Implements CategoryInterface.setHierarchy
            Me.setHierarchy(jp0)
        End Sub

        Private Function jimpl_CategoryInterface_getPath_10() As AbPath Implements CategoryInterface.getPath
            Return Me.getPath()
        End Function

        Private Function jimpl_CategoryInterface_getFilePath_11() As AbPath Implements CategoryInterface.getFilePath
            Return Me.getFilePath()
        End Function

        Private Function jimpl_CategoryInterface_getWebAppPath_12() As AbPath Implements CategoryInterface.getWebAppPath
            Return Me.getWebAppPath()
        End Function

        Private Function jimpl_CategoryInterface_getRootFilePath_13() As AbPath Implements CategoryInterface.getRootFilePath
            Return Me.getRootFilePath()
        End Function

        Private Sub jimpl_CategoryInterface_log_14() Implements CategoryInterface.log
            Me.log()
        End Sub

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

