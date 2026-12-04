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

    Public Class TerrainEventHandler
        Inherits BasicEventHandler
        Public f_list As BasicArrayList
        Public Shared f_hashtable As ABHashtable

        Shared Sub New()
            TerrainEventHandler.f_hashtable = StdUtil.getInstance().f_NULL_TABLE
        End Sub

        Private Sub jfields_TerrainEventHandler()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Sub init()
        TerrainEventHandler.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal anyType As Object) As TerrainEventHandler
        Dim eventHandlerCanBeNull As Object = TerrainEventHandler.f_hashtable.[get](anyType)
        If eventHandlerCanBeNull Is Nothing Then
            eventHandlerCanBeNull = New TerrainEventHandler()
            TerrainEventHandler.f_hashtable.put(anyType, eventHandlerCanBeNull)
        End If
        Return CType(eventHandlerCanBeNull, TerrainEventHandler)
        End Function
    

        Public Sub New()
            Me.jfields_TerrainEventHandler()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal terrainEventListener_ As TerrainEventListener)
        If Not (Me.f_list.contains(terrainEventListener_)) Then
            Me.f_list.add(terrainEventListener_)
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
                Dim terrainEventListener_ As TerrainEventListener = CType(Me.f_list.[get](index), TerrainEventListener)
                terrainEventListener_.onTerrainEvent(CType(eventObject, TerrainEvent))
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
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim terrainEventListenerInterface_ As TerrainEventListenerInterface = CType(eventListenerInterface_, TerrainEventListenerInterface)
        terrainEventListenerInterface_.onTerrainEvent(CType(eventObject, TerrainEvent))
        End Sub
    End Class

End Namespace

