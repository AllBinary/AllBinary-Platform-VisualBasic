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

    Public Class DownKeyEventHandlerBase
        Inherits BasicEventHandler
        Public f_list As BasicArrayList
        Public Const f_TOTAL_LISTENERS As String = " Total PlayerGameInput Listeners: "
        Public Const f_LISTENER_LABEL As String = " PlayerGameInput Listener: "

        Private Sub jfields_DownKeyEventHandlerBase()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_DownKeyEventHandlerBase()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal playerGameInput As PlayerGameInput)
        If Not (Me.f_list.contains(playerGameInput)) Then
            Me.f_list.add(playerGameInput)
        End If
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        Me.f_list.clear()
        MyBase.removeAllListeners()
        End Sub
    

        Public Overloads Overrides Sub removeListenerSingleThreaded(ByVal eventListenerInterface As EventListenerInterface)
        Me.f_list.remove(eventListenerInterface)
        MyBase.removeListenerSingleThreaded(eventListenerInterface)
        End Sub
    

        Public Overloads Overrides Sub removeListener(ByVal eventListenerInterface As EventListenerInterface)
        Me.f_list.remove(eventListenerInterface)
        MyBase.removeListener(eventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub fireEventI(ByVal eventObject As Object)
        If True Then
        Dim index As Integer = Me.f_list.size()
        Do While (JR.preDec(index)) >= 0
            Try
                Dim playerGameInput As PlayerGameInput = CType(Me.f_list.f_objectArray(index), PlayerGameInput)
                playerGameInput.onDownKey(eventObject)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
        jcontinue1:
        Loop
        End If
        jbreak1:
        Dim index As Integer = 0
        Dim eventListenerInterface As EventListenerInterface = Nothing
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(Me.f_eventListenerInterfaceList.[get](index), EventListenerInterface)
                Me.processI(eventObject, eventListenerInterface)
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub fireEventForGameKeyEvent(ByVal eventObject As GameKeyEvent)
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            Try
                Dim playerGameInput As PlayerGameInput = CType(Me.f_list.f_objectArray(index), PlayerGameInput)
                playerGameInput.onDownKeyEvent(eventObject)
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is JException Then
                    Dim e As JException = jt3
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
        jcontinue3:
        Loop
        End If
        jbreak3:
        Dim index As Integer = 0
        Dim eventListenerInterface As EventListenerInterface = Nothing
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(Me.f_eventListenerInterfaceList.[get](index), EventListenerInterface)
                Me.processEvent(eventObject, eventListenerInterface)
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is JException Then
                    Dim e As JException = jt4
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue4:
        Loop
        jbreak4:
        End Sub
    

        Public Overridable Overloads Sub processI(ByVal eventObject As Object, ByVal eventListenerInterface As EventListenerInterface)
        Dim downKeyEventListenerInterface As DownKeyEventListenerInterface = CType(eventListenerInterface, DownKeyEventListenerInterface)
        downKeyEventListenerInterface.onDownKey(eventObject)
        End Sub
    

        Public Overridable Overloads Sub processEvent(ByVal eventObject As GameKeyEvent, ByVal eventListenerInterface As EventListenerInterface)
        Dim downKeyEventListenerInterface As DownKeyEventListenerInterface = CType(eventListenerInterface, DownKeyEventListenerInterface)
        downKeyEventListenerInterface.onDownKeyEvent(eventObject)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(DownKeyEventHandlerBase.f_TOTAL_LISTENERS)
        stringBuffer.appendint(Me.f_list.size())
        Dim eventListenerInterface As EventListenerInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_list.size()
            Try
                eventListenerInterface = CType(Me.f_list.[get](index), EventListenerInterface)
                stringBuffer.append(DownKeyEventHandlerBase.f_LISTENER_LABEL)
                stringBuffer.append(JR.toString(eventListenerInterface))
            Catch jex5 As System.Exception
                Dim jt5 As Object = JR.throwable(jex5)
                If TypeOf jt5 Is JException Then
                    Dim e As JException = jt5
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_TOSTRING, e)
                Else
                    Throw
                End If
            End Try
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

