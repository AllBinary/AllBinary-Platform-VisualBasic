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

    Public Class LayerManagerEventHandler
        Inherits BasicEventHandler
        Public f_list As BasicArrayList
        Public f_CREATE As String
        Public f_DELETE As String
        Public Shared f_instance As LayerManagerEventHandler

        Shared Sub New()
            LayerManagerEventHandler.f_instance = New LayerManagerEventHandler()
        End Sub

        Private Sub jfields_LayerManagerEventHandler()
            Me.f_list = New BasicArrayListD()
            Me.f_CREATE = "Create"
            Me.f_DELETE = "Delete"
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerManagerEventHandler
        Return LayerManagerEventHandler.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LayerManagerEventHandler()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal layerManagerEventListener As LayerManagerEventListener)
        If Not (Me.f_list.contains(layerManagerEventListener)) Then
            Me.f_list.add(layerManagerEventListener)
        End If
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        Me.f_list.clear()
        MyBase.removeAllListeners()
        End Sub
    

        Public Overloads Overrides Sub removeListener(ByVal eventListenerInterface As EventListenerInterface)
        Me.f_list.remove(eventListenerInterface)
        MyBase.removeListener(eventListenerInterface)
        End Sub
    

        Public Overloads Overrides Sub fireEvent(ByVal eventObject As AllBinaryEventObject)
        If True Then
        Dim index As Integer = Me.f_list.size()
        Do While (JR.preDec(index)) >= 0
            Try
                Dim layerManagerEventListener As LayerManagerEventListener = CType(Me.f_list.f_objectArray(index), LayerManagerEventListener)
                layerManagerEventListener.onCreateLayerManagerEvent(CType(eventObject, LayerManagerEvent))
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
        MyBase.fireEvent(eventObject)
        End Sub
    

        Public Overridable Overloads Sub fireDeleteEvent(ByVal eventObject As AllBinaryEventObject)
        If True Then
        Dim index As Integer = Me.f_list.size()
        Do While (JR.preDec(index)) >= 0
            Try
                Dim layerManagerEventListener As LayerManagerEventListener = CType(Me.f_list.f_objectArray(index), LayerManagerEventListener)
                layerManagerEventListener.onDeleteLayerManagerEvent(CType(eventObject, LayerManagerEvent))
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
        jcontinue2:
        Loop
        End If
        jbreak2:
        Dim eventListenerInterfaceList As BasicArrayList = Me.f_eventListenerInterfaceList
        Dim eventListenerInterface As EventListenerInterface = Nothing
        Dim layerManagerEventListenerInterface As LayerManagerEventListenerInterface = Nothing
        Dim listenerIndex As Integer = 0
        Do While listenerIndex < eventListenerInterfaceList.size()
            Try
                eventListenerInterface = CType(eventListenerInterfaceList.f_objectArray(listenerIndex), EventListenerInterface)
                layerManagerEventListenerInterface = (CType(eventListenerInterface, LayerManagerEventListenerInterface))
                layerManagerEventListenerInterface.onDeleteLayerManagerEvent(CType(eventObject, LayerManagerEvent))
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is JException Then
                    Dim e As JException = jt3
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, EventStrings.getInstance().f_FIRE_EVENT, e)
                Else
                    Throw
                End If
            End Try
            listenerIndex += 1
        jcontinue3:
        Loop
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface As EventListenerInterface)
        Dim layerManagerEventListenerInterface As LayerManagerEventListenerInterface = (CType(eventListenerInterface, LayerManagerEventListenerInterface))
        layerManagerEventListenerInterface.onCreateLayerManagerEvent(CType(eventObject, LayerManagerEvent))
        End Sub
    End Class

End Namespace

