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

    Public Class RootStoreCategoryProperties
        Implements RootCategoryPropertiesInterface, CategoryPropertiesInterface
        Public f_logUtil As LogUtil
        Public f_pathData As AbPathData
        Public f_fileAbPath As AbPath
        Public f_abPath As AbPath
        Public f_category As String
        Public f_isRealRoot As Boolean
        Public f_webAppAbPath As AbPath
        Public f_transformInfoInterface As TransformInfoInterface

        Private Sub jfields_RootStoreCategoryProperties()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_pathData = AbPathData.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_RootStoreCategoryProperties()
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_abPath = AbPath.createAbPath()
        Me.f_category = CategoryData.getInstance().f_ROOTCATEGORY
        Me.f_isRealRoot = True
        Me.initPath()
        Me.log()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal categoryAbPath As AbPath)
            Me.jfields_RootStoreCategoryProperties()
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_abPath = categoryAbPath
        Me.f_category = Me.f_pathData.getNameFromPath(JR.toString(categoryAbPath))
        If StringValidationUtil.getInstance().isEmpty(Me.f_category) Then
            Me.f_isRealRoot = True
            Me.f_category = CategoryData.getInstance().f_ROOTCATEGORY
        End If
        Me.initPath()
        Me.log()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal node_ As Node)
            Me.jfields_RootStoreCategoryProperties()
        Me.f_transformInfoInterface = transformInfoInterface_
        Dim categoryPath As String = CategoryUtil.getNameFromNode(node_)
        Me.f_abPath = New AbPath(categoryPath, StringUtil.getInstance().f_EMPTY_STRING)
        Me.f_category = Me.f_pathData.getNameFromPath(categoryPath)
        If StringValidationUtil.getInstance().isEmpty(Me.f_category) Then
            Me.f_isRealRoot = True
            Me.f_category = CategoryData.getInstance().f_ROOTCATEGORY
        End If
        Me.initPath()
        Me.log()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal categoryPropertiesHashMap As HashMap)
            Me.jfields_RootStoreCategoryProperties()
        Me.f_transformInfoInterface = transformInfoInterface_
        Dim categoryPath As String = JString.newString(CType(categoryPropertiesHashMap.[get](CategoryData.getInstance().f_NAME), String))
        Me.f_abPath = New AbPath(categoryPath, StringUtil.getInstance().f_EMPTY_STRING)
        Me.f_category = Me.f_pathData.getNameFromPath(categoryPath)
        If StringValidationUtil.getInstance().isEmpty(Me.f_category) Then
            Me.f_isRealRoot = True
            Me.f_category = CategoryData.getInstance().f_ROOTCATEGORY
        End If
        Me.initPath()
        Me.log()
        End Sub
    

        Public Overridable Overloads Sub initPath()
        Dim transformInfoHttpStoreInterface As TransformInfoHttpInterface = CType(Me.f_transformInfoInterface, TransformInfoHttpInterface)
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(transformInfoHttpStoreInterface.getStoreName())
        Dim postPath As String = JR.str(storeFrontInterface_.getCurrentHostNamePath()) & JR.str(storeFrontInterface_.getCategoryPath())
        Dim httpServletRequest As HttpServletRequest = CType(transformInfoHttpStoreInterface.getPageContext().getRequest(), HttpServletRequest)
        Me.f_webAppAbPath = New AbPath(JR.str(httpServletRequest.getContextPath()) & JR.str(postPath), StringUtil.getInstance().f_EMPTY_STRING)
        Me.setRootFilePath(New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(postPath), StringUtil.getInstance().f_EMPTY_STRING))
        End Sub
    

        Public Overridable Overloads Function isRealRoot() As Boolean
        Return Me.f_isRealRoot
        End Function
    

        Public Overridable Overloads Function isRoot() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getValue())
        End Function
    

        Public Overridable Overloads Sub setPath(ByVal path As AbPath)
        Me.f_abPath = path
        End Sub
    

        Public Overridable Overloads Sub setRootFilePath(ByVal value As AbPath)
        Me.f_fileAbPath = value
        End Sub
    

        Public Overridable Overloads Function getRootFilePath() As AbPath
        Return Me.f_fileAbPath
        End Function
    

        Public Overridable Overloads Function getValue() As String
        Return Me.f_category
        End Function
    

        Public Overridable Overloads Function getWebAppPath() As AbPath
        Return Me.f_webAppAbPath
        End Function
    

        Public Overridable Overloads Function getPath(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface) As AbPath
        Return Me.f_abPath
        End Function
    

        Public Overridable Overloads Function getFileName() As String
        Return JR.str(Me.getValue()) & JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & JR.str(CategoryData.getInstance().f_UNCRYPTED_EXTENSION)
        End Function
    

        Public Overridable Overloads Sub setValue(ByVal value As String)
        Me.f_category = value
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Return True
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim categoryHashMap As HashMap = StdUtil.getInstance().createHashMap()
        categoryHashMap.put(CategoryData.getInstance().f_NAME, Me.getValue())
        Return categoryHashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim categoryVector As BasicArrayList = New BasicArrayListD()
        categoryVector.add(Me.getValue())
        Return categoryVector
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub log()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("filePath = ").append(JR.toString(Me.f_fileAbPath)).append(("" & ChrW(10) & "path = ")).append(JR.toString(Me.f_abPath)).append(("" & ChrW(10) & "category = ")).append(Me.f_category)), Me, "log()")
        End If
        End Sub

        Private Sub jimpl_RootCategoryPropertiesInterface_setRootFilePath_1(ByVal jp0 As AbPath) Implements RootCategoryPropertiesInterface.setRootFilePath
            Me.setRootFilePath(jp0)
        End Sub

        Private Function jimpl_RootCategoryPropertiesInterface_getRootFilePath_2() As AbPath Implements RootCategoryPropertiesInterface.getRootFilePath
            Return Me.getRootFilePath()
        End Function

        Private Sub jimpl_CategoryPropertiesInterface_setValue_1(ByVal jp0 As String) Implements CategoryPropertiesInterface.setValue
            Me.setValue(jp0)
        End Sub

        Private Function jimpl_CategoryPropertiesInterface_getValue_2() As String Implements CategoryPropertiesInterface.getValue
            Return Me.getValue()
        End Function

        Private Function jimpl_CategoryPropertiesInterface_getWebAppPath_3() As AbPath Implements CategoryPropertiesInterface.getWebAppPath
            Return Me.getWebAppPath()
        End Function

        Private Function jimpl_CategoryPropertiesInterface_getPath_4(ByVal jp0 As CategoryHierarchyInterface) As AbPath Implements CategoryPropertiesInterface.getPath
            Return Me.getPath(jp0)
        End Function

        Private Function jimpl_CategoryPropertiesInterface_getFileName_5() As String Implements CategoryPropertiesInterface.getFileName
            Return Me.getFileName()
        End Function

        Private Function jimpl_CategoryPropertiesInterface_isRoot_6() As Boolean Implements CategoryPropertiesInterface.isRoot
            Return Me.isRoot()
        End Function

        Private Function jimpl_CategoryPropertiesInterface_isRealRoot_7() As Boolean Implements CategoryPropertiesInterface.isRealRoot
            Return Me.isRealRoot()
        End Function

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
    End Class

End Namespace

