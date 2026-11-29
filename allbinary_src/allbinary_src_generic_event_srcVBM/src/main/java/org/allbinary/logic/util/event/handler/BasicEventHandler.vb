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

    Public Class BasicEventHandler
        Implements BasicEventHandlerInterface
        Public f_logUtil As LogUtil
        Public f_eventListenerInterfaceList As BasicArrayList
        Public Const f_PERFORMANCE_MESSAGE As String = "Use Custom onEvent Methods for needed optimization"

        Private Sub jfields_BasicEventHandler()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicEventHandler()
        Me.f_eventListenerInterfaceList = New BasicArrayListD()
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim LISTENER As String = " Listener: "
        stringBuffer.append("Total Listeners: ")
        stringBuffer.appendint(Me.f_eventListenerInterfaceList.size())
        Dim eventListenerInterface As EventListenerInterface = Nothing
        Dim index As Integer = 0
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(Me.f_eventListenerInterfaceList.f_objectArray(index), EventListenerInterface)
                stringBuffer.append(LISTENER)
                stringBuffer.append(StringUtil.getInstance().toString(eventListenerInterface))
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_TOSTRING, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub removeAllListeners()
        Me.f_eventListenerInterfaceList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addListenerSingleThreaded(ByVal eventListenerInterface As EventListenerInterface)
        If Not (Me.f_eventListenerInterfaceList.contains(eventListenerInterface)) Then
            Me.f_eventListenerInterfaceList.add(eventListenerInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub addListenerInterface(ByVal eventListenerInterface As EventListenerInterface)
        If Not (Me.f_eventListenerInterfaceList.contains(eventListenerInterface)) Then
            Me.f_eventListenerInterfaceList.add(eventListenerInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub removeListenerSingleThreaded(ByVal eventListenerInterface As EventListenerInterface)
        Me.f_eventListenerInterfaceList.remove(eventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub removeListener(ByVal eventListenerInterface As EventListenerInterface)
        Me.f_eventListenerInterfaceList.remove(eventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub fireEvent(ByVal eventObject As AllBinaryEventObject)
        Dim index As Integer = 0
        Dim eventListenerInterface As EventListenerInterface = Nothing
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(Me.f_eventListenerInterfaceList.f_objectArray(index), EventListenerInterface)
                Me.process(eventObject, eventListenerInterface)
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface As EventListenerInterface)
        eventListenerInterface.onEvent(eventObject)
        End Sub
    

        Public Overridable Overloads Function getEventListenerInterfaceListP() As BasicArrayList
        Return Me.f_eventListenerInterfaceList
        End Function

        Private Sub jimpl_BasicEventHandlerInterface_addListenerInterface_1(ByVal jp0 As EventListenerInterface) Implements BasicEventHandlerInterface.addListenerInterface
            Me.addListenerInterface(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_addListeners_2(ByVal jp0 As BasicArrayList) Implements BasicEventHandlerInterface.addListeners
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_fireEvent_3(ByVal jp0 As AllBinaryEventObject) Implements BasicEventHandlerInterface.fireEvent
            Me.fireEvent(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_removeAllListeners_4() Implements BasicEventHandlerInterface.removeAllListeners
            Me.removeAllListeners()
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_removeListener_5(ByVal jp0 As EventListenerInterface) Implements BasicEventHandlerInterface.removeListener
            Me.removeListener(jp0)
        End Sub
    End Class

End Namespace

