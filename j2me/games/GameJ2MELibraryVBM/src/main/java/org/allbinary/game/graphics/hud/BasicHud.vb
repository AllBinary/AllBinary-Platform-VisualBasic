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

    Public Class BasicHud
        Implements UpdateMyFontInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_canvasStrings As CanvasStrings
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_displayInfo As DisplayInfoSingleton
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_location As Integer
        Public f_direction As Integer
        Public f_bufferZone As Integer
        Public f_bufferZoneY As Integer
        Public f_hudGraphicsPosition As HudGraphicsPosition
        Public f_x As Integer
        Public f_y As Integer
        Public f_basicColor As BasicColor
        Public f_color As Integer
        Public f_updateMaxWidth As Integer
        Public f_updateMaxHeight As Integer
        Public f_offsetY As Integer

        Private Sub jfields_BasicHud()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_canvasStrings = CanvasStrings.getInstance()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_hudGraphicsPosition = HudGraphicsPosition.f_NULL_HUD_GRAPHICS_POSITION
            Me.f_basicColor = BasicColorFactory.getInstance().f_BLACK
        End Sub
    

        Public Sub New(ByVal location As Integer, ByVal direction As Integer, ByVal bufferZone As Integer, ByVal basicColor_ As BasicColor)
            Me.jfields_BasicHud()
        Me.setLocation(location)
        Me.setDirection(direction)
        Me.setBufferZone(bufferZone)
        Me.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().f_displayChangeEvent)
        Me.setBasicColorP(basicColor_)
        Me.f_color = basicColor_.intValue()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Try
            Me.f_hudGraphicsPosition = Me.getHudGraphicsPositionWH(Me.f_displayInfo.getLastWidth(), Me.f_displayInfo.getLastHeight(), Me.f_updateMaxWidth, Me.f_updateMaxHeight)
            Me.f_x = Me.f_hudGraphicsPosition.getPoint().getX()
            Me.setY(Me.f_hudGraphicsPosition.getPoint().getY())
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT, e)
            Else
                Throw
            End If
        End Try
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Function getLocation() As Integer
        Return Me.f_location
        End Function
    

        Public Overridable Overloads Function getDirection() As Integer
        Return Me.f_direction
        End Function
    

        Public Overridable Overloads Function getHudGraphicsPositionWH(ByVal width As Integer, ByVal height As Integer, ByVal maxWidth As Integer, ByVal maxHeight As Integer) As HudGraphicsPosition
        Dim x As Integer = 0
        Dim y As Integer = 0
        Dim anchor_ As Integer = 0
        Dim basicHudFactory_ As BasicHudFactory = BasicHudFactory.getInstance()
        If basicHudFactory_.f_BOTTOMLEFT = Me.getLocation() Then
            x = Me.f_bufferZone + 2
            y = (height - maxHeight) - Me.f_bufferZone
            anchor_ = Graphics.f_BOTTOM And Graphics.f_LEFT
        ElseIf basicHudFactory_.f_BOTTOMRIGHT = Me.getLocation() Then
            x = width - maxWidth
            y = (height - maxHeight) - Me.f_bufferZone
            anchor_ = Graphics.f_BOTTOM And Graphics.f_RIGHT
        ElseIf basicHudFactory_.f_TOPLEFT = Me.getLocation() Then
            x = Me.f_bufferZone + 2
            y = Me.f_bufferZoneY
            anchor_ = Anchor.f_TOP_LEFT
        ElseIf basicHudFactory_.f_TOPRIGHT = Me.getLocation() Then
            x = width - maxWidth
            y = Me.f_bufferZoneY
            anchor_ = Graphics.f_TOP And Graphics.f_RIGHT
        ElseIf basicHudFactory_.f_TOPCENTER = Me.getLocation() Then
            x = ((width - maxWidth) \ 2)
            y = Me.f_bufferZoneY
            anchor_ = Graphics.f_TOP And Graphics.f_HCENTER
        ElseIf basicHudFactory_.f_BOTTOMCENTER = Me.getLocation() Then
            x = ((width - maxWidth) \ 2)
            y = (height - maxHeight) - Me.f_bufferZone
            anchor_ = Graphics.f_BOTTOM And Graphics.f_HCENTER
        ElseIf basicHudFactory_.f_ABSOLUTE = Me.getLocation() Then
            x = maxHeight
            y = maxWidth
            anchor_ = 0
        End If
        Return New HudGraphicsPosition(Me.getPoint(x, y), anchor_)
        End Function
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Function getPoint(ByVal x As Integer, ByVal y As Integer) As GPoint
        Return PointFactory.getInstance().createXY(x, y)
        End Function
    

        Public Overridable Overloads Function getBufferZone() As Integer
        Return Me.f_bufferZone
        End Function
    

        Public Overridable Overloads Sub setBufferZone(ByVal bufferZone As Integer)
        Me.f_bufferZone = bufferZone
        If J2MEUtil.isHTML() Then
            Me.f_bufferZoneY = Me.f_bufferZone
        Else
            Me.f_bufferZoneY = Me.f_bufferZone + 5
        End If
        End Sub
    

        Public Overridable Overloads Sub setLocation(ByVal location As Integer)
        Me.f_location = location
        End Sub
    

        Public Overridable Overloads Sub setDirection(ByVal direction As Integer)
        Me.f_direction = direction
        End Sub
    

        Public Overridable Overloads Function getHudGraphicsPosition() As HudGraphicsPosition
        Return Me.f_hudGraphicsPosition
        End Function
    

        Public Overridable Overloads Function getColor() As Integer
        Return Me.f_color
        End Function
    

        Public Overridable Overloads Function getX() As Integer
        Return Me.f_x
        End Function
    

        Public Overridable Overloads Sub setX(ByVal x As Integer)
        Me.f_x = x
        End Sub
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Sub setY(ByVal y As Integer)
        Me.f_y = y
        End Sub
    

        Public Overridable Overloads Function getY() As Integer
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Sub paintSSO(ByVal graphics_ As Graphics, ByVal string_ As String, ByVal string2 As String, ByVal offset As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.getBasicColorP())
        graphics_.drawString(string_, Me.f_x, Me.getY(), Me.f_hudGraphicsPosition.getAnchor())
        graphics_.drawString(string2, Me.f_x + offset, Me.getY(), Me.f_hudGraphicsPosition.getAnchor())
        End Sub
    

        Public Overridable Overloads Sub paintSSOO(ByVal graphics_ As Graphics, ByVal string_ As String, ByVal string2 As String, ByVal offset As Integer, ByVal offset2 As Integer)
        Me.f_myFontProcessor.process(graphics_)
        graphics_.setColor(Me.getColor())
        graphics_.drawString(string_, Me.f_x + offset, Me.getY(), Me.f_hudGraphicsPosition.getAnchor())
        graphics_.drawString(string2, Me.f_x + offset2, Me.getY(), Me.f_hudGraphicsPosition.getAnchor())
        End Sub
    

        Public Overridable Overloads Sub paintDXY(ByVal graphics_ As Graphics, ByVal charArray As Char(), ByVal offset As Integer, ByVal len As Integer, ByVal charArray2 As Char(), ByVal offset2 As Integer, ByVal len2 As Integer, ByVal xOffset As Integer, ByVal xOffset2 As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.getBasicColorP())
        Dim y As Integer = Me.getY()
        graphics_.drawChars(charArray, offset, len, Me.f_x + xOffset, y, Me.f_hudGraphicsPosition.getAnchor())
        graphics_.drawChars(charArray2, offset2, len2, Me.f_x + xOffset2, y, Me.f_hudGraphicsPosition.getAnchor())
        End Sub
    

        Public Overridable Overloads Sub paintDX(ByVal graphics_ As Graphics, ByVal charArray As Char(), ByVal offset As Integer, ByVal len As Integer, ByVal charArray2 As Char(), ByVal offset2 As Integer, ByVal len2 As Integer, ByVal xOffset As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.getBasicColorP())
        Dim y As Integer = Me.getY()
        graphics_.drawChars(charArray, offset, len, Me.f_x, y, Me.f_hudGraphicsPosition.getAnchor())
        graphics_.drawChars(charArray2, offset2, len2, Me.f_x + xOffset, y, Me.f_hudGraphicsPosition.getAnchor())
        End Sub
    

        Public Overridable Overloads Sub paintOffsetAndLength(ByVal graphics_ As Graphics, ByVal charArray As Char(), ByVal offset As Integer, ByVal len As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.getBasicColorP())
        Dim y As Integer = Me.getY()
        graphics_.drawChars(charArray, offset, len, Me.f_x, y, Me.f_hudGraphicsPosition.getAnchor())
        End Sub
    

        Public Overridable Overloads Sub paintString(ByVal graphics_ As Graphics, ByVal string_ As String)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.getBasicColorP())
        Dim y As Integer = Me.getY() + Me.f_offsetY
        graphics_.drawString(string_, Me.f_x, y, Me.f_hudGraphicsPosition.getAnchor())
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

