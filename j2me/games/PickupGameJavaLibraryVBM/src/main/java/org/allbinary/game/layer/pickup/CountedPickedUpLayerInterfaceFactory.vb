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

    Public Class CountedPickedUpLayerInterfaceFactory
        Inherits PickedUpLayerInterfaceFactory
        Implements CountedPickedUpLayerInterfaceFactoryInterface
        Public f_id As Integer
        Public Shared f_NULL_COUNTED_PICKUP_LAYER_FACTORY As CountedPickedUpLayerInterfaceFactory

        Shared Sub New()
            CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY = New CountedPickedUpLayerInterfaceFactory(PickedUpLayerTypeFactory.getInstance().f_NONE, IconLayer.f_NULL_ICON_LAYER, NullAnimationFactory.getFactoryInstance().getInstance(0))
        End Sub
    

        Public Sub New(ByVal pickeUpLayerType As PickedUpLayerType, ByVal iconLayer_ As IconLayer, ByVal animationInterface_ As Animation)
            MyBase.New(pickeUpLayerType, iconLayer_, animationInterface_)
        
        Dim list As BasicArrayList = CountedPickedUpLayerInterfaceFactoryPool.getInstance().getList()
        Me.f_id = list.size()
        list.add(Me)
        End Sub
    

        Public Overridable Overloads Function getNextInstance(ByVal hashtable_ As ABHashtable, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As AllBinaryLayer
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function getTotal() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getId() As Integer
        Return Me.f_id
        End Function

        Private Function jimpl_CountedPickedUpLayerInterfaceFactoryInterface_getId_1() As Integer Implements CountedPickedUpLayerInterfaceFactoryInterface.getId
            Return Me.getId()
        End Function

        Private Function jimpl_CountedPickedUpLayerInterfaceFactoryInterface_getTotal_2() As Integer Implements CountedPickedUpLayerInterfaceFactoryInterface.getTotal
            Return Me.getTotal()
        End Function

        Private Function jimpl_PickedUpLayerInterfaceFactoryInterface_getPickedUpLayerType_1() As PickedUpLayerType Implements PickedUpLayerInterfaceFactoryInterface.getPickedUpLayerType
            Return Me.getPickedUpLayerType()
        End Function

        Private Function jimpl_PickedUpLayerInterfaceFactoryInterface_getIconLayer_2() As AllBinaryLayer Implements PickedUpLayerInterfaceFactoryInterface.getIconLayer
            Return Me.getIconLayer()
        End Function

        Private Function jimpl_PickedUpLayerInterfaceFactoryInterface_getAnimationInterface_3() As Animation Implements PickedUpLayerInterfaceFactoryInterface.getAnimationInterface
            Return Me.getAnimationInterface()
        End Function

        Private Function jimpl_LayerInterfaceFactoryInterface_getNextInstance_1(ByVal jp0 As ABHashtable, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) As AllBinaryLayer Implements LayerInterfaceFactoryInterface.getNextInstance
            Return Me.getNextInstance(jp0, jp1, jp2, jp3)
        End Function
    End Class

End Namespace

