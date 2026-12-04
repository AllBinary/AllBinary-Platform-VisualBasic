' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class UnitItemArrayFactory
        Implements ItemArraySingletonFactoryInterface
        Public f_commonSeps As CommonSeps
        Public f_basicColor As BasicColor
        Public f_resources As BasicGameResources()
        Public Shared f_ITEMS As ABCustomItem()

        Shared Sub New()
            UnitItemArrayFactory.f_ITEMS = CustomItemUtil.getInstance().f_CUSTOM_ITEM_ARRAY
        End Sub

        Private Sub jfields_UnitItemArrayFactory()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
        End Sub
    

        Public Sub New(ByVal resources As BasicGameResources())
            Me.jfields_UnitItemArrayFactory()
        Me.f_resources = resources
        End Sub
    

        Public Overridable Overloads Function createFlagItem(ByVal flagResources As FlagGameResources, ByVal layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface) As ABCustomItem
        Dim name As String = flagResources.f_NAME
        Dim index As Integer = JString.indexOf(name, Me.f_commonSeps.f_SPACE)
        If index >= 0 Then
            name = JString.substring(name, index)
        End If
        Return Me.createNamedFlagItem(flagResources, name, layerInterfaceFactoryInterface_)
        End Function
    

        Public Overridable Overloads Function createNamedFlagItem(ByVal flagResources As FlagGameResources, ByVal name As String, ByVal layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface) As ABCustomItem
        Dim IMAGE_CACHE As ImageCache = GameFeatureImageCacheFactory.getInstance()
        Dim image_ As Image = IMAGE_CACHE.getWithKey(flagResources.f_RESOURCE_ICON)
        Dim item As ABCustomItem = New LayerInterfaceFactoryImageItem(name, image_, LcduiImageItem.f_LAYOUT_DEFAULT, flagResources.f_NAME, Me.f_basicColor, New Animation() {New RTSLayerTextAnimation(RTSGameStrings.getInstance().f_DRAGGABLE, image_)}, layerInterfaceFactoryInterface_)
        Return item
        End Function
    

        Public Overridable Overloads Function getItems() As ABCustomItem()
        Return UnitItemArrayFactory.f_ITEMS
        End Function
    

        Public Overridable Overloads Function getResources() As BasicGameResources()
        Return Me.f_resources
        End Function
    

        Public Overridable Overloads Function indexOf(ByVal basicGameResources_ As BasicGameResources) As Integer
        If True Then
        Dim index As Integer = Me.f_resources.Length - 1
        Do While index >= 0
            If JR.same(Me.f_resources(index), basicGameResources_) Then
                Return index
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Return -1
        End Function

        Private Function jimpl_ItemArraySingletonFactoryInterface_getItems_1() As ABCustomItem() Implements ItemArraySingletonFactoryInterface.getItems
            Return Me.getItems()
        End Function
    End Class

End Namespace

