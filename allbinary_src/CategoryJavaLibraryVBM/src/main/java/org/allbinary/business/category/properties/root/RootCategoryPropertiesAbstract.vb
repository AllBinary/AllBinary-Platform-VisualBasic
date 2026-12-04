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

    Public Class RootCategoryPropertiesAbstract
        Implements RootCategoryPropertiesInterface
        Public f_category As String
        Public f_fileName As String

        Private Sub jfields_RootCategoryPropertiesAbstract()
            Me.f_category = CategoryData.getInstance().f_ROOTCATEGORY
            Me.f_fileName = JR.str(Me.f_category) & JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & JR.str(CategoryData.getInstance().f_UNCRYPTED_EXTENSION)
        End Sub
    

        Public Sub New()
            Me.jfields_RootCategoryPropertiesAbstract()
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getValue())
        End Function
    

        Public Overridable Overloads Function getValue() As String
        Return Me.f_category
        End Function
    

        Public Overridable Overloads Sub setValue(ByVal value As String)
        Throw JR.toThrow(New JException("No Value Allowed"))
        End Sub
    

        Public Overridable Overloads Sub setRootFilePath(ByVal value As AbPath)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub setRootFilePath(ByVal value As String)
        Throw JR.toThrow(New JException("No Value Allowed"))
        End Sub
    

        Public Overridable Overloads Function getRootFilePath() As AbPath
        Throw JR.toThrow(New JException("No Value Allowed"))
        End Function
    

        Public Overridable Overloads Function isRealRoot() As Boolean
        Throw JR.toThrow(New JException("No A Real Root"))
        End Function
    

        Public Overridable Overloads Function isRoot() As Boolean
        Throw JR.toThrow(New JException("Root but not implemented"))
        End Function
    

        Public Overridable Overloads Function getWebAppPath(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface) As String
        Throw JR.toThrow(New JException("Not Root"))
        End Function
    

        Public Overridable Overloads Function getPath(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface) As AbPath
        Return AbPath.createAbPath()
        End Function
    

        Public Overridable Overloads Function getFileName() As String
        Return Me.f_fileName
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Return True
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

        Private Sub jimpl_RootCategoryPropertiesInterface_setRootFilePath_1(ByVal jp0 As AbPath) Implements RootCategoryPropertiesInterface.setRootFilePath
            Me.setRootFilePath(jp0)
        End Sub

        Private Function jimpl_RootCategoryPropertiesInterface_getRootFilePath_2() As AbPath Implements RootCategoryPropertiesInterface.getRootFilePath
            Return Me.getRootFilePath()
        End Function
    End Class

End Namespace

