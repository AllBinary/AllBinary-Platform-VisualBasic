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

    Public Class GeographicMapCellPositionEventHandler
        Inherits BasicEventHandler
        Public f_list As BasicArrayList
        Public Shared f_instance As GeographicMapCellPositionEventHandler

        Shared Sub New()
            GeographicMapCellPositionEventHandler.f_instance = New GeographicMapCellPositionEventHandler()
        End Sub

        Private Sub jfields_GeographicMapCellPositionEventHandler()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As GeographicMapCellPositionEventHandler
        Return GeographicMapCellPositionEventHandler.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GeographicMapCellPositionEventHandler()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal miniMapLayer_ As MiniMapLayer)
        If Not (Me.f_list.contains(miniMapLayer_)) Then
            Me.f_list.add(miniMapLayer_)
        End If
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        Me.f_list.clear()
        MyBase.removeAllListeners()
        End Sub
    

        Public Overloads Overrides Sub removeListener(ByVal eventListenerInterface_ As EventListenerInterface)
        Me.f_list.remove(eventListenerInterface_)
        MyBase.removeListener(eventListenerInterface_)
        End Sub
    

        Public Overloads Overrides Sub fireEvent(ByVal eventObject As AllBinaryEventObject)
        If True Then
        Dim index As Integer = Me.f_list.size()
        Do While (JR.preDec(index)) >= 0
            Try
                Dim miniMapLayer_ As MiniMapLayer = CType(Me.f_list.[get](index), MiniMapLayer)
                miniMapLayer_.onGeographicMapCellPositionEvent(CType(eventObject, GeographicMapCellPositionEvent))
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
    

        Public Overridable Overloads Sub fireRemoveEvent(ByVal eventObject As AllBinaryEventObject)
        Dim list As BasicArrayList = Me.f_eventListenerInterfaceList
        If True Then
        Dim index As Integer = Me.f_list.size()
        Do While (JR.preDec(index)) >= 0
            Try
                Dim miniMapLayer_ As MiniMapLayer = CType(Me.f_list.[get](index), MiniMapLayer)
                miniMapLayer_.onRemoveGeographicMapCellPositionEvent(CType(eventObject, GeographicMapCellPositionEvent))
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
        Dim eventListenerInterface_ As EventListenerInterface = Nothing
        Dim geographicMapCellPositionEventListenerInterface_ As GeographicMapCellPositionEventListenerInterface = Nothing
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Try
                eventListenerInterface_ = CType(list.[get](index), EventListenerInterface)
                geographicMapCellPositionEventListenerInterface_ = (CType(eventListenerInterface_, GeographicMapCellPositionEventListenerInterface))
                geographicMapCellPositionEventListenerInterface_.onRemoveGeographicMapCellPositionEvent(CType(eventObject, GeographicMapCellPositionEvent))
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
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim geographicMapCellPositionEventListenerInterface_ As GeographicMapCellPositionEventListenerInterface = (CType(eventListenerInterface_, GeographicMapCellPositionEventListenerInterface))
        geographicMapCellPositionEventListenerInterface_.onGeographicMapCellPositionEvent(CType(eventObject, GeographicMapCellPositionEvent))
        End Sub
    End Class

End Namespace

