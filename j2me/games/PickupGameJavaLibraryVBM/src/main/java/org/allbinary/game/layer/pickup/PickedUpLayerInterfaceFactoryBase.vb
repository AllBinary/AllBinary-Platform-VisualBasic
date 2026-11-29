' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class PickedUpLayerInterfaceFactoryBase
        Implements PickedUpLayerInterfaceFactoryInterface
        Public Shared f_NULL_PICKED_UP_LAYER_FACTORY_BASE As PickedUpLayerInterfaceFactoryBase

        Shared Sub New()
            PickedUpLayerInterfaceFactoryBase.f_NULL_PICKED_UP_LAYER_FACTORY_BASE = New PickedUpLayerInterfaceFactoryBase()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getIconLayer() As AllBinaryLayer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPickedUpLayerType() As PickedUpLayerType
        Throw JR.toThrow(New JRuntimeException())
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
    End Class

End Namespace

