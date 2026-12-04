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

    Public Class BasicWeaponPart
        Implements PartInterface, SalvoInterface
        Public f_animationInterface As Animation
        Public f_ownerLayerInterface As AllBinaryLayer
        Public f_weaponProperties As WeaponProperties
        Public f_scoreableInterface As ScoreableInterface
        Public f_relativeRelationship As RelativeRelationship
        Public Shared f_NULL_BASIC_WEAPON_PART As BasicWeaponPart

        Shared Sub New()
            BasicWeaponPart.f_NULL_BASIC_WEAPON_PART = BasicWeaponPart.createBasicWeaponPart(NullAnimationFactory.getFactoryInstance().getInstance(0))
        End Sub

        Private Sub jfields_BasicWeaponPart()
            Me.f_animationInterface = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Me.f_ownerLayerInterface = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
            Me.f_weaponProperties = WeaponProperties.f_NULL_WEAPON_PROPERTIES
            Me.f_scoreableInterface = NoScoreable.getInstance()
            Me.f_relativeRelationship = RelativeRelationship.f_NULL_RELATIVE_RELATIONSHIP
        End Sub
    

        Public Shared Overloads Function createBasicWeaponPart(ByVal animationInterface_ As Animation) As BasicWeaponPart
        Return New BasicWeaponPart(animationInterface_, AllBinaryLayer.f_NULL_ALLBINARY_LAYER, WeaponProperties.f_NULL_WEAPON_PROPERTIES, NoScoreable.getInstance(), RelativeRelationship.f_NULL_RELATIVE_RELATIONSHIP)
        End Function
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface, ByVal relativeRelationship_ As RelativeRelationship)
            Me.jfields_BasicWeaponPart()
        Me.init(sourceLayerInterface, weaponProperties_, scoreableInterface_, relativeRelationship_)
        Me.setAnimationInterface(animationInterface_)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface, ByVal relativeRelationship_ As RelativeRelationship)
        Me.setOwnerLayerInterface(sourceLayerInterface)
        Me.setWeaponProperties(weaponProperties_)
        Me.f_scoreableInterface = scoreableInterface_
        Me.f_relativeRelationship = relativeRelationship_
        End Sub
    

        Public Overridable Overloads Sub process(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short)
        Me.processScore(allbinaryLayerManager_, angle, otherAngle, Me.getWeaponProperties(), Me.f_scoreableInterface)
        End Sub
    

        Public Overridable Overloads Sub processScore(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface)
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function getOwnerLayerInterface() As AllBinaryLayer
        Return Me.f_ownerLayerInterface
        End Function
    

        Public Overridable Overloads Sub setOwnerLayerInterface(ByVal ownerLayerInterface As AllBinaryLayer)
        Me.f_ownerLayerInterface = ownerLayerInterface
        End Sub
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    

        Public Overridable Overloads Sub setAnimationInterface(ByVal animationInterface_ As Animation)
        Me.f_animationInterface = animationInterface_
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Dim viewPosition As ViewPositionBase = Me.getOwnerLayerInterface().getViewPosition()
        Dim viewX As Integer = viewPosition.getX()
        Dim viewY As Integer = viewPosition.getY()
        Me.f_animationInterface.paintXY(graphics_, viewX, viewY)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getWeaponProperties() As WeaponProperties
        Return Me.f_weaponProperties
        End Function
    

        Public Overridable Overloads Sub setWeaponProperties(ByVal weaponProperties_ As WeaponProperties)
        Me.f_weaponProperties = weaponProperties_
        End Sub

        Private Sub jimpl_SalvoInterface_process_1(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As Short, ByVal jp2 As Short) Implements SalvoInterface.process
            Me.process(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_SalvoInterface_processScore_2(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As Short, ByVal jp2 As Short, ByVal jp3 As WeaponProperties, ByVal jp4 As ScoreableInterface) Implements SalvoInterface.processScore
            Me.processScore(jp0, jp1, jp2, jp3, jp4)
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Function jimpl_AnimationInterfaceCompositeInterface_getAnimationInterface_1() As Animation Implements AnimationInterfaceCompositeInterface.getAnimationInterface
            Return Me.getAnimationInterface()
        End Function
    End Class

End Namespace

