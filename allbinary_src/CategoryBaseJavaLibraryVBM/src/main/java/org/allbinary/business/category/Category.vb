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

    Public Class Category
        Implements CategoryInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_categoryHierarchyInterface As CategoryHierarchyInterface
        Public f_categoryPropertiesInterface As CategoryPropertiesInterface
        Public f_childCategoryVector As BasicArrayList
        Public f_typeVector As BasicArrayList
        Public f_PROPERTIES As Object
        Public f_CATEGORY As Object
        Public Const f_NOT_ROOT As String = "This is not the root so it has no file path."

        Private Sub jfields_Category()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_childCategoryVector = New BasicArrayListD()
            Me.f_typeVector = New BasicArrayListD()
            Me.f_PROPERTIES = JR.boxInteger(1)
            Me.f_CATEGORY = JR.boxInteger(0)
        End Sub
    

        Public Sub New(ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface)
            Me.jfields_Category()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, "Category(CategoryPropertiesFactoryInterface)")
        End If
        Me.f_categoryPropertiesInterface = categoryPropertiesFactoryInterface_.getInstance()
        Me.f_categoryHierarchyInterface = CType(New CategoryHierarchy(Me, Me), CategoryHierarchyInterface)
        Me.log()
        End Sub
    

        Public Sub New(ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface, ByVal level As Integer)
            Me.jfields_Category()
        Me.f_categoryPropertiesInterface = categoryPropertiesFactoryInterface_.getInstance()
        Me.f_categoryHierarchyInterface = CType(New CategoryHierarchy(Me, Me, level), CategoryHierarchyInterface)
        Me.log()
        End Sub
    

        Public Sub New(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface)
            Me.jfields_Category()
        Me.f_categoryPropertiesInterface = CType(categoryPropertiesFactoryInterface_.getInstance(), CategoryPropertiesInterface)
        Me.f_categoryHierarchyInterface = CType(New CategoryHierarchy(rootCategoryInterface, parentCategoryInterface), CategoryHierarchyInterface)
        Me.log()
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_categoryPropertiesInterface.getKey()
        End Function
    

        Public Overridable Overloads Function getRootFilePath() As AbPath
        Dim rootAbPath As AbPath = New AbPath(Category.f_NOT_ROOT, StringUtil.getInstance().f_EMPTY_STRING)
        Dim categoryInterface_ As CategoryInterface = Me.f_categoryHierarchyInterface.getRoot()
        If categoryInterface_.getProperties().isRoot() Then
            Dim rootCategoryPropertiesInterface_ As RootCategoryPropertiesInterface = CType(categoryInterface_.getProperties(), RootCategoryPropertiesInterface)
            rootAbPath = rootCategoryPropertiesInterface_.getRootFilePath()
        End If
        Return rootAbPath
        End Function
    

        Public Overridable Overloads Function getFilePath() As AbPath
        Return New AbPath(JR.str(JR.toString(Me.getRootFilePath())) & JR.str(JR.toString(Me.getProperties().getPath(Me.getHierarchy()))), Me.getProperties().getFileName())
        End Function
    

        Public Overridable Overloads Function getWebAppPath() As AbPath
        Dim categoryInterface_ As CategoryInterface = Me.f_categoryHierarchyInterface.getRoot()
        Return categoryInterface_.getProperties().getWebAppPath()
        End Function
    

        Public Overridable Overloads Function getPath() As AbPath
        Return Me.f_categoryPropertiesInterface.getPath(Me.f_categoryHierarchyInterface)
        End Function
    

        Public Overridable Overloads Function addChildProperty(ByVal categoryPropertiesInterface_ As CategoryPropertiesInterface) As Boolean
        Me.f_typeVector.add(Me.f_PROPERTIES)
        Return Me.f_childCategoryVector.add(categoryPropertiesInterface_)
        End Function
    

        Public Overridable Overloads Function addChild(ByVal categoryInterface_ As CategoryInterface) As Boolean
        Me.removeDuplicateChild(categoryInterface_)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF("adding", Me, "addChild")
        End If
        Dim childCategoryHierarchyInterface As CategoryHierarchyInterface = categoryInterface_.getHierarchy()
        childCategoryHierarchyInterface.setParent(Me)
        childCategoryHierarchyInterface.setRoot(Me.getHierarchy().getRoot())
        categoryInterface_.setHierarchy(childCategoryHierarchyInterface)
        Me.f_typeVector.add(Me.f_CATEGORY)
        Return Me.f_childCategoryVector.add(categoryInterface_)
        End Function
    

        Public Overridable Overloads Function getChildNodes() As BasicArrayList
        Return Me.f_childCategoryVector
        End Function
    

        Public Overridable Overloads Function removeChild(ByVal categoryInterface_ As CategoryInterface) As Boolean
        Dim removalVector As BasicArrayList = New BasicArrayListD()
        Dim bool_return_ As Boolean = False
        Dim size As Integer = Me.f_childCategoryVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If JR.same(Me.f_CATEGORY, Me.f_typeVector.[get](index)) Then
                Dim anyType As Object = Me.f_childCategoryVector.[get](index)
                Dim currentCategoryInterface As CategoryInterface = CType(anyType, CategoryInterface)
                If JString.compareTo(currentCategoryInterface.getProperties().getValue(), categoryInterface_.getProperties().getValue()) = 0 Then
                    removalVector.add(currentCategoryInterface)
                    bool_return_ = True
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.removal(removalVector)
        Return bool_return_
        End Function
    

        Public Overloads Sub removal(ByVal removalVector As BasicArrayList)
        Dim removalSize As Integer = removalVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < removalSize
            Dim anyType As Object = removalVector.[get](index)
            Dim objectIndex As Integer = Me.f_childCategoryVector.indexOf(anyType)
            Me.f_typeVector.remove(objectIndex)
            Me.f_childCategoryVector.remove(objectIndex)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Function removeDuplicateChild(ByVal categoryInterface_ As CategoryInterface) As Boolean
        Dim removalVector As BasicArrayList = New BasicArrayListD()
        Dim bool_return_ As Boolean = False
        Dim size As Integer = Me.f_childCategoryVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = Me.f_childCategoryVector.[get](index)
            If JR.same(Me.f_PROPERTIES, Me.f_typeVector.[get](index)) Then
                Dim categoryPropertiesInterface_ As CategoryPropertiesInterface = CType(anyType, CategoryPropertiesInterface)
                If JString.compareTo(categoryInterface_.getProperties().getValue(), categoryPropertiesInterface_.getValue()) = 0 Then
                    removalVector.add(categoryPropertiesInterface_)
                    bool_return_ = True
                    GoTo jbreak3
                End If
            ElseIf JR.same(Me.f_CATEGORY, Me.f_typeVector.[get](index)) Then
                Dim existingCategoryInterface As CategoryInterface = CType(anyType, CategoryInterface)
                Dim categoryPropertiesInterface_ As CategoryPropertiesInterface = existingCategoryInterface.getProperties()
                If JString.compareTo(categoryInterface_.getProperties().getValue(), categoryPropertiesInterface_.getValue()) = 0 Then
                    removalVector.add(existingCategoryInterface)
                    bool_return_ = True
                    GoTo jbreak3
                End If
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Me.removal(removalVector)
        Return bool_return_
        End Function
    

        Public Overridable Overloads Function isLeaf() As Boolean
        If Me.f_childCategoryVector Is Nothing Then
            Throw JR.toThrow(New JException("Category Error"))
        End If
        If Me.f_childCategoryVector.size() = 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getProperties() As CategoryPropertiesInterface
        Return Me.f_categoryPropertiesInterface
        End Function
    

        Public Overridable Overloads Sub setProperties(ByVal categoryPropertiesInterface_ As CategoryPropertiesInterface)
        Me.f_categoryPropertiesInterface = categoryPropertiesInterface_
        End Sub
    

        Public Overridable Overloads Function getHierarchy() As CategoryHierarchyInterface
        Return Me.f_categoryHierarchyInterface
        End Function
    

        Public Overridable Overloads Sub setHierarchy(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface)
        Me.f_categoryHierarchyInterface = categoryHierarchyInterface_
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        If Not (Me.f_categoryPropertiesInterface.isValid().booleanValue()) Then
            Return False
        End If
        Dim size As Integer = Me.f_childCategoryVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = Me.f_childCategoryVector.[get](index)
            If JR.same(Me.f_PROPERTIES, Me.f_typeVector.[get](index)) Then
                Dim categoryPropertiesInterface_ As CategoryPropertiesInterface = CType(anyType, CategoryPropertiesInterface)
                If Not (categoryPropertiesInterface_.isValid().booleanValue()) Then
                    Return False
                End If
            ElseIf JR.same(Me.f_CATEGORY, Me.f_typeVector.[get](index)) Then
                Dim categoryInterface_ As CategoryInterface = CType(anyType, CategoryInterface)
                If Not (categoryInterface_.isValid().booleanValue()) Then
                    Return False
                End If
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return True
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
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim categoryHashMap As HashMap = Me.f_categoryPropertiesInterface.toHashMap()
        Return categoryHashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim categoryVector As BasicArrayList = Me.f_categoryPropertiesInterface.toVector()
        categoryVector.add(Me.f_childCategoryVector)
        Return categoryVector
        End Function
    

        Public Overridable Overloads Sub log()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Category Name: ")
            stringBuffer.append(Me.f_categoryPropertiesInterface.getValue())
            stringBuffer.append(("" & ChrW(10) & "Path = "))
            stringBuffer.append(JR.toString(Me.getPath()))
            stringBuffer.append(("" & ChrW(10) & "File Path: "))
            stringBuffer.append(JR.toString(Me.getFilePath()))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "log()")
        End If
        End Sub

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
    End Class

End Namespace

