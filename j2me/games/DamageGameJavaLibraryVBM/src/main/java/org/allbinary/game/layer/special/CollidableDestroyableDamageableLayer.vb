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

    Public Class CollidableDestroyableDamageableLayer
        Inherits CollidableCompositeLayer
        Implements DestroyableInterface, DamageableInterface, PickupCompositeInterface, SpecialGameInputInterface
        Public f_groupInterface As Group()
        Public f_readyForExplosion_u2 As Boolean
        Public f_initWidth As Integer
        Public f_initHeight As Integer
        Public f_initX As Integer
        Public f_initY As Integer
        Public f_initZ As Integer
        Public f_partInterfaceArrayP As PartInterface()
        Public f_pickupBehavior As PickupBehavior
        Public f_allBinaryGameLayerManagerP As AllBinaryGameLayerManager
        Public f_isDraggable As Boolean
        Public f_isDragged As Boolean
        Public f_isDropped As Boolean
        Public Shared f_NULL_COLLIDABLE_DESTROYABLE_DAMAGE_LAYER As Object
        Public Const f_READYFOREXPLOSION_u17 As String = "ReadyForExplosion: "

        Shared Sub New()
            CollidableDestroyableDamageableLayer.f_NULL_COLLIDABLE_DESTROYABLE_DAMAGE_LAYER = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_CollidableDestroyableDamageableLayer()
            Me.f_partInterfaceArrayP = PartInterfaceUtil.getZeroArray()
            Me.f_allBinaryGameLayerManagerP = AllBinaryGameLayerManager.getNullInstance()
            Me.f_isDraggable = False
            Me.f_isDragged = False
            Me.f_isDropped = False
        End Sub
    

        Public Shared Overloads Function getNullInstance() As CollidableDestroyableDamageableLayer
        If JR.same(CollidableDestroyableDamageableLayer.f_NULL_COLLIDABLE_DESTROYABLE_DAMAGE_LAYER, NullUtil.getInstance().f_NULL_OBJECT) Then
            CollidableDestroyableDamageableLayer.f_NULL_COLLIDABLE_DESTROYABLE_DAMAGE_LAYER = New CollidableDestroyableDamageableLayer(BasicGroupFactory.getInstance().f_NONE_ARRAY, StringUtil.getInstance().f_EMPTY_STRING, RectangleFactory.f_SINGLETON, ViewPositionBase.f_NULL_VIEW_POSITION)
        End If
        Return CType(CollidableDestroyableDamageableLayer.f_NULL_COLLIDABLE_DESTROYABLE_DAMAGE_LAYER, CollidableDestroyableDamageableLayer)
        End Function
    

        Public Sub New(ByVal groupInterface_ As Group(), ByVal name As String, ByVal layerInfo As Rectangle, ByVal viewPosition As ViewPositionBase)
            MyBase.New(name, layerInfo, viewPosition, CollidableNeverCollideBehaviorFactory.getInstance())
            Me.jfields_CollidableDestroyableDamageableLayer()
        
        Me.f_initWidth = layerInfo.getWidth()
        Me.f_initHeight = layerInfo.getHeight()
        Me.f_groupInterface = groupInterface_
        Me.f_pickupBehavior = PickupBehavior.getNullInstance()
        End Sub
    

        Public Overridable Overloads Sub initPosition()
        Me.setPosition(Me.f_initX, Me.f_initY, Me.f_initZ)
        End Sub
    

        Public Overridable Overloads Sub initPositionXYZ(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_initX = x
        Me.f_initY = y
        Me.f_initZ = z
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function getDamage(ByVal damageType As Integer) As Integer
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function isDestroyed() As Boolean
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overloads Overrides Function getGroupInterface() As Group()
        Return Me.f_groupInterface
        End Function
    

        Public Overridable Overloads Sub setGroupInterface(ByVal teamInterface As Group())
        Me.f_groupInterface = teamInterface
        End Sub
    

        Public Overridable Overloads Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        Me.f_allBinaryGameLayerManagerP = allBinaryGameLayerManager_
        If Me.f_allBinaryGameLayerManagerP Is Nothing Then
            Throw JR.toThrow(New JRuntimeException())
        End If
        End Sub
    

        Public Overloads Function isReadyForExplosion() As Boolean
        Return Me.f_readyForExplosion_u2
        End Function
    

        Public Overloads Sub setReadyForExplosion(ByVal isReadyForExplosion As Boolean)
        Me.f_readyForExplosion_u2 = isReadyForExplosion
        End Sub
    

        Public Overridable Overloads Function getInitWidth() As Integer
        Return Me.f_initWidth
        End Function
    

        Public Overridable Overloads Function getInitHeight() As Integer
        Return Me.f_initHeight
        End Function
    

        Public Overridable Overloads Function getInitX() As Integer
        Return Me.f_initX
        End Function
    

        Public Overridable Overloads Function getInitY() As Integer
        Return Me.f_initY
        End Function
    

        Public Overridable Overloads Sub up()
        End Sub
    

        Public Overridable Overloads Sub down()
        End Sub
    

        Public Overridable Overloads Sub right()
        End Sub
    

        Public Overridable Overloads Sub left()
        End Sub
    

        Public Overridable Overloads Sub strafeLeft()
        End Sub
    

        Public Overridable Overloads Sub strafeRight()
        End Sub
    

        Public Overridable Overloads Sub fire(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special1(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special2(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special3(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special4(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special5(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub upAnalog(ByVal yAnalogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub downAnalog(ByVal yAnalogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub rightAnalog(ByVal xAnalogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub leftAnalog(ByVal xAnalogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub rightTrigger(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent, ByVal xAnalogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub leftTrigger(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent, ByVal xAnalogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub onDestroyed(ByVal destroyedEvent_ As DestroyedEvent)
        End Sub
    

        Public Overridable Overloads Function getPickupBehavior() As PickupBehavior
        Return Me.f_pickupBehavior
        End Function
    

        Public Overridable Overloads Sub setPickupBehavior(ByVal pickupBehavior_ As PickupBehavior)
        Me.f_pickupBehavior = pickupBehavior_
        End Sub
    

        Public Overridable Overloads Sub addPart(ByVal pickedUpLayerInterfaceFactoryInterface_ As PickedUpLayerInterfaceFactoryInterface)
        End Sub
    

        Public Overridable Overloads Sub setPartInterfaceArray(ByVal partInterfaceArray As PartInterface())
        Me.f_partInterfaceArrayP = partInterfaceArray
        End Sub
    

        Public Overridable Overloads Function getPartInterfaceArray() As PartInterface()
        Return Me.f_partInterfaceArrayP
        End Function
    

        Public Overloads Overrides Sub toStringAppend(ByVal stringBuffer As StringMaker)
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim positionStrings_ As PositionStrings = PositionStrings.getInstance()
        MyBase.toStringAppend(stringBuffer)
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        Dim groupInterfaceArray As Group() = Me.getGroupInterface()
        Dim size As Integer = groupInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            stringBuffer.append(JR.toString(groupInterfaceArray(index)))
            stringBuffer.append(commonSeps_.f_COMMA)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim pickupBehavior_ As PickupBehavior = Me.getPickupBehavior()
        If pickupBehavior_ IsNot Nothing Then
            stringBuffer.append(commonSeps_.f_NEW_LINE)
            stringBuffer.append(JR.toString(pickupBehavior_))
        End If
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(CollidableDestroyableDamageableLayer.f_READYFOREXPLOSION_u17)
        stringBuffer.appendboolean(Me.f_readyForExplosion_u2)
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(Me.f_commonStrings.f_INIT)
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_X_LABEL)
        stringBuffer.appendint(Me.f_initX)
        stringBuffer.append(positionStrings_.f_Y_LABEL)
        stringBuffer.appendint(Me.f_initX)
        stringBuffer.append(positionStrings_.f_Z_LABEL)
        stringBuffer.appendint(Me.f_initZ)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Me.toStringAppend(stringBuffer)
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_DestroyableInterface_isDestroyed_1() As Boolean Implements DestroyableInterface.isDestroyed
            Return Me.isDestroyed()
        End Function

        Private Sub jimpl_DamageableInterface_damage_1(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements DamageableInterface.damage
            Me.damage(jp0, jp1)
        End Sub

        Private Function jimpl_DamageableInterface_getDamage_2(ByVal jp0 As Integer) As Integer Implements DamageableInterface.getDamage
            Return Me.getDamage(jp0)
        End Function

        Private Function jimpl_PickupCompositeInterface_getPickupBehavior_1() As PickupBehavior Implements PickupCompositeInterface.getPickupBehavior
            Return Me.getPickupBehavior()
        End Function

        Private Sub jimpl_PickupCompositeInterface_setPickupBehavior_2(ByVal jp0 As PickupBehavior) Implements PickupCompositeInterface.setPickupBehavior
            Me.setPickupBehavior(jp0)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_up_1() Implements SpecialGameInputInterface.up
            Me.up()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_down_2() Implements SpecialGameInputInterface.down
            Me.down()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_right_3() Implements SpecialGameInputInterface.right
            Me.right()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_left_4() Implements SpecialGameInputInterface.left
            Me.left()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_strafeLeft_5() Implements SpecialGameInputInterface.strafeLeft
            Me.strafeLeft()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_strafeRight_6() Implements SpecialGameInputInterface.strafeRight
            Me.strafeRight()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_fire_7(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.fire
            Me.fire(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special1_8(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special1
            Me.special1(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special2_9(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special2
            Me.special2(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special3_10(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special3
            Me.special3(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special4_11(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special4
            Me.special4(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special5_12(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special5
            Me.special5(jp0, jp1)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub
    End Class

End Namespace

