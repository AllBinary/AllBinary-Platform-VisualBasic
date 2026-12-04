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

    Public Class CategoryProperties
        Implements CategoryPropertiesInterface
        Public f_logUtil As LogUtil
        Public f_category As String
        Public Const f_MAXDEPTH As Integer = 100

        Private Sub jfields_CategoryProperties()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_CategoryProperties()
        Me.f_category = name
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_CategoryProperties()
        Me.f_category = CategoryUtil.getNameFromNode(node_)
        End Sub
    

        Public Sub New(ByVal categoryPropertiesHashMap As HashMap)
            Me.jfields_CategoryProperties()
        Me.f_category = JString.newString(CType(categoryPropertiesHashMap.[get](CategoryData.getInstance().f_NAME), String))
        End Sub
    

        Public Overridable Overloads Function isRealRoot() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isRoot() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getValue())
        End Function
    

        Public Overridable Overloads Function getValue() As String
        Return Me.f_category
        End Function
    

        Public Overridable Overloads Function getPath(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface) As AbPath
        Dim abPathData_ As AbPathData = AbPathData.getInstance()
        Dim pathStringBuffer As StringMaker = New StringMaker()
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim nextParentCategoryInterface As CategoryInterface = categoryHierarchyInterface_.getParent()
        If Not JR.same(Me, nextParentCategoryInterface.getProperties()) Then
            Dim depthIndex As Integer = 0
            Do While nextParentCategoryInterface IsNot Nothing
                If nextParentCategoryInterface.getProperties().isRealRoot() Then
                    GoTo jbreak1
                End If
                If nextParentCategoryInterface.getProperties().isRoot() Then
                    list.addAt(0, JR.toString(nextParentCategoryInterface.getPath()))
                Else
                    pathStringBuffer.delete(0, pathStringBuffer.length())
                    list.addAt(0, JR.toString(pathStringBuffer.append(abPathData_.f_SEPARATOR).append(nextParentCategoryInterface.getProperties().getValue())))
                End If
                If JR.same(nextParentCategoryInterface, nextParentCategoryInterface.getHierarchy().getParent()) Then
                    GoTo jbreak1
                End If
                nextParentCategoryInterface = nextParentCategoryInterface.getHierarchy().getParent()
                depthIndex += 1
                If depthIndex > CategoryProperties.f_MAXDEPTH Then
                    Throw JR.toThrow(New JException("Probably Major Error"))
                End If
            jcontinue1:
            Loop
            jbreak1:
        End If
        pathStringBuffer.delete(0, pathStringBuffer.length())
        pathStringBuffer.append(abPathData_.f_SEPARATOR).append(Me.getValue())
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            pathStringBuffer.append(CType(list.[get](index), String))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        pathStringBuffer.append(abPathData_.f_SEPARATOR)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF("path = " & JR.str(JR.toString(pathStringBuffer)), Me, "getPath")
        End If
        Return New AbPath(JR.toString(pathStringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overridable Overloads Function getFileName() As String
        Return JR.str(Me.getValue()) & JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & JR.str(CategoryData.getInstance().f_UNCRYPTED_EXTENSION)
        End Function
    

        Public Overridable Overloads Function getWebAppPath() As AbPath
        Throw JR.toThrow(New JException("Not Root"))
        End Function
    

        Public Overridable Overloads Sub setValue(ByVal value As String)
        Me.f_category = value
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Dim returnBoolean As Object = False
        If StringValidationUtil.getInstance().isValidRequired(Me.f_category, 1, AbSqlData.f_MAXSTRING) Then
            returnBoolean = True
        End If
        Return returnBoolean
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim categoryHashMap As HashMap = StdUtil.getInstance().createHashMap()
        categoryHashMap.put(CategoryData.getInstance().f_NAME, Me.f_category)
        Return categoryHashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim categoryVector As BasicArrayList = New BasicArrayListD()
        categoryVector.add(Me.f_category)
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

