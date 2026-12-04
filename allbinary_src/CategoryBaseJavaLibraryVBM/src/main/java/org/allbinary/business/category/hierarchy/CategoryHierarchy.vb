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

    Public Class CategoryHierarchy
        Implements CategoryHierarchyInterface
        Public f_rootCategoryInterface As CategoryInterface
        Public f_parentCategoryInterface As CategoryInterface
        Public f_level As Integer
    

        Public Sub New(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface)
        Me.f_level = 0
        Me.setRoot(rootCategoryInterface)
        Me.setParent(parentCategoryInterface)
        End Sub
    

        Public Sub New(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal level As Integer)
        Me.f_level = level
        Me.setRoot(rootCategoryInterface)
        Me.setParent(parentCategoryInterface)
        End Sub
    

        Public Sub New(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryPropertiesHashMap As HashMap)
        Dim levelString As String = StringUtil.getInstance().getNonNull(CType(categoryPropertiesHashMap.[get](CategoryData.getInstance().f_LEVEL), String))
        Me.f_level = JInteger.valueOf(levelString).intValue()
        Me.setRoot(rootCategoryInterface)
        Me.setParent(parentCategoryInterface)
        End Sub
    

        Public Overridable Overloads Function getLevel() As Integer
        Return Me.f_level
        End Function
    

        Public Overridable Overloads Function getLevelString() As String
        Return JInteger.toString(Me.f_level)
        End Function
    

        Public Overridable Overloads Sub setLevel(ByVal level As Integer)
        Me.f_level = level
        End Sub
    

        Public Overridable Overloads Sub setParent(ByVal categoryInterface_ As CategoryInterface)
        Me.f_parentCategoryInterface = categoryInterface_
        End Sub
    

        Public Overridable Overloads Sub setRoot(ByVal categoryInterface_ As CategoryInterface)
        Me.f_rootCategoryInterface = categoryInterface_
        End Sub
    

        Public Overridable Overloads Function getRoot() As CategoryInterface
        Return Me.f_rootCategoryInterface
        End Function
    

        Public Overridable Overloads Function getParent() As CategoryInterface
        Return Me.f_parentCategoryInterface
        End Function

        Private Function jimpl_CategoryHierarchyInterface_getLevel_1() As Integer Implements CategoryHierarchyInterface.getLevel
            Return Me.getLevel()
        End Function

        Private Function jimpl_CategoryHierarchyInterface_getLevelString_2() As String Implements CategoryHierarchyInterface.getLevelString
            Return Me.getLevelString()
        End Function

        Private Function jimpl_CategoryHierarchyInterface_getRoot_3() As CategoryInterface Implements CategoryHierarchyInterface.getRoot
            Return Me.getRoot()
        End Function

        Private Function jimpl_CategoryHierarchyInterface_getParent_4() As CategoryInterface Implements CategoryHierarchyInterface.getParent
            Return Me.getParent()
        End Function

        Private Sub jimpl_CategoryHierarchyInterface_setLevel_5(ByVal jp0 As Integer) Implements CategoryHierarchyInterface.setLevel
            Me.setLevel(jp0)
        End Sub

        Private Sub jimpl_CategoryHierarchyInterface_setRoot_6(ByVal jp0 As CategoryInterface) Implements CategoryHierarchyInterface.setRoot
            Me.setRoot(jp0)
        End Sub

        Private Sub jimpl_CategoryHierarchyInterface_setParent_7(ByVal jp0 As CategoryInterface) Implements CategoryHierarchyInterface.setParent
            Me.setParent(jp0)
        End Sub
    End Class

End Namespace

