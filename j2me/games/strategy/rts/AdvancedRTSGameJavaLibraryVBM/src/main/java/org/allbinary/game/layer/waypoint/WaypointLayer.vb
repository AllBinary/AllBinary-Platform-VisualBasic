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

    Public Class WaypointLayer
        Inherits AdvancedRTSGameLayer
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal parentLayer As PathFindingLayerInterface, ByVal groupInterface_ As Group(), ByVal rootName As String, ByVal name As String, ByVal animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface, ByVal proceduralAnimationInterfaceFactoryInterface_ As ProceduralAnimationInterfaceFactoryInterface, ByVal rectangle_ As Rectangle, ByVal x As Integer, ByVal y As Integer)
            MyBase.New(remoteInfo_, parentLayer, AdvancedRTSProperties.createProperties(), groupInterface_, rootName, name, New Health(1000), NullRTSFormInputFactory.getInstance(), animationInterfaceFactoryInterface_, animationInterfaceFactoryInterface_, animationInterfaceFactoryInterface_, animationInterfaceFactoryInterface_, animationInterfaceFactoryInterface_, proceduralAnimationInterfaceFactoryInterface_, rectangle_, x, y, New TileLayerPositionIntoViewPosition())
        
        Me.setCollidableInferface(New CollidableWaypointBehavior(True))
        Me.getWaypointBehavior().setWaypoint(New Waypoint(Me, AttackSound.getInstance()))
        Me.setAnimationInterface(Me.f_indexedButShouldBeRotationAnimationInterface)
        End Sub
    

        Public Overloads Overrides Sub construct(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        Me.f_percentCompleteP = 100
        Me.initVisibility(rtsPlayerLayerInterface_)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        If Me.isVisible() Then
            MyBase.paint(graphics_)
        End If
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Try
            Me.f_indexedButShouldBeRotationAnimationInterface.nextFrame()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processTick", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        End Sub
    

        Public Overloads Overrides Function getDamage(ByVal damageType As Integer) As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        MyBase.setDestroyed(destroyed)
        If Me.isDestroyed() Then
            WaypointCellPositionHistory.getInstance().removeLayer(Me)
        End If
        End Sub
    

        Public Overloads Overrides Function [getType]() As Integer
        Return WaypointLayer.getStaticType()
        End Function
    

        Public Shared Overloads Function getStaticType() As Integer
        Return 4
        End Function
    

        Public Overloads Overrides Function isSelfUpgradeable() As Boolean
        Return False
        End Function
    End Class

End Namespace

