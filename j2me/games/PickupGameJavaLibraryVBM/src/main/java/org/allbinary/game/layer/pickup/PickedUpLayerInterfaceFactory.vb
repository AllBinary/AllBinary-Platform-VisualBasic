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

    Public Class PickedUpLayerInterfaceFactory
        Inherits PickedUpLayerInterfaceFactoryBase
        Public f_pickedUpLayerType As PickedUpLayerType
        Public f_iconLayer As IconLayer
        Public f_animationInterface As Animation
    

        Public Sub New(ByVal pickeUpLayerType As PickedUpLayerType, ByVal iconLayer_ As IconLayer, ByVal animationInterface_ As Animation)
        Me.f_pickedUpLayerType = pickeUpLayerType
        Me.f_animationInterface = animationInterface_
        Me.f_iconLayer = iconLayer_
        End Sub
    

        Public Overloads Overrides Function getIconLayer() As AllBinaryLayer
        Return Me.f_iconLayer
        End Function
    

        Public Overloads Overrides Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    

        Public Overloads Overrides Function getPickedUpLayerType() As PickedUpLayerType
        Return Me.f_pickedUpLayerType
        End Function
    End Class

End Namespace

