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

    Public Class CountedLayerInterfaceFactoryPart
        Implements PartInterface, UpdateMyFontInterface
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_animationInterface As Animation
        Public f_total As Integer
        Public f_totalString As Char()
        Public f_xOffset As Integer
        Public f_countedPickedUpLayerInterfaceFactory As CountedPickedUpLayerInterfaceFactory
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public Shared f_NULL_COUNTED_LAYER_INTERFACE_FACTORY As CountedLayerInterfaceFactoryPart

        Shared Sub New()
            CountedLayerInterfaceFactoryPart.f_NULL_COUNTED_LAYER_INTERFACE_FACTORY = New CountedLayerInterfaceFactoryPart(0, CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY)
        End Sub

        Private Sub jfields_CountedLayerInterfaceFactoryPart()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_animationInterface = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Me.f_totalString = NullUtil.getInstance().f_NULL_CHAR_ARRAY
            Me.f_countedPickedUpLayerInterfaceFactory = CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY
        End Sub
    

        Public Sub New(ByVal total As Integer, ByVal countedPickedUpLayerInterfaceFactory_ As CountedPickedUpLayerInterfaceFactory)
            Me.jfields_CountedLayerInterfaceFactoryPart()
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(1000)
        Me.init(total, countedPickedUpLayerInterfaceFactory_)
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.setXOffset(font_.charsWidth(Me.f_totalString, 0, Me.f_primitiveLongUtil.getCurrentTotalDigits()) + (font_.getSize() >> 1))
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Sub init(ByVal total As Integer, ByVal countedPickedUpLayerInterfaceFactory_ As CountedPickedUpLayerInterfaceFactory)
        Me.setCountedPickedUpLayerInterfaceFactory(countedPickedUpLayerInterfaceFactory_)
        Me.f_total = total
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashtable_ As ABHashtable, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As AllBinaryLayer
        If Me.f_total > 0 Then
            Me.setTotal(Me.f_total - 1)
            Return Me.getCountedPickedUpLayerInterfaceFactory().getNextInstance(hashtable_, x, y, z)
        Else
            Throw JR.toThrow(New JException("No more left. Could use a listener to automatically remove"))
        End If
        End Function
    

        Public Overridable Overloads Function getTotal() As Integer
        Return Me.f_total
        End Function
    

        Public Overridable Overloads Sub setTotal(ByVal total As Integer)
        Me.f_total = total
        Me.f_totalString = Me.f_primitiveLongUtil.getCharArray(total)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    

        Public Overridable Overloads Sub setAnimationInterface(ByVal animationInterface_ As Animation)
        Me.f_animationInterface = animationInterface_
        End Sub
    

        Public Overridable Overloads Function getXOffset() As Integer
        Return Me.f_xOffset
        End Function
    

        Public Overloads Sub setXOffset(ByVal totalStringWidth As Integer)
        Me.f_xOffset = totalStringWidth
        End Sub
    

        Public Overridable Overloads Function getTotalString() As Char()
        Return Me.f_totalString
        End Function
    

        Public Overridable Overloads Function getCountedPickedUpLayerInterfaceFactory() As CountedPickedUpLayerInterfaceFactory
        Return Me.f_countedPickedUpLayerInterfaceFactory
        End Function
    

        Public Overridable Overloads Sub setCountedPickedUpLayerInterfaceFactory(ByVal countedPickedUpLayerInterfaceFactory_ As CountedPickedUpLayerInterfaceFactory)
        Me.f_countedPickedUpLayerInterfaceFactory = countedPickedUpLayerInterfaceFactory_
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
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

