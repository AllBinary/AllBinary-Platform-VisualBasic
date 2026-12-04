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

    Public Class GeographicMapCellHistory
        Implements UpdateMyFontInterface
        Public f_logUtil As LogUtil
        Public f_booleanFactory As BooleanFactory
        Public f_list As BasicArrayList
        Public f_visitedList As BasicArrayList
        Public f_MISSED_INFO As String
        Public f_animation As Animation
        Public f_myFontProcessor As MyFontProcessor
        Public f_totalVisited As Integer
        Public f_halfWidth As Integer
        Public f_fontHeight As Integer
        Public f_RED As Integer
        Public Shared f_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY As GeographicMapCellHistory()

        Shared Sub New()
            GeographicMapCellHistory.f_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY = New GeographicMapCellHistory((0) - 1) {}
        End Sub

        Private Sub jfields_GeographicMapCellHistory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_booleanFactory = BooleanFactory.getInstance()
            Me.f_MISSED_INFO = "Missed"
            Me.f_animation = New TextAnimation(Me.f_MISSED_INFO, AnimationBehavior.getInstance())
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_halfWidth = 0
            Me.f_fontHeight = 0
            Me.f_RED = BasicColorFactory.getInstance().f_RED.intValue()
        End Sub
    

        Public Sub New()
            Me.jfields_GeographicMapCellHistory()
        Me.f_list = New BasicArrayListD()
        Me.f_visitedList = New BasicArrayListD()
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Function getTotalVisited() As Integer
        Return Me.f_totalVisited
        End Function
    

        Public Overridable Overloads Function getTotalNotVisited() As Integer
        Return Me.getSize() - Me.f_totalVisited
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_list.size()
        End Function
    

        Public Overridable Overloads Sub trackAll(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        Me.f_list.ensureCapacity(size)
        Me.f_visitedList.ensureCapacity(size)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            geographicMapCellPosition_ = CType(list.[get](index), GeographicMapCellPosition)
            Me.track(geographicMapCellPosition_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub track(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        If Not (Me.f_list.contains(geographicMapCellPosition_)) Then
            Me.f_list.add(geographicMapCellPosition_)
            Me.f_visitedList.add(Me.f_booleanFactory.f_FALSE)
        End If
        End Sub
    

        Public Overridable Overloads Function getTracked() As BasicArrayList
        Return Me.f_list
        End Function
    

        Public Overridable Overloads Function getVisited() As BasicArrayList
        Return Me.f_visitedList
        End Function
    

        Public Overridable Overloads Function getAfterIfNotLast(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As GeographicMapCellPosition
        Dim localList As BasicArrayList = Me.f_list
        Dim index As Integer = localList.indexOf(geographicMapCellPosition_)
        If localList.size() > (index + 1) Then
            Return CType(localList.[get](index + 1), GeographicMapCellPosition)
        End If
        Return geographicMapCellPosition_
        End Function
    

        Public Overridable Overloads Function getFirstUnvisited() As GeographicMapCellPosition
        Dim localList As BasicArrayList = Me.f_list
        Dim localVisitedList As BasicArrayList = Me.f_visitedList
        Dim size As Integer = localVisitedList.size()
        Dim value As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            value = CObj(Me.f_visitedList.[get](index))
            If JR.same(value, Me.f_booleanFactory.f_FALSE) Then
                Return CType(localList.[get](index), GeographicMapCellPosition)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return CType(localList.[get](0), GeographicMapCellPosition)
        End Function
    

        Public Overridable Overloads Function getFirstUnvisitedIndex() As Integer
        Dim localVisitedList As BasicArrayList = Me.f_visitedList
        Dim size As Integer = localVisitedList.size()
        Dim value As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            value = CObj(Me.f_visitedList.[get](index))
            If JR.same(value, Me.f_booleanFactory.f_FALSE) Then
                Return index
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return 0
        End Function
    

        Public Overridable Overloads Function getInPathButNotTracked(ByVal pathList As BasicArrayList) As BasicArrayList
        Dim inPathButNotTrackedList As BasicArrayList = New BasicArrayListD()
        Dim localList As BasicArrayList = Me.f_list
        Dim size As Integer = pathList.size()
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            geographicMapCellPosition_ = CType(pathList.[get](index), GeographicMapCellPosition)
            If Not (localList.contains(geographicMapCellPosition_)) Then
                inPathButNotTrackedList.add(geographicMapCellPosition_)
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return inPathButNotTrackedList
        End Function
    

        Public Overridable Overloads Function isVisited(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
        Dim index As Integer = Me.f_list.indexOf(geographicMapCellPosition_)
        If index <> (-1) Then
            Dim value As Object = CObj(Me.f_visitedList.[get](index))
            If JR.same(value, Me.f_booleanFactory.f_TRUE) Then
                Return True
            End If
        Else
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function visit(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
        Dim index As Integer = Me.f_list.indexOf(geographicMapCellPosition_)
        Dim value As Object = Nothing
        If index <> (-1) Then
            value = CObj(Me.f_visitedList.[get](index))
            Dim [TRUE] As Object = Me.f_booleanFactory.f_TRUE
            If Not JR.same(value, [TRUE]) Then
                Me.f_visitedList.[set](index, [TRUE])
                Me.f_totalVisited += 1
                Return True
            End If
        Else
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isAllVisited() As Boolean
        If Me.f_totalVisited = (Me.getSize() - 1) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isAllVisited2() As Boolean
        If Me.f_totalVisited = Me.getSize() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isPortionVisited(ByVal basicDecimal_ As BasicDecimal) As Boolean
        Dim size As Integer = Me.getSize()
        Dim numberRequired As Integer = (size << basicDecimal_.getScaledFactor()) \ (CInt(basicDecimal_.getUnscaled()))
        Dim numberNotVisited As Integer = (Me.getSize() - 1) - Me.f_totalVisited
        If (size - numberNotVisited) > numberRequired Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub reset()
        Dim localVisitedList As BasicArrayList = Me.f_visitedList
        Dim localFalseBoolean As Object = Me.f_booleanFactory.f_FALSE
        Dim size As Integer = localVisitedList.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            localVisitedList.[set](index, localFalseBoolean)
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        Me.f_totalVisited = 0
        End Sub
    

        Public Overloads Sub paintNotVisitedRelativeToPoint(ByVal graphics_ As Graphics, ByVal tiledLayer As AllBinaryTiledLayer, ByVal point As GPoint)
        Dim x As Integer = point.getX() - tiledLayer.getXP()
        Dim y As Integer = point.getY() - tiledLayer.getYP()
        If Me.f_halfWidth = 0 Then
            Me.f_halfWidth = (graphics_.getFont().stringWidth(Me.f_MISSED_INFO) >> 1)
        End If
        Dim height As Integer = 2 * Me.f_fontHeight
        Me.f_animation.paintXY(graphics_, x + Me.f_halfWidth, y + (height))
        End Sub
    

        Public Overridable Overloads Sub paintNotVisited(ByVal graphics_ As Graphics, ByVal geographicMapInterface_ As BasicGeographicMap)
        Try
            Me.f_myFontProcessor.process(graphics_)
            graphics_.setColor(Me.f_RED)
            Dim localVisitedList As BasicArrayList = Me.f_visitedList
            Dim size As Integer = localVisitedList.size()
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
            Dim isCellVisitedBoolean As Object = Nothing
            If True Then
            Dim index As Integer = size
            Do While (JR.preDec(index)) >= 0
                geographicMapCellPosition_ = CType(Me.f_list.[get](index), GeographicMapCellPosition)
                isCellVisitedBoolean = CObj(localVisitedList.[get](index))
                If Not (JR.booleanValue(isCellVisitedBoolean)) Then
                    Me.paintNotVisitedRelativeToPoint(graphics_, geographicMapInterface_.getAllBinaryTiledLayer(), geographicMapCellPosition_.getPoint())
                End If
            jcontinue6:
            Loop
            End If
            jbreak6:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "paintNotVisited", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_list.clear()
        Me.f_visitedList.clear()
        Me.f_totalVisited = 0
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

