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
        Public f_commonStrings As CommonStrings
        Public f_eventStrings As EventStrings
        Public f_eventListenerInterfaceList As BasicArrayList

        Private Sub jfields_BasicEventHandler()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_eventStrings = EventStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicEventHandler()
        Me.f_eventListenerInterfaceList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub removeAllListeners()
        Me.f_eventListenerInterfaceList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addListeners(ByVal vector As BasicArrayList)
        Dim eventListenerInterface_ As EventListenerInterface = Nothing
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            eventListenerInterface_ = CType(vector.[get](index), EventListenerInterface)
            Me.addListenerInterface(eventListenerInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub removeListeners(ByVal vector As BasicArrayList)
        Dim eventListenerInterface_ As EventListenerInterface = Nothing
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            eventListenerInterface_ = CType(vector.[get](index), EventListenerInterface)
            Me.removeListener(eventListenerInterface_)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub addListenerSingleThreaded(ByVal eventListenerInterface_ As EventListenerInterface)
        If Not (Me.f_eventListenerInterfaceList.contains(eventListenerInterface_)) Then
            Me.f_eventListenerInterfaceList.add(eventListenerInterface_)
        End If
        End Sub
    

        Public Overridable Overloads Sub addListenerInterface(ByVal eventListenerInterface_ As EventListenerInterface)
        If Not (Me.f_eventListenerInterfaceList.contains(eventListenerInterface_)) Then
            Me.f_eventListenerInterfaceList.add(eventListenerInterface_)
        End If
        End Sub
    

        Public Overridable Overloads Sub removeListenerSingleThreaded(ByVal eventListenerInterface_ As EventListenerInterface)
        Me.f_eventListenerInterfaceList.remove(eventListenerInterface_)
        End Sub
    

        Public Overridable Overloads Sub removeListener(ByVal eventListenerInterface_ As EventListenerInterface)
        Me.f_eventListenerInterfaceList.remove(eventListenerInterface_)
        End Sub
    

        Public Overridable Overloads Sub fireEvent(ByVal eventObject As AllBinaryEventObject)
        Dim eventListenerInterface_ As EventListenerInterface = Nothing
        Dim index As Integer = 0
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface_ = CType(Me.f_eventListenerInterfaceList.[get](index), EventListenerInterface)
                Me.process(eventObject, eventListenerInterface_)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_eventStrings.f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue3:
        Loop
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        eventListenerInterface_.onEvent(eventObject)
        End Sub
    

        Public Overridable Overloads Function getEventListenerInterfaceListP() As BasicArrayList
        Return Me.f_eventListenerInterfaceList
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_eventStrings.f_TOTAL_LISTENERS)
        stringBuffer.appendint(Me.f_eventListenerInterfaceList.size())
        Dim eventListenerInterface_ As EventListenerInterface = Nothing
        Dim index As Integer = 0
        Do While index < Me.f_eventListenerInterfaceList.size()
            Try
                eventListenerInterface_ = CType(Me.f_eventListenerInterfaceList.[get](index), EventListenerInterface)
                stringBuffer.append(Me.f_eventStrings.f_LISTENER_LABEL)
                stringBuffer.append(JR.toString(eventListenerInterface_))
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_TOSTRING, e)
                Else
                    Throw
                End If
            End Try
            index += 1
        jcontinue4:
        Loop
        jbreak4:
        Return JR.toString(stringBuffer)
        End Function

        Private Sub jimpl_BasicEventHandlerInterface_addListenerInterface_1(ByVal jp0 As EventListenerInterface) Implements BasicEventHandlerInterface.addListenerInterface
            Me.addListenerInterface(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_addListeners_2(ByVal jp0 As BasicArrayList) Implements BasicEventHandlerInterface.addListeners
            Me.addListeners(jp0)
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

