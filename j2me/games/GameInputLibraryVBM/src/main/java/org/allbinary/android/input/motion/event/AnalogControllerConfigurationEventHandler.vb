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

    Public Class AnalogControllerConfigurationEventHandler
        Inherits BasicEventHandler
        Public f_list As BasicArrayList
        Public Shared f_instance As AnalogControllerConfigurationEventHandler

        Shared Sub New()
            AnalogControllerConfigurationEventHandler.f_instance = New AnalogControllerConfigurationEventHandler()
        End Sub

        Private Sub jfields_AnalogControllerConfigurationEventHandler()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As AnalogControllerConfigurationEventHandler
        Return AnalogControllerConfigurationEventHandler.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AnalogControllerConfigurationEventHandler()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal analogControllerConfigurationEventListenerInterface_ As AnalogControllerConfigurationEventListenerInterface)
        If Not (Me.f_list.contains(analogControllerConfigurationEventListenerInterface_)) Then
            Me.f_list.add(analogControllerConfigurationEventListenerInterface_)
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
                Dim playerGameInput As AnalogControllerConfigurationEventListenerInterface = CType(Me.f_list.f_objectArray(index), AnalogControllerConfigurationEventListenerInterface)
                playerGameInput.onAnalogControllerConfigurationEvent(CType(eventObject, AnalogControllerConfigurationEvent))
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
        Dim analogControllerConfigurationEventListenerInterface_ As AnalogControllerConfigurationEventListenerInterface = (CType(eventListenerInterface_, AnalogControllerConfigurationEventListenerInterface))
        analogControllerConfigurationEventListenerInterface_.onAnalogControllerConfigurationEvent(CType(eventObject, AnalogControllerConfigurationEvent))
        End Sub
    End Class

End Namespace

