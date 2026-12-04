' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class SelectionHudPaintable
        Inherits InitUpdatePaintable
        Implements UpdateMyFontInterface
        Public f_y As Integer
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_x As Integer
        Public f_textX As Integer
        Public f_imageX As Integer
        Public f_basicColor As BasicColor
        Public f_color As Integer
        Public f_width As Integer
        Public f_height As Integer
        Public f_name As String
        Public f_animationInterface As Animation
        Public f_backgroundColor As Integer

        Private Sub jfields_SelectionHudPaintable()
            Me.f_y = CommonButtons.getInstance().f_STANDARD_BUTTON_SIZE + 17
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_basicColor = BasicColorFactory.getInstance().f_BLACK
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_animationInterface = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Me.f_backgroundColor = BasicColorFactory.getInstance().f_GREY.intValue()
        End Sub
    

        Public Sub New()
            Me.jfields_SelectionHudPaintable()
        Me.update()
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(10000)
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim commonButtons_ As CommonButtons = CommonButtons.getInstance()
        Dim font_ As Font = graphics_.getFont()
        Me.setHeight(commonButtons_.f_STANDARD_BUTTON_SIZE + font_.getHeight())
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub update()
        Dim commonButtons_ As CommonButtons = CommonButtons.getInstance()
        Dim touchButtonLocationHelper_ As TouchButtonLocationHelper = New TouchButtonLocationHelper()
        Dim displayInfoSingleton_ As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.f_x = commonButtons_.f_STANDARD_BUTTON_SIZE + touchButtonLocationHelper_.getColumnsRemainderHalf()
        Me.f_textX = Me.getX() + 4
        Me.f_width = displayInfoSingleton_.getLastWidth() - (Me.getX() * 2)
        Me.f_imageX = (Me.getWidth() + touchButtonLocationHelper_.getColumnsRemainderHalf()) - 10
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Sub updateSelectionInfo()
        End Sub
    

        Public Overridable Overloads Sub updateInfo()
        End Sub
    

        Public Overridable Overloads Function getPrimitiveLongUtil() As PrimitiveLongUtil
        Return Me.f_primitiveLongUtil
        End Function
    

        Public Overridable Overloads Sub setAnimationInterface(ByVal animationInterface_ As Animation)
        Me.f_animationInterface = animationInterface_
        End Sub
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        Me.setColor(basicColor_.intValue())
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal color As Integer)
        Me.f_color = color
        End Sub
    

        Public Overridable Overloads Function getColor() As Integer
        Return Me.f_color
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Function getX() As Integer
        Return Me.f_x
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        graphics_.setColor(Me.f_backgroundColor)
        graphics_.drawRect(Me.getX(), Me.f_y, Me.getWidth(), Me.getHeight())
        graphics_.setColor(Me.getColor())
        graphics_.drawString(Me.getName(), Me.f_textX, Me.f_y, 0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

