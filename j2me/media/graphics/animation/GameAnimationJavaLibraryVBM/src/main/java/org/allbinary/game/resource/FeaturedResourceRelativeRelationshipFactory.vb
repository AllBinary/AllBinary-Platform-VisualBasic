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

    Public Class FeaturedResourceRelativeRelationshipFactory
        Inherits FeaturedResourceFactory
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public Shared f_INSTANCE As FeaturedResourceRelativeRelationshipFactory

        Shared Sub New()
            FeaturedResourceRelativeRelationshipFactory.f_INSTANCE = New FeaturedResourceRelativeRelationshipFactory()
        End Sub

        Private Sub jfields_FeaturedResourceRelativeRelationshipFactory()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_FeaturedResourceRelativeRelationshipFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As FeaturedResourceRelativeRelationshipFactory
        Return FeaturedResourceRelativeRelationshipFactory.f_INSTANCE
        End Function
    

        Public Overridable Overloads Function getRelativeRelationshipList(ByVal resource As String, ByVal layer_ As AllBinaryLayer) As BasicArrayList
        Dim featureReleaseList As BasicArrayList = Me.getList()
        Dim size As Integer = Me.getList().size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim featureInterface As ResourceRelativeRelationshipFactoryInterface = CType(featureReleaseList.f_objectArray(index), ResourceRelativeRelationshipFactoryInterface)
            If featureInterface.isFeature() Then
                Dim list As BasicArrayList = featureInterface.getResourceRelativeRelationshipList(resource)
                If Not JR.same(list, Me.f_basicArrayListUtil.getImmutableInstance()) Then
                    Return Me.duplicate(list, layer_)
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("Not available for current feature selection or Resource: ").append(resource))))
        End Function
    

        Public Overloads Function duplicate(ByVal list As BasicArrayList, ByVal layer_ As AllBinaryLayer) As BasicArrayList
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim newList As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim relativeRelationship_ As RelativeRelationship = CType(list.f_objectArray(index), RelativeRelationship)
            newList.add(New RelativeLayerRelationship(layer_, pointFactory_.createXY(relativeRelationship_.getX(), relativeRelationship_.getY()), BasicArrayListUtil.getInstance().getImmutableInstance()))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return newList
        End Function
    End Class

End Namespace

