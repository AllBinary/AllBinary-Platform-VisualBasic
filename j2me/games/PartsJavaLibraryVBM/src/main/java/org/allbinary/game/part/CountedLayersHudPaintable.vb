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

    Public Class CountedLayersHudPaintable
        Implements PaintableInterface, UpdateMyFontInterface
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_partInterfaceArray As PartInterface()
        Public f_countedTotalStringColor As Integer
        Public f_countedPartsBorder As Integer
        Public f_startIndex As Integer
        Public f_dropSize As Integer
        Public f_myFontProcessor As MyFontProcessor
        Public f_height As Integer
        Public Shared f_XXStringWidth As Integer

        Shared Sub New()
            CountedLayersHudPaintable.f_XXStringWidth = 0
        End Sub

        Private Sub jfields_CountedLayersHudPaintable()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
        End Sub
    

        Public Sub New(ByVal partInterfaceArray As PartInterface(), ByVal dropSize As Integer, ByVal startIndex As Integer, ByVal countedTotalStringColor As Integer, ByVal countedPartsBorder As Integer)
            Me.jfields_CountedLayersHudPaintable()
        Me.f_partInterfaceArray = partInterfaceArray
        Me.f_startIndex = startIndex
        Me.f_countedTotalStringColor = countedTotalStringColor
        Me.f_countedPartsBorder = countedPartsBorder
        Me.f_dropSize = dropSize
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_height = font_.getHeight()
        If Me.f_dropSize > font_.getHeight() Then
            Me.f_height = Me.f_dropSize
        End If
        If CountedLayersHudPaintable.f_XXStringWidth = 0 Then
            Dim XXString As String = "XX"
            CountedLayersHudPaintable.f_XXStringWidth = font_.stringWidth(XXString)
        End If
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim lastWidth As Integer = Me.f_displayInfoSingleton.getLastWidth()
        Dim widthEdge As Integer = lastWidth - Me.f_dropSize
        Dim size As Integer = Me.f_partInterfaceArray.Length
        Dim count As Integer = 0
        Dim y As Integer = 0
        Dim countedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = Nothing
        Dim pickedUpLayerInterfaceFactoryInterface_ As PickedUpLayerInterfaceFactoryInterface = Nothing
        Dim layerInterface_ As AllBinaryLayer = Nothing
        Dim charArray As Char() = Nothing
        If True Then
        Dim index As Integer = Me.f_startIndex
        Do While index < size
            countedLayerInterfaceFactory = CType(Me.f_partInterfaceArray(index), CountedLayerInterfaceFactoryPart)
            If countedLayerInterfaceFactory.getTotal() > 0 Then
                pickedUpLayerInterfaceFactoryInterface_ = countedLayerInterfaceFactory.getCountedPickedUpLayerInterfaceFactory()
                layerInterface_ = pickedUpLayerInterfaceFactoryInterface_.getIconLayer()
                y = 40 + (count * Me.f_height)
                layerInterface_.setPosition(widthEdge, y, layerInterface_.getZP())
                layerInterface_.paint(graphics_)
                graphics_.setColor(Me.f_countedTotalStringColor)
                countedLayerInterfaceFactory.paint(graphics_)
                charArray = countedLayerInterfaceFactory.getTotalString()
                graphics_.drawChars(charArray, 0, charArray.Length, widthEdge - countedLayerInterfaceFactory.getXOffset(), y, 0)
                count += 1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If count > 0 Then
            graphics_.setColor(Me.f_countedPartsBorder)
            graphics_.drawRect(lastWidth - (CountedLayersHudPaintable.f_XXStringWidth + Me.f_dropSize), 40, CountedLayersHudPaintable.f_XXStringWidth + Me.f_dropSize, (count * Me.f_height) + 3)
        End If
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

