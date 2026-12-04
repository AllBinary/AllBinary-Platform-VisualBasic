' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class StupidTimer
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_nullUtil As NullUtil
        Public f_threadObjectUtil As ThreadObjectUtil

        Public Sub New()
            Me.jfields_StupidTimer()
        End Sub

        Private Sub jfields_StupidTimer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_nullUtil = NullUtil.getInstance()
            Me.f_threadObjectUtil = ThreadObjectUtil.getInstance()
        End Sub
    

        Public Overloads Function visitBool(ByVal visitorInterface_ As Visitor) As Boolean
        Dim result As Object = CObj(visitorInterface_.visit(Me.f_nullUtil.f_NULL_OBJECT))
        Dim result2 As Boolean = JR.booleanValue(result)
        Return result2
        End Function
    

        Public Overloads Sub visit(ByVal visitorInterface_ As Visitor, ByVal timeDelayHelper_ As TimeDelayHelper)
        Dim tookTooLong As Boolean = False
        Dim WAITING_FOR As String = "Waiting for: "
        PreLogUtil.put(JR.toString(New StringMaker().append(WAITING_FOR).append(StringUtil.getInstance().toString(visitorInterface_))), Me, Me.f_commonStrings.f_VISIT)
        Dim index As Integer = 0
        Do While Me.visitBool(visitorInterface_)
            If (index Mod 10) = 0 Then
                PreLogUtil.put(JR.toString(New StringMaker().append(WAITING_FOR).appendint(index)), Me, Me.f_commonStrings.f_VISIT)
            End If
            index += 1
            If True Then
                Me.f_threadObjectUtil.waitObjectFor(Me, 1800)
            End If
            If timeDelayHelper_.isTimeTNT() Then
                tookTooLong = True
                GoTo jbreak1
            End If
        jcontinue1:
        Loop
        jbreak1:
        If tookTooLong Then
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_VISIT, New JException(JR.toString(New StringMaker().append("Took Too Long: ").append(StringUtil.getInstance().toString(visitorInterface_)))))
        Else
            PreLogUtil.put(JR.toString(timeDelayHelper_), Me, Me.f_commonStrings.f_VISIT)
        End If
        End Sub
    

        Public Overridable Overloads Sub stopWaiting()
        If True Then
            Me.f_threadObjectUtil.notifyObject(Me)
        End If
        End Sub
    End Class

End Namespace

