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

    Public Class NullKeyInputViewComposite
        Implements KeyInputViewCompositeInterface
        Public Shared f_NULL_KEY_INPUT_VIEW_COMPOSITE As NullKeyInputViewComposite

        Shared Sub New()
            NullKeyInputViewComposite.f_NULL_KEY_INPUT_VIEW_COMPOSITE = New NullKeyInputViewComposite()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setKeyInputView(ByVal keyInputView As View)
        End Sub
    

        Public Overridable Overloads Function getRootView() As View
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getView() As View
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub runOnUiThread(ByVal action As Runnable)
        End Sub

        Private Sub jimpl_KeyInputViewCompositeInterface_setKeyInputView_1(ByVal jp0 As View) Implements KeyInputViewCompositeInterface.setKeyInputView
            Me.setKeyInputView(jp0)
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

