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

    Public Class ResourceRelativeRelationshipFactory
        Implements ResourceRelativeRelationshipFactoryInterface
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_hashtable As ABHashtable
        Public f_initialized As Boolean

        Public Sub New()
            Me.jfields_ResourceRelativeRelationshipFactory()
        End Sub

        Private Sub jfields_ResourceRelativeRelationshipFactory()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal level As Integer)
        Me.setInitialized(True)
        End Sub
    

        Public Overridable Overloads Function getResourceRelativeRelationshipList(ByVal resource As String) As BasicArrayList
        Dim listCanBeNull As Object = Me.f_hashtable.[get](resource)
        If listCanBeNull Is Nothing Then
            Return Me.f_basicArrayListUtil.getImmutableInstance()
        End If
        Return CType(listCanBeNull, BasicArrayList)
        End Function
    

        Public Overridable Overloads Sub addResourceRelativeRelationship(ByVal resource As String, ByVal hardPoint As RelativeRelationship)
        Dim list As BasicArrayList = Me.getResourceRelativeRelationshipList(resource)
        If JR.same(list, Me.f_basicArrayListUtil.getImmutableInstance()) Then
            list = New BasicArrayListD()
        End If
        list.add(hardPoint)
        Me.f_hashtable.put(resource, list)
        End Sub
    

        Public Overridable Overloads Function isLoadingLevel(ByVal level As Integer) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isFeature() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub setInitialized(ByVal initialized As Boolean)
        Me.f_initialized = initialized
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function

        Private Function jimpl_ResourceRelativeRelationshipFactoryInterface_getResourceRelativeRelationshipList_1(ByVal jp0 As String) As BasicArrayList Implements ResourceRelativeRelationshipFactoryInterface.getResourceRelativeRelationshipList
            Return Me.getResourceRelativeRelationshipList(jp0)
        End Function

        Private Sub jimpl_ResourceRelativeRelationshipFactoryInterface_addResourceRelativeRelationship_2(ByVal jp0 As String, ByVal jp1 As RelativeRelationship) Implements ResourceRelativeRelationshipFactoryInterface.addResourceRelativeRelationship
            Me.addResourceRelativeRelationship(jp0, jp1)
        End Sub

        Private Sub jimpl_GameFeatureControlledInterface_init_1(ByVal jp0 As Integer) Implements GameFeatureControlledInterface.init
            Me.init(jp0)
        End Sub

        Private Function jimpl_GameFeatureControlledInterface_isFeature_2() As Boolean Implements GameFeatureControlledInterface.isFeature
            Return Me.isFeature()
        End Function

        Private Function jimpl_GameFeatureControlledInterface_isLoadingLevel_3(ByVal jp0 As Integer) As Boolean Implements GameFeatureControlledInterface.isLoadingLevel
            Return Me.isLoadingLevel(jp0)
        End Function
    End Class

End Namespace

