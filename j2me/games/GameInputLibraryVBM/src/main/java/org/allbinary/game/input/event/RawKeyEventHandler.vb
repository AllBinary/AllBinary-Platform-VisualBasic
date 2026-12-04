' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class RawKeyEventHandler
        Public f_logUtil As LogUtil
        Public f_eventListenerInterfaceList As BasicArrayList
        Public Shared f_instance As RawKeyEventHandler
        Public Const f_TOTAL_LISTENERS As String = "Total Listeners: "
        Public Const f_LISTENER_LABEL As String = " Listener: "

        Shared Sub New()
            RawKeyEventHandler.f_instance = New RawKeyEventHandler()
        End Sub

        Private Sub jfields_RawKeyEventHandler()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As RawKeyEventHandler
        Return RawKeyEventHandler.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_RawKeyEventHandler()
        Me.f_eventListenerInterfaceList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub removeAllListeners()
        Me.f_eventListenerInterfaceList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addListeners(ByVal vector As BasicArrayList)
        Dim eventListenerInterface As RawKeyEventListener = Nothing
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            eventListenerInterface = CType(vector.[get](index), RawKeyEventListener)
            Me.addListener(eventListenerInterface)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub addListenerSingleThreaded(ByVal eventListenerInterface As RawKeyEventListener)
        If Not (Me.f_eventListenerInterfaceList.contains(eventListenerInterface)) Then
            Me.f_eventListenerInterfaceList.add(eventListenerInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal eventListenerInterface As RawKeyEventListener)
        If Not (Me.f_eventListenerInterfaceList.contains(eventListenerInterface)) Then
            Me.f_eventListenerInterfaceList.add(eventListenerInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub removeListenerSingleThreaded(ByVal eventListenerInterface As RawKeyEventListener)
        Me.f_eventListenerInterfaceList.remove(eventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub removeListener(ByVal eventListenerInterface As RawKeyEventListener)
        Me.f_eventListenerInterfaceList.remove(eventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub fireEvent(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        Dim eventListenerInterface As RawKeyEventListener = Nothing
        Dim index As Integer = 0
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(Me.f_eventListenerInterfaceList.[get](index), RawKeyEventListener)
                Me.process(keyCode, deviceId, repeated, eventListenerInterface)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub process(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean, ByVal eventListenerInterface As RawKeyEventListener)
        eventListenerInterface.onEventRaw(keyCode, deviceId, repeated)
        End Sub
    

        Public Overridable Overloads Function getEventListenerInterfaceListP() As BasicArrayList
        Return Me.f_eventListenerInterfaceList
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(RawKeyEventHandler.f_TOTAL_LISTENERS)
        stringBuffer.appendint(Me.f_eventListenerInterfaceList.size())
        Dim eventListenerInterface As RawKeyEventListener = Nothing
        Dim index As Integer = 0
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(Me.f_eventListenerInterfaceList.[get](index), RawKeyEventListener)
                stringBuffer.append(RawKeyEventHandler.f_LISTENER_LABEL)
                stringBuffer.append(JR.toString(eventListenerInterface))
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_TOSTRING, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue3:
        Loop
        jbreak3:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

