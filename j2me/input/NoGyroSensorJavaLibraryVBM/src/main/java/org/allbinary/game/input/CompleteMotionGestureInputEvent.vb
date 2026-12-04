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

    Public Class CompleteMotionGestureInputEvent
        Inherits AllBinaryEventObject
        Implements CompleteMotionGestureInputInterface
        Public f_logUtil As LogUtil
        Public f_name As String
        Public f_motionGestureInput As MotionGestureInput

        Private Sub jfields_CompleteMotionGestureInputEvent()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_motionGestureInput = TouchMotionGestureFactory.getInstance().f_NO_MOTION
        End Sub
    

        Public Sub New(ByVal name As String, ByVal motionGestureInput_ As MotionGestureInput)
            MyBase.New(motionGestureInput_)
            Me.jfields_CompleteMotionGestureInputEvent()
        
        Me.setName(name)
        Try
            Me.setMotionGestureInput(motionGestureInput_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "InputToGameKeyEventAction", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setMotionGestureInput(ByVal motionGestureInput_ As MotionGestureInput)
        Me.f_motionGestureInput = motionGestureInput_
        End Sub
    

        Public Overridable Overloads Function getMotionGestureInput() As MotionGestureInput
        Return Me.f_motionGestureInput
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

