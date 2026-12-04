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

    Public Class BasicPopupMenuPaintable
        Inherits Paintable
        Implements UpdateMyFontInterface
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_drawStringUtil As DrawVerticalStringUtil
        Public f_label As String
        Public f_foregroundBasicColor As BasicColor
        Public f_myFontProcessor As MyFontProcessor
        Public f_rectangle As Rectangle
        Public f_BORDER As Integer
        Public f_heightOffset As Integer
        Public f_offset As Integer
        Public f_animationInterface As Animation
        Public Const f_NAME As String = "MENU"

        Private Sub jfields_BasicPopupMenuPaintable()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_drawStringUtil = DrawVerticalStringUtil.getInstance()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
        End Sub
    

        Public Sub New(ByVal rectangle_ As Rectangle, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            Me.jfields_BasicPopupMenuPaintable()
        Me.f_foregroundBasicColor = foregroundBasicColor
        Me.f_label = BasicPopupMenuPaintable.f_NAME
        Me.f_rectangle = rectangle_
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
            Me.f_animationInterface = NullAnimationFactory.getFactoryInstance().getInstance(0)
        Else
            Me.f_animationInterface = New RectangleFilledAnimation(Me.f_rectangle.getWidth(), Me.f_rectangle.getHeight(), BasicColorFactory.getInstance().f_TRANSPARENT_GREY)
        End If
        Me.init(rectangle_)
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Dim features_ As Features = Features.getInstance()
        Dim isOpenGL As Boolean = features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)
        Me.f_drawStringUtil.updateMeasurement(graphics_, Me.f_label)
        Dim BORDER As Integer = 0
        If J2MEUtil.isHTML() OrElse isOpenGL Then
            BORDER = MyFontProcessor.defaultCharWidth(font_) \ 2
        ElseIf (AndroidUtil.isAndroid() OrElse J2MEUtil.isJ2SE()) OrElse SWTUtil.f_isSWT Then
            BORDER = MyFontProcessor.defaultCharWidth(font_)
        Else
            BORDER = MyFontProcessor.defaultCharWidth(font_) * 2
        End If
        Me.f_BORDER = BORDER
        Me.f_heightOffset = Me.f_rectangle.getHeight() - (font_.getHeight() * JString.length(BasicPopupMenuPaintable.f_NAME))
        If OpenGLFeatureUtil.getInstance().isAnyThreed() Then
            Me.f_heightOffset = Me.f_heightOffset - (font_.getHeight() + 2)
            If AndroidUtil.isAndroid() Then
                Me.f_heightOffset = font_.getHeight()
            Else
                Me.f_heightOffset = Me.f_heightOffset - (font_.getHeight() + 2)
            End If
        End If
        Me.f_offset = (Me.f_heightOffset >> 1) + (If(SWTJOGLProcessor.getInstance().isJOGL(), 4, 0))
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal rectangle_ As Rectangle)
        Me.f_rectangle = rectangle_
        Dim width As Integer = Me.f_rectangle.getWidth()
        Dim height As Integer = Me.f_rectangle.getHeight()
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
        Else
            Dim rectangleFilledAnimation_ As RectangleFilledAnimation = CType(Me.f_animationInterface, RectangleFilledAnimation)
            rectangleFilledAnimation_.setWidth(width)
            rectangleFilledAnimation_.setHeight(height)
        End If
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim point As GPoint = Me.f_rectangle.getPoint()
        Dim x As Integer = point.getX()
        Dim y As Integer = point.getY()
        Dim width As Integer = Me.f_rectangle.getWidth()
        Dim height As Integer = Me.f_rectangle.getHeight()
        Me.f_animationInterface.paintXY(graphics_, x, y)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.f_foregroundBasicColor)
        Me.f_drawStringUtil.paintVerticle(graphics_, Me.f_label, x + Me.f_BORDER, y + Me.f_offset, 0)
        graphics_.drawRect(x, y, width, height)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

