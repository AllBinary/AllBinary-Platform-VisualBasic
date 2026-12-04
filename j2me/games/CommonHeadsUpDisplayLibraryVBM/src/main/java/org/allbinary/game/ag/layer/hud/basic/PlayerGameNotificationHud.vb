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

    Public Class PlayerGameNotificationHud
        Inherits GameNotificationHud
        Implements UpdateMyFontInterface
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_EMPTY_STRING As String
        Public f_displayInfo As DisplayInfoSingleton
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_gameNotification As GameNotification
        Public f_permanentGameNotification As GameNotification
        Public f_setAndRemoveProcessor As Processor
        Public f_nextUnremoveableProcessor As Processor
        Public f_processor As Processor
        Public f_PERMANENT_GAME_NOTIFICATION As String
        Public f_lastString As String
        Public f_string As String
        Public f_point As CustomGPoint
        Public f_width As Integer

        Private Sub jfields_PlayerGameNotificationHud()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
            Me.f_timeDelayHelper = New TimeDelayHelper(0)
            Me.f_gameNotification = New GameNotification()
            Me.f_permanentGameNotification = New GameNotification()
            Me.f_setAndRemoveProcessor = New SetAndRemoveProcessor(Me)
            Me.f_nextUnremoveableProcessor = New NextUnremoveableProcessor(Me)
            Me.f_processor = Processor.getInstance()
            Me.f_PERMANENT_GAME_NOTIFICATION = "Permanent Game Notification: "
            Me.f_lastString = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_string = Me.f_EMPTY_STRING
            Me.f_point = CustomGPoint.f_NULL_CUSTOM_POINT
        End Sub
    

        Public Sub New(ByVal location As Integer, ByVal direction_ As Integer, ByVal bufferZone As Integer, ByVal basicColor_ As BasicColor)
            MyBase.New(location, direction_, bufferZone, basicColor_)
            Me.jfields_PlayerGameNotificationHud()
        
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(0)
        Dim gameNotificationEventHandler_ As GameNotificationEventHandler = GameNotificationEventHandler.getInstance()
        gameNotificationEventHandler_.removeAllListeners()
        gameNotificationEventHandler_.addListenerInterface(Me)
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Try
            MyBase.updateMeasurement(graphics_)
            Dim font_ As Font = graphics_.getFont()
            Me.f_width = font_.stringWidth(Me.f_string)
            Me.f_processor.process()
            Me.f_processor = Processor.getInstance()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Function getPoint(ByVal x As Integer, ByVal y As Integer) As GPoint
        Me.f_point = CustomGPoint.getInstance3(0, 0)
        Me.f_point.setX(x)
        Me.f_point.setY(y)
        Return Me.f_point
        End Function
    

        Public Overloads Overrides Sub add(ByVal string_ As String, ByVal seconds As Object, ByVal basicColor_ As BasicColor, ByVal permanent As Object)
        If JR.booleanValue(permanent) Then
            If Not JR.sameString(Me.f_lastString, string_) Then
                Me.f_lastString = string_
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_PERMANENT_GAME_NOTIFICATION).append(string_)), Me, Me.f_commonStrings.f_ADD)
            End If
            Me.f_permanentGameNotification.add(string_, seconds, basicColor_)
            Me.f_circularIndexUtil.setSize(Me.f_permanentGameNotification.getSize())
        Else
            Me.f_gameNotification.add(string_, seconds, basicColor_)
        End If
        End Sub
    

        Public Overloads Overrides Sub processTick()
        If Me.f_timeDelayHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            Dim gameAdState_ As GameAdState = GameAdStateFactory.getInstance().getCurrentInstance()
            If gameAdState_.isShowingAtLocation(Me.getLocation()) Then
                Me.f_offsetY = -54
            Else
                Me.f_offsetY = 0
            End If
            If Me.f_gameNotification.getSize() > 0 Then
                Me.setAndRemove()
            ElseIf Me.f_permanentGameNotification.getSize() > 0 Then
                Me.setNextUnremoveable()
            Else
                Me.f_string = Me.f_EMPTY_STRING
            End If
        End If
        End Sub
    

        Public Overloads Sub setAndRemove()
        Me.f_string = CType(Me.f_gameNotification.f_stringList.removeAt(0), String)
        Me.f_processor = Me.f_setAndRemoveProcessor
        End Sub
    

        Public Overridable Overloads Sub setAndRemoveProcess()
        Me.setX((Me.f_displayInfo.getLastWidth() - Me.f_width) >> 1)
        Me.f_point.setX(Me.getX())
        Me.f_point.setY(Me.getY())
        Dim time As Object = CObj(Me.f_gameNotification.f_timeList.removeAt(0))
        Dim iTime As Integer = JR.intValue(time) * 1000
        If iTime = 0 Then
            iTime = 500
        End If
        Me.f_timeDelayHelper.f_delay = iTime
        Me.setBasicColorP(CType(Me.f_gameNotification.f_colorList.removeAt(0), BasicColor))
        End Sub
    

        Public Overloads Sub setNextUnremoveable()
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_string = CType(Me.f_permanentGameNotification.f_stringList.f_objectArray(index), String)
        Me.f_processor = Me.f_nextUnremoveableProcessor
        End Sub
    

        Public Overridable Overloads Sub setNextUnremoveableProcess()
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        Me.setX((Me.f_displayInfo.getLastWidth() - Me.f_width) >> 1)
        Me.f_point.setX(Me.getX())
        Me.f_point.setY(Me.getY())
        Dim time As Object = CObj(Me.f_permanentGameNotification.f_timeList.f_objectArray(index))
        Me.f_timeDelayHelper.f_delay = JR.intValue(time) * 1000
        Me.setBasicColorP(CType(Me.f_permanentGameNotification.f_colorList.f_objectArray(index), BasicColor))
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub clear()
        Me.f_gameNotification.clear()
        Me.f_permanentGameNotification.clear()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        MyBase.paintString(graphics_, Me.f_string)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

