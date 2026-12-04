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

    Public Class CommandCurrentSelectionForm
        Inherits ScrollCurrentSelectionForm
        Implements UpdateMyFontInterface
        Public f_selectedAnimationArray As Animation()
        Public f_unSelectedAnimationArray As Animation()

        Private Sub jfields_CommandCurrentSelectionForm()
            Me.f_selectedAnimationArray = New Animation((16) - 1) {}
            Me.f_unSelectedAnimationArray = New Animation((16) - 1) {}
        End Sub
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal border As Integer, ByVal moveForSmallScreen As Boolean, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, items, ItemPaintableFactory.getInstance(), border, -3, moveForSmallScreen, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_CommandCurrentSelectionForm()
        
        Me.initAnimations()
        Me.addAll(items)
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Me.updateAll(graphics_, Me.getAllitems())
        MyBase.updateMeasurement(graphics_)
        End Sub
    

        Public Overloads Sub initAnimations()
        Dim nullAnimation As Animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        If True Then
        Dim index As Integer = Me.f_selectedAnimationArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_selectedAnimationArray(index) = nullAnimation
        jcontinue1:
        Loop
        End If
        jbreak1:
        If True Then
        Dim index As Integer = Me.f_unSelectedAnimationArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_unSelectedAnimationArray(index) = nullAnimation
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Sub addAll(ByVal items As ABCustomItem())
        If True Then
        Dim index As Integer = items.Length
        Do While (JR.preDec(index)) >= 0
            Me.addAt(index, items(index))
        jcontinue3:
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Sub addAt(ByVal index As Integer, ByVal item_ As ABCustomItem)
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Dim buttonColor As BasicColor = basicColorFactory_.f_TRANSPARENT_GREY
        Dim selectedButtonColor As BasicColor = basicColorFactory_.f_TRANSPARENT_RED
        Dim width As Integer = item_.getMinimumWidth()
        Dim height As Integer = item_.getMinimumHeight()
        Dim adjustedBorder As Integer = 3
        Dim offset As Integer = -((Me.f_halfBorder + adjustedBorder))
        Dim rectWidth As Integer = (width + Me.f_border) - adjustedBorder
        Dim rectHeight As Integer = (height + Me.f_border) - adjustedBorder
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
            Me.f_selectedAnimationArray(index) = New RectangleAdjustedAnimation(rectWidth, rectHeight, offset, offset, selectedButtonColor)
        Else
            Me.f_selectedAnimationArray(index) = New RectangleFilledAdjustedAnimation(rectWidth, rectHeight, offset, offset, selectedButtonColor)
        End If
        adjustedBorder = 4
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
            Me.f_unSelectedAnimationArray(index) = New RectangleAdjustedAnimation(rectWidth, rectHeight, offset, offset, buttonColor)
        Else
            Me.f_unSelectedAnimationArray(index) = New RectangleFilledAdjustedAnimation(rectWidth, rectHeight, offset, offset, buttonColor)
        End If
        End Sub
    

        Public Overloads Sub updateAll(ByVal graphics_ As Graphics, ByVal items As ABCustomItem())
        If True Then
        Dim index As Integer = items.Length
        Do While (JR.preDec(index)) >= 0
            items(index).preMeasurement(graphics_)
            Me.updateAt(index, items(index))
        jcontinue4:
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overloads Sub updateAt(ByVal index As Integer, ByVal item_ As ABCustomItem)
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Dim buttonColor As BasicColor = basicColorFactory_.f_TRANSPARENT_GREY
        Dim selectedButtonColor As BasicColor = basicColorFactory_.f_TRANSPARENT_RED
        Dim width As Integer = item_.getMinimumWidth()
        Dim height As Integer = item_.getMinimumHeight()
        Dim adjustedBorder As Integer = 3
        Dim offset As Integer = -((Me.f_halfBorder + adjustedBorder))
        Dim rectWidth As Integer = (width + Me.f_border) - adjustedBorder
        Dim rectHeight As Integer = (height + Me.f_border) - adjustedBorder
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
            Dim rectangleAdjustedAnimation_ As RectangleAdjustedAnimation = CType(Me.f_selectedAnimationArray(index), RectangleAdjustedAnimation)
            rectangleAdjustedAnimation_.setWidth(rectWidth)
            rectangleAdjustedAnimation_.setHeight(rectHeight)
            rectangleAdjustedAnimation_.setOffsetX(offset)
            rectangleAdjustedAnimation_.setOffsetY(offset)
            rectangleAdjustedAnimation_.setBasicColorP(selectedButtonColor)
        Else
            Dim rectangleAdjustedAnimation_ As RectangleFilledAdjustedAnimation = CType(Me.f_selectedAnimationArray(index), RectangleFilledAdjustedAnimation)
            rectangleAdjustedAnimation_.setWidth(rectWidth)
            rectangleAdjustedAnimation_.setHeight(rectHeight)
            rectangleAdjustedAnimation_.setOffsetX(offset)
            rectangleAdjustedAnimation_.setOffsetY(offset)
            rectangleAdjustedAnimation_.setBasicColorP(selectedButtonColor)
        End If
        adjustedBorder = 4
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
            Dim rectangleAdjustedAnimation_ As RectangleAdjustedAnimation = CType(Me.f_unSelectedAnimationArray(index), RectangleAdjustedAnimation)
            rectangleAdjustedAnimation_.setWidth(rectWidth)
            rectangleAdjustedAnimation_.setHeight(rectHeight)
            rectangleAdjustedAnimation_.setOffsetX(offset)
            rectangleAdjustedAnimation_.setOffsetY(offset)
            rectangleAdjustedAnimation_.setBasicColorP(buttonColor)
        Else
            Dim rectangleAdjustedAnimation_ As RectangleFilledAdjustedAnimation = CType(Me.f_unSelectedAnimationArray(index), RectangleFilledAdjustedAnimation)
            rectangleAdjustedAnimation_.setWidth(rectWidth)
            rectangleAdjustedAnimation_.setHeight(rectHeight)
            rectangleAdjustedAnimation_.setOffsetX(offset)
            rectangleAdjustedAnimation_.setOffsetY(offset)
            rectangleAdjustedAnimation_.setBasicColorP(buttonColor)
        End If
        End Sub
    

        Public Overridable Overloads Function getSelectedCommand() As Command
        Dim index As Integer = MyBase.getSelectedIndex()
        Dim commandTextItem_ As CommandTextItem = CType(Me.[get](index), CommandTextItem)
        Return commandTextItem_.getCommand()
        End Function
    

        Public Overloads Overrides Function append(ByVal item_ As ABCustomItem) As Integer
        Dim result As Integer = MyBase.append(item_)
        Me.addAt(result, item_)
        Return result
        End Function
    

        Public Overloads Overrides Sub delete(ByVal itemNum As Integer)
        MyBase.delete(itemNum)
        End Sub
    

        Public Overloads Overrides Sub deleteAll()
        Me.initAnimations()
        MyBase.deleteAll()
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal itemNum As Integer, ByVal item_ As ABCustomItem)
        MyBase.insert(itemNum, item_)
        End Sub
    

        Public Overloads Overrides Sub [set](ByVal itemNum As Integer, ByVal item_ As ABCustomItem)
        MyBase.[set](itemNum, item_)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        MyBase.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Function paintItem(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item_ As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        Me.f_selectedAnimationArray(index).paintXY(graphics_, x, y)
        Return MyBase.paintItem(graphics_, index, item_, x, y)
        End Function
    

        Public Overloads Overrides Function paintUnselectedItem(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item_ As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        Me.f_unSelectedAnimationArray(index).paintXY(graphics_, x, y)
        Return MyBase.paintUnselectedItem(graphics_, index, item_, x, y)
        End Function

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

