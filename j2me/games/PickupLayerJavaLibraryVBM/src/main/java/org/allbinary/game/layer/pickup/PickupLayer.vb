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

    Public Class PickupLayer
        Inherits MultiPlayerGameLayer
        Implements PickedUpLayerInterface, PickupableInterface
        Public f_pickedUpLayerInterfaceFactoryInterface As PickedUpLayerInterfaceFactoryInterface
        Public f_destroyed As Boolean
        Public f_animationInterface As Animation

        Private Sub jfields_PickupLayer()
            Me.f_pickedUpLayerInterfaceFactoryInterface = CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY
            Me.f_animationInterface = NullAnimationFactory.getFactoryInstance().getInstance(0)
        End Sub
    

        Public Sub New(ByVal name As String, ByVal remoteInfo_ As RemoteInfo, ByVal total As Integer, ByVal pickedUpLayerInterfaceFactoryInterface_ As PickedUpLayerInterfaceFactoryInterface, ByVal animationInterface_ As Animation, ByVal rectangle_ As Rectangle, ByVal viewPosition As ViewPositionBase)
            MyBase.New(remoteInfo_, BasicGroupFactory.getInstance().f_NONE_ARRAY, name, rectangle_, viewPosition)
            Me.jfields_PickupLayer()
        
        Me.setCollidableInferface(CollidableAlwaysPickupNeverCollideBehaviorFactory.getInstance().createBehavior())
        Me.setLayerWidth(10)
        Me.setLayerHeight(10)
        Me.init(pickedUpLayerInterfaceFactoryInterface_, animationInterface_)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal pickedUpLayerInterfaceFactoryInterface_ As PickedUpLayerInterfaceFactoryInterface, ByVal animationInterface_ As Animation)
        Me.f_pickedUpLayerInterfaceFactoryInterface = pickedUpLayerInterfaceFactoryInterface_
        Me.f_animationInterface = animationInterface_
        Me.setDestroyed(False)
        End Sub
    

        Public Overridable Overloads Sub initXYZ(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.setPosition(x, y, z)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Dim viewPosition As ViewPositionBase = Me.getViewPosition()
        Dim viewX As Integer = viewPosition.getX()
        Dim viewY As Integer = viewPosition.getY()
        Me.f_animationInterface.paintXY(graphics_, viewX, viewY)
        End Sub
    

        Public Overloads Overrides Sub paintThreed(ByVal graphics_ As Graphics)
        Dim viewPosition As ViewPositionBase = Me.getViewPosition()
        Dim viewX As Integer = viewPosition.getX()
        Dim viewY As Integer = viewPosition.getY()
        Me.f_animationInterface.paintThreedXYZ(graphics_, viewX, viewY, 3)
        End Sub
    

        Public Overridable Overloads Function getPickedUpLayerInterfaceFactoryInterface() As PickedUpLayerInterfaceFactoryInterface
        Return Me.f_pickedUpLayerInterfaceFactoryInterface
        End Function
    

        Public Overridable Overloads Sub setPickedUp()
        Me.setDestroyed(True)
        End Sub
    

        Public Overloads Overrides Function isDestroyed() As Boolean
        Return Me.f_destroyed
        End Function
    

        Public Overridable Overloads Sub setDestroyed(ByVal destroyed As Boolean)
        Me.f_destroyed = destroyed
        If Me.isDestroyed() Then
            DestroyedLayerProcessor.getInstance().add(Me)
        End If
        End Sub
    

        Public Overloads Overrides Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        End Sub
    

        Public Overloads Overrides Function getDamage(ByVal damageType As Integer) As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Sub [set](ByVal gl_ As GL)
        Dim openGLSurfaceChangedInterface_ As OpenGLSurfaceChangedInterface = CType(Me.f_animationInterface, OpenGLSurfaceChangedInterface)
        openGLSurfaceChangedInterface_.[set](gl_)
        End Sub

        Private Function jimpl_PickedUpLayerInterface_getPickedUpLayerInterfaceFactoryInterface_1() As PickedUpLayerInterfaceFactoryInterface Implements PickedUpLayerInterface.getPickedUpLayerInterfaceFactoryInterface
            Return Me.getPickedUpLayerInterfaceFactoryInterface()
        End Function

        Private Sub jimpl_PickedUpLayerInterface_setPickedUp_2() Implements PickedUpLayerInterface.setPickedUp
            Me.setPickedUp()
        End Sub

        Private Function jimpl_LayerInterface_getHeight_1() As Integer Implements LayerInterface.getHeight
            Return Me.getHeight()
        End Function

        Private Function jimpl_LayerInterface_getWidth_2() As Integer Implements LayerInterface.getWidth
            Return Me.getWidth()
        End Function

        Private Function jimpl_LayerInterface_getHalfHeight_3() As Integer Implements LayerInterface.getHalfHeight
            Return Me.getHalfHeight()
        End Function

        Private Function jimpl_LayerInterface_getHalfWidth_4() As Integer Implements LayerInterface.getHalfWidth
            Return Me.getHalfWidth()
        End Function

        Private Function jimpl_LayerInterface_getXP_5() As Integer Implements LayerInterface.getXP
            Return Me.getXP()
        End Function

        Private Function jimpl_LayerInterface_getYP_6() As Integer Implements LayerInterface.getYP
            Return Me.getYP()
        End Function

        Private Function jimpl_LayerInterface_getZP_7() As Integer Implements LayerInterface.getZP
            Return Me.getZP()
        End Function

        Private Function jimpl_LayerInterface_getX2_8() As Integer Implements LayerInterface.getX2
            Return Me.getX2()
        End Function

        Private Function jimpl_LayerInterface_getY2_9() As Integer Implements LayerInterface.getY2
            Return Me.getY2()
        End Function

        Private Function jimpl_LayerInterface_getZ2_10() As Integer Implements LayerInterface.getZ2
            Return Me.getZ2()
        End Function

        Private Function jimpl_LayerInterface_isVisible_11() As Boolean Implements LayerInterface.isVisible
            Return Me.isVisible()
        End Function

        Private Sub jimpl_LayerInterface_moveDXYZ_12(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LayerInterface.moveDXYZ
            Me.moveDXYZ(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_LayerInterface_setVisible_13(ByVal jp0 As Boolean) Implements LayerInterface.setVisible
            Me.setVisible(jp0)
        End Sub

        Private Function jimpl_LayerInterface_implmentsTickableInterface_14() As Boolean Implements LayerInterface.implmentsTickableInterface
            Return Me.implmentsTickableInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsCollidableInterface_15() As Boolean Implements LayerInterface.implmentsCollidableInterface
            Return Me.implmentsCollidableInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsGameInputInterface_16() As Boolean Implements LayerInterface.implmentsGameInputInterface
            Return Me.implmentsGameInputInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsArtificialIntelligenceCompositeInterface_17() As Boolean Implements LayerInterface.implmentsArtificialIntelligenceCompositeInterface
            Return Me.implmentsArtificialIntelligenceCompositeInterface()
        End Function

        Private Function jimpl_LayerInterface_getType_18() As Integer Implements LayerInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Function jimpl_GroupInterfaceCompositeInterface_getGroupInterface_1() As Group() Implements GroupInterfaceCompositeInterface.getGroupInterface
            Return Me.getGroupInterface()
        End Function

        Private Sub jimpl_PositionInterface_setPosition_1(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements PositionInterface.setPosition
            Me.setPosition(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

