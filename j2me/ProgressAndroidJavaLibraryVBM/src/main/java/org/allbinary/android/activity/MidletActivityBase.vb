' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class MidletActivityBase
        Inherits Activity
        Implements GameFeatureListenerInterface, GameInitializedListenerInterface, SimpleProgressActivityInterface, KeyInputViewCompositeInterface, GenericMotionEventVerifyInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onGameFeatureChange(ByVal gameFeatureEvent_ As GameFeatureEvent)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        End Sub
    

        Public Overridable Overloads Sub onGameInitialized(ByVal gameInitializedEvent_ As GameInitializedEvent)
        End Sub
    

        Public Overridable Overloads Sub onSetProgress(ByVal value As Integer, ByVal text As String)
        End Sub
    

        Public Overridable Overloads Sub onDismissProgress(ByVal animationSequence As Integer())
        End Sub
    

        Public Overridable Overloads Sub onShowProgress(ByVal indeterminate As Boolean, ByVal animationSequence As Integer())
        End Sub
    

        Public Overridable Overloads Function getRootView() As View
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getView() As View
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setKeyInputView(ByVal keyInputView As View)
        End Sub
    

        Public Overridable Overloads Function onGenericMotionEvent(ByVal [event] As MotionEvent) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Sub jimpl_GameFeatureListenerInterface_onGameFeatureChange_1(ByVal jp0 As GameFeatureEvent) Implements GameFeatureListenerInterface.onGameFeatureChange
            Me.onGameFeatureChange(jp0)
        End Sub

        Private Sub jimpl_GameInitializedListenerInterface_onGameInitialized_1(ByVal jp0 As GameInitializedEvent) Implements GameInitializedListenerInterface.onGameInitialized
            Me.onGameInitialized(jp0)
        End Sub

        Private Sub jimpl_SimpleProgressActivityInterface_runOnUiThread_1(ByVal jp0 As Runnable) Implements SimpleProgressActivityInterface.runOnUiThread
            Me.runOnUiThread(jp0)
        End Sub

        Private Sub jimpl_SimpleProgressActivityInterface_onSetProgress_2(ByVal jp0 As Integer, ByVal jp1 As String) Implements SimpleProgressActivityInterface.onSetProgress
            Me.onSetProgress(jp0, jp1)
        End Sub

        Private Sub jimpl_SimpleProgressActivityInterface_onDismissProgress_3(ByVal jp0 As Integer()) Implements SimpleProgressActivityInterface.onDismissProgress
            Me.onDismissProgress(jp0)
        End Sub

        Private Sub jimpl_SimpleProgressActivityInterface_onShowProgress_4(ByVal jp0 As Boolean, ByVal jp1 As Integer()) Implements SimpleProgressActivityInterface.onShowProgress
            Me.onShowProgress(jp0, jp1)
        End Sub

        Private Sub jimpl_KeyInputViewCompositeInterface_setKeyInputView_1(ByVal jp0 As View) Implements KeyInputViewCompositeInterface.setKeyInputView
            Me.setKeyInputView(jp0)
        End Sub

        Private Function jimpl_GenericMotionEventVerifyInterface_onGenericMotionEvent_1(ByVal jp0 As MotionEvent) As Boolean Implements GenericMotionEventVerifyInterface.onGenericMotionEvent
            Return Me.onGenericMotionEvent(jp0)
        End Function

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub

        Private Function jimpl_ViewCompositeInterface_getRootView_1() As View Implements ViewCompositeInterface.getRootView
            Return Me.getRootView()
        End Function

        Private Function jimpl_ViewCompositeInterface_getView_2() As View Implements ViewCompositeInterface.getView
            Return Me.getView()
        End Function

        Private Sub jimpl_ViewCompositeInterface_runOnUiThread_3(ByVal jp0 As Runnable) Implements ViewCompositeInterface.runOnUiThread
            Me.runOnUiThread(jp0)
        End Sub
    End Class

End Namespace

