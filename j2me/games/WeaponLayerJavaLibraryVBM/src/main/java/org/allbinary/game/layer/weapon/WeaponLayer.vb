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

    Public Class WeaponLayer
        Inherits MultiPlayerGameLayer
        Implements TickableInterface
        Public f_animationInterface As Animation
        Public f_initAnimationInterface As Animation
        Public f_destroyedAnimationInterface As Animation
        Public f_sourceLayerInterface As AllBinaryLayer
        Public f_totalDamage As Integer
        Public f_initDamage As Integer
        Public f_destroyed As Boolean
        Public f_scoreableInterface As ScoreableInterface
        Public f_movement As Movement
        Public f_weaponProperties As WeaponProperties
        Public f_multiPlayerType As Integer
        Public f_collidableWeaponBehavior As CollidableWeaponBehavior

        Private Sub jfields_WeaponLayer()
            Me.f_animationInterface = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Me.f_sourceLayerInterface = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
            Me.f_destroyed = True
            Me.f_scoreableInterface = NoScoreable.getInstance()
            Me.f_weaponProperties = WeaponProperties.f_NULL_WEAPON_PROPERTIES
            Me.f_collidableWeaponBehavior = CollidableWeaponBehavior.getNullInstance()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal remoteInfo_ As RemoteInfo, ByVal multiPlayerType As Integer, ByVal movement_ As Movement, ByVal animationInterface_ As Animation, ByVal destroyedAnimationInterface As Animation, ByVal rectangle_ As Rectangle, ByVal viewPosition_ As ViewPositionBase)
            MyBase.New(remoteInfo_, BasicGroupFactory.getInstance().f_NONE_ARRAY, name, rectangle_, viewPosition_)
            Me.jfields_WeaponLayer()
        
        Me.f_initAnimationInterface = animationInterface_
        Me.setAnimationInterface(animationInterface_)
        Me.f_destroyedAnimationInterface = destroyedAnimationInterface
        Me.f_movement = movement_
        Me.f_multiPlayerType = multiPlayerType
        End Sub
    

        Public Overloads Overrides Sub setCollidableInferface(ByVal collidableInferface As CollidableBaseBehavior)
        MyBase.setCollidableInferface(collidableInferface)
        Me.f_collidableWeaponBehavior = CType(Me.getCollidableInferface(), CollidableWeaponBehavior)
        End Sub
    

        Public Overridable Overloads Sub initXYZ(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_x = x
        Me.f_y = y
        Me.f_z = z
        End Sub
    

        Public Overridable Overloads Sub init(ByVal sourceLayerInterface As AllBinaryLayer, ByVal angle As Integer, ByVal otherAngle As Integer, ByVal weaponProperties_ As WeaponProperties, ByVal scoreable_ As ScoreableInterface)
        Me.setWeaponPropertiesP(weaponProperties_)
        Me.setReadyForExplosion(False)
        Me.setAnimationInterface(Me.getInitAnimationInterfaceP())
        Me.setOwnerLayerInterface(sourceLayerInterface)
        Me.f_collidableWeaponBehavior.init(sourceLayerInterface)
        Me.setGroupInterfaces()
        If scoreable_ IsNot Nothing Then
            Me.f_scoreableInterface = scoreable_
        End If
        Me.f_totalDamage = 0
        Me.f_initDamage = weaponProperties_.getDamage()
        Me.setDestroyed(False)
        Me.f_movement.init(weaponProperties_.getSpeed(), angle, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub setGroupInterfaces()
        Dim basicGroupFactory_ As BasicGroupFactory = BasicGroupFactory.getInstance()
        If JR.same(Me.f_sourceLayerInterface.getGroupInterface()(0), basicGroupFactory_.f_ENEMY) Then
            Me.setGroupInterface(basicGroupFactory_.f_ENEMY_ARRAY)
        Else
            Me.setGroupInterface(Me.f_sourceLayerInterface.getGroupInterface())
        End If
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.isExhausted() AndAlso (Not (Me.isDestroyed())) Then
            If Me.isReadyForExplosion() Then
                Dim indexedAnimationInterface_ As IndexedAnimation = CType(Me.getAnimationInterface(), IndexedAnimation)
                Dim currentFrame As Integer = indexedAnimationInterface_.getFrame()
                If currentFrame < (indexedAnimationInterface_.getAnimationSize() - 1) Then
                    indexedAnimationInterface_.nextFrame()
                Else
                    Me.setDestroyed(True)
                End If
            Else
                Dim collidableWeaponBehavior_ As CollidableWeaponBehavior = CType(Me.getCollidableInferface(), CollidableWeaponBehavior)
                If collidableWeaponBehavior_.isCollided() Then
                    Me.setAnimationInterface(Me.f_destroyedAnimationInterface)
                    Me.getMovement().[stop]()
                    Me.setReadyForExplosion(True)
                Else
                    Me.setDestroyed(True)
                End If
            End If
        End If
        Me.f_movement.process(Me)
        Me.f_totalDamage = Me.f_totalDamage + Me.f_weaponProperties.getDissipation()
        End Sub
    

        Public Overloads Overrides Function isDestroyed() As Boolean
        Return Me.f_destroyed
        End Function
    

        Public Overloads Overrides Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        Me.f_totalDamage = Me.f_totalDamage + (damage_ * damage_)
        End Sub
    

        Public Overridable Overloads Sub givePoints(ByVal total As Integer)
        Me.f_scoreableInterface.addPoints(GameConfigurationUtil.getInstance().getCompetitionValue() * total)
        End Sub
    

        Public Overridable Overloads Function isExhausted() As Boolean
        If (Me.f_totalDamage > Me.getInitDamage()) OrElse (Me.f_totalDamage < 0) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Function getDamage(ByVal damageType As Integer) As Integer
        If Not (Me.isExhausted()) Then
            Dim total As Integer = Me.getInitDamage() - Me.f_totalDamage
            Me.givePoints(total)
            Return total
        End If
        Return 0
        End Function
    

        Public Overridable Overloads Sub setDestroyed(ByVal destroyed As Boolean)
        Me.f_destroyed = destroyed
        If Me.isDestroyed() Then
            Me.f_scoreableInterface = NoScoreable.getInstance()
            DestroyedLayerProcessor.getInstance().add(Me)
        End If
        End Sub
    

        Public Overridable Overloads Function getInitDamage() As Integer
        Return Me.f_initDamage
        End Function
    

        Public Overridable Overloads Sub setAnimationInterface(ByVal animationInterface_ As Animation)
        Me.f_animationInterface = animationInterface_
        End Sub
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    

        Public Overridable Overloads Function getInitAnimationInterfaceP() As Animation
        Return Me.f_initAnimationInterface
        End Function
    

        Public Overridable Overloads Sub setInitAnimationInterfaceP(ByVal initAnimationInterface As Animation)
        Me.f_initAnimationInterface = initAnimationInterface
        End Sub
    

        Public Overridable Overloads Function getDestroyedAnimationInterface() As Animation
        Return Me.f_destroyedAnimationInterface
        End Function
    

        Public Overridable Overloads Function getOwnerLayerInterface() As AllBinaryLayer
        Return Me.f_sourceLayerInterface
        End Function
    

        Public Overridable Overloads Sub setOwnerLayerInterface(ByVal sourceLayerInterface As AllBinaryLayer)
        Me.f_sourceLayerInterface = sourceLayerInterface
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Dim viewPosition_ As ViewPositionBase = Me.getViewPosition()
        Me.f_animationInterface.paintXY(graphics_, viewPosition_.getX() - Me.getHalfWidth(), viewPosition_.getY() - Me.getHalfHeight())
        End Sub
    

        Public Overloads Overrides Sub paintThreed(ByVal graphics_ As Graphics)
        Dim viewPosition_ As ViewPositionBase = Me.getViewPosition()
        Me.f_animationInterface.paintThreedXYZ(graphics_, viewPosition_.getX() - Me.getHalfWidth(), viewPosition_.getY() - Me.getHalfHeight(), viewPosition_.getZ() - Me.getHalfDepth())
        End Sub
    

        Public Overridable Overloads Function getMovement() As Movement
        Return Me.f_movement
        End Function
    

        Public Overridable Overloads Sub setMovement(ByVal movement_ As Movement)
        Me.f_movement = movement_
        End Sub
    

        Public Overloads Overrides Function [getType]() As Integer
        Return WeaponLayer.getStaticType()
        End Function
    

        Public Shared Overloads Function getStaticType() As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Function getMultiPlayerType() As Integer
        Return Me.f_multiPlayerType
        End Function
    

        Public Overridable Overloads Sub setWeaponPropertiesP(ByVal weaponProperties_ As WeaponProperties)
        Me.f_weaponProperties = weaponProperties_
        End Sub
    

        Public Overridable Overloads Function getWeaponPropertiesP() As WeaponProperties
        Return Me.f_weaponProperties
        End Function
    

        Public Overloads Overrides Function implmentsTickableInterface() As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Sub [set](ByVal gl_ As GL)
        Me.f_initAnimationInterface.[set](gl_)
        End Sub

        Private Sub jimpl_TickableInterface_processTick_1(ByVal jp0 As AllBinaryLayerManager) Implements TickableInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

