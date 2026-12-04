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

    Public Class OnDemandLoader
        Public f_onDemandResourcesFactory As OnDemandResourcesFactory
        Public f_gameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory As GameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory
        Public f_resourceAnimationInterfaceFactoryInterfaceFactory As BaseResourceAnimationInterfaceFactoryInterfaceFactory
    

        Public Sub New(ByVal onDemandResourcesFactory_ As OnDemandResourcesFactory, ByVal gameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory_ As GameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory, ByVal resourceAnimationInterfaceFactoryInterfaceFactory As BaseResourceAnimationInterfaceFactoryInterfaceFactory)
        Me.f_onDemandResourcesFactory = onDemandResourcesFactory_
        Me.f_gameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory = gameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory_
        Me.f_resourceAnimationInterfaceFactoryInterfaceFactory = resourceAnimationInterfaceFactoryInterfaceFactory
        End Sub
    

        Public Overridable Overloads Sub init(ByVal imageCache_ As ImageCache, ByVal level As Integer, ByVal loadingString As String)
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If Features.getInstance().isFeature(MainFeatureFactory.getInstance().f_LOAD_ALL) Then
            If Me.f_resourceAnimationInterfaceFactoryInterfaceFactory.isInitialized() Then
                Return
            End If
            Me.initAll(imageCache_, loadingString)
        ElseIf level <> resourceLoadingLevelFactory_.f_LOAD_ALL.getLevel() Then
            Dim layerPlacementInterfaceBasicArrayListFactoryInterface_ As LayerPlacementInterfaceBasicArrayListFactoryInterface = Me.f_gameLayerPlacementInterfaceBasicArrayListFactoryInterfaceFactory.getInstance(level)
            Me.initLevel(layerPlacementInterfaceBasicArrayListFactoryInterface_, imageCache_, level, loadingString)
        End If
        End Sub
    

        Public Overloads Sub initAll(ByVal imageCache_ As ImageCache, ByVal loadingString As String)
        Dim index As Integer = 0
        Dim portion As Integer = 120
        Dim onDemandResources_ As OnDemandResources = Nothing
        If True Then
        Dim onDemandIndex As Integer = Me.f_onDemandResourcesFactory.size()
        Do While (JR.preDec(onDemandIndex)) >= 0
            onDemandResources_ = Me.f_onDemandResourcesFactory.remove(onDemandIndex)
            If Not JR.same(onDemandResources_, OnDemandResources.f_NULL_ON_DEMAND_RESOURCES) Then
                index = onDemandResources_.initAt(imageCache_, Me.f_resourceAnimationInterfaceFactoryInterfaceFactory, portion, loadingString, index)
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub initLevel(ByVal layerPlacementInterfaceBasicArrayListFactoryInterface_ As LayerPlacementInterfaceBasicArrayListFactoryInterface, ByVal imageCache_ As ImageCache, ByVal level As Integer, ByVal loadingString As String)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim portion As Integer = 120
        Dim index As Integer = 0
        Dim onDemandArray As Integer() = layerPlacementInterfaceBasicArrayListFactoryInterface_.getOnDemandResources()
        PreLogUtil.put(JR.toString(New StringMaker().append(commonStrings_.f_START).appendint(onDemandArray.Length)), Me, "initLevel")
        Dim onDemandResources_ As OnDemandResources = Nothing
        If True Then
        Dim onDemandIndex As Integer = onDemandArray.Length
        Do While (JR.preDec(onDemandIndex)) >= 0
            onDemandResources_ = Me.f_onDemandResourcesFactory.remove(onDemandArray(onDemandIndex))
            If Not JR.same(onDemandResources_, OnDemandResources.f_NULL_ON_DEMAND_RESOURCES) Then
                index = onDemandResources_.initAt(imageCache_, Me.f_resourceAnimationInterfaceFactoryInterfaceFactory, portion, loadingString, index)
            End If
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

