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

    Public Class TechnologyRTSInterfaceImageItem
        Inherits ABCustomImageItem
        Implements UpdateMyFontInterface
        Public f_rtsInterface As RTSInterface
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_LEVEL As String
        Public f_COST As String
        Public f_DOLLAR As String
        Public f_myFontProcessor As MyFontProcessor
        Public f_costString As Char()
        Public f_costLength As Integer
        Public f_levelString As Char()
        Public f_levelLength As Integer
        Public f_adjustedCostLabelY As Integer
        Public f_adjustedCostX As Integer
        Public f_adjustedCostY As Integer
        Public f_adjustedLevelX As Integer
        Public f_adjustedLevelY As Integer

        Private Sub jfields_TechnologyRTSInterfaceImageItem()
            Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(10000)
            Me.f_LEVEL = "Level"
            Me.f_COST = "Cost"
            Me.f_DOLLAR = "$"
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_costString = CharArrayFactory.getInstance().getZeroCharArray()
            Me.f_levelString = CharArrayFactory.getInstance().getZeroCharArray()
        End Sub
    

        Public Sub New(ByVal label As String, ByVal img As Image, ByVal layout_ As Integer, ByVal altText As String, ByVal basicColor_ As BasicColor, ByVal rtsInterface_ As RTSInterface)
            MyBase.New(label, img, layout_, altText, basicColor_, 0)
            Me.jfields_TechnologyRTSInterfaceImageItem()
        
        Me.f_rtsInterface = rtsInterface_
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Dim fontHeight As Integer = font_.getHeight()
        Dim imageHeight As Integer = 0
        Dim image_ As Image = Me.getImage()
        If Not JR.same(image_, NullImage.f_NULL_IMAGE) Then
            imageHeight = image_.getHeight()
        End If
        Me.f_adjustedCostLabelY = ((-(Me.f_yOffset)) + imageHeight) - (3 * fontHeight)
        Me.f_adjustedCostY = ((-(Me.f_yOffset)) + imageHeight) - (2 * fontHeight)
        Me.f_adjustedCostX = 2 + (JString.length(Me.f_DOLLAR) * (fontHeight - 1))
        Me.f_adjustedLevelY = ((-(Me.f_yOffset)) + imageHeight) - fontHeight
        Me.f_adjustedLevelX = 2 + (JString.length(Me.f_LEVEL) * (fontHeight - 1))
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Function getRtsInterface() As RTSInterface
        Return Me.f_rtsInterface
        End Function
    

        Public Overridable Overloads Sub update()
        Me.f_costString = Me.f_primitiveLongUtil.getCharArray(Me.getRtsInterface().getUpgradeCost())
        Me.f_levelString = Me.f_primitiveLongUtil.getCharArray(Me.getRtsInterface().getLevel())
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        MyBase.paintXY(graphics_, x, y)
        Dim xa As Integer = x + 2
        graphics_.drawString(Me.f_COST, xa, y + Me.f_adjustedCostLabelY, 0)
        graphics_.drawString(Me.f_DOLLAR, xa, y + Me.f_adjustedCostY, 0)
        graphics_.drawChars(Me.f_costString, 0, Me.f_costLength, x + Me.f_adjustedCostX, y + Me.f_adjustedCostY, 0)
        graphics_.drawString(Me.f_LEVEL, xa, y + Me.f_adjustedLevelY, 0)
        graphics_.drawChars(Me.f_levelString, 0, Me.f_levelLength, x + Me.f_adjustedLevelX, y + Me.f_adjustedLevelY, 0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

