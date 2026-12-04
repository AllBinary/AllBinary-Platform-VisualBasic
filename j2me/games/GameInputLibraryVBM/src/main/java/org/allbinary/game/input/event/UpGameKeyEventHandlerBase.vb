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

    Public Class UpGameKeyEventHandlerBase
        Inherits BasicEventHandler
        Public f_list As BasicArrayList
        Public Const f_TOTAL_LISTENERS As String = " Total PlayerGameInput Listeners: "
        Public Const f_LISTENER_LABEL As String = " PlayerGameInput Listener: "

        Private Sub jfields_UpGameKeyEventHandlerBase()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_UpGameKeyEventHandlerBase()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal playerGameInput_ As PlayerGameInput)
        If Not (Me.f_list.contains(playerGameInput_)) Then
            Me.f_list.add(playerGameInput_)
        End If
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        Me.f_list.clear()
        MyBase.removeAllListeners()
        End Sub
    

        Public Overloads Overrides Sub removeListenerSingleThreaded(ByVal eventListenerInterface_ As EventListenerInterface)
        Me.f_list.remove(eventListenerInterface_)
        MyBase.removeListenerSingleThreaded(eventListenerInterface_)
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
                Dim playerGameInput_ As PlayerGameInput = CType(Me.f_list.f_objectArray(index), PlayerGameInput)
                playerGameInput_.onUpGameKeyEvent(CType(eventObject, GameKeyEvent))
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
        Dim upGameKeyEventListenerInterface_ As UpGameKeyEventListenerInterface = CType(eventListenerInterface_, UpGameKeyEventListenerInterface)
        upGameKeyEventListenerInterface_.onUpGameKeyEvent(CType(eventObject, GameKeyEvent))
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_list.size()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(UpGameKeyEventHandlerBase.f_TOTAL_LISTENERS)
        stringBuffer.appendint(size)
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Try
                Dim eventListenerInterface_ As EventListenerInterface = CType(Me.f_list.[get](index), EventListenerInterface)
                stringBuffer.append(UpGameKeyEventHandlerBase.f_LISTENER_LABEL)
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
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

