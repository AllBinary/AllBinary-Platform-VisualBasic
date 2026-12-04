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

    Public Class NullCompleteMotionGestureReceiver
        Implements CompleteMotionGestureListenerInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_NullCompleteMotionGestureReceiver()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_NullCompleteMotionGestureReceiver()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF("Null Gesture Reciever", Me, commonStrings_.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Sub onMotionGestureCompleted(ByVal list As BasicArrayList)
        End Sub

        Private Sub jimpl_CompleteMotionGestureListenerInterface_onMotionGestureCompleted_1(ByVal jp0 As BasicArrayList) Implements CompleteMotionGestureListenerInterface.onMotionGestureCompleted
            Me.onMotionGestureCompleted(jp0)
        End Sub
    End Class

End Namespace

