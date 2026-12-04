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

    Public Class FallingPickupLayer
        Inherits PickupLayer
        Implements TickableInterface
        Public Const f_NAME As String = "FallingPickupLayer"
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo)
            MyBase.New(FallingPickupLayer.f_NAME, remoteInfo_, 0, CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY, NullAnimationFactory.getFactoryInstance().getInstance(0), New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 0, 0), ViewPosition.getInstanceD())
        
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Me.setPosition(Me.f_x, Me.f_y + 1, Me.f_z)
        End Sub
    

        Public Overloads Overrides Function implmentsTickableInterface() As Boolean
        Return True
        End Function

        Private Sub jimpl_TickableInterface_processTick_1(ByVal jp0 As AllBinaryLayerManager) Implements TickableInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

