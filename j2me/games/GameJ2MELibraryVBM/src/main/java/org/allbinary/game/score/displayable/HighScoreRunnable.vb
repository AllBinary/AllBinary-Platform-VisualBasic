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

    Public Class HighScoreRunnable
        Inherits ARunnable
        Public f_highScoresCanvas As HighScoresCanvas
    

        Public Sub New(ByVal highScoresCanvas_ As HighScoresCanvas)
        Me.f_highScoresCanvas = highScoresCanvas_
        End Sub
    

        Public Overloads Overrides Sub run()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim highScoresCanvas_ As HighScoresCanvas = Me.f_highScoresCanvas
        Try
            Dim isHTML As Boolean = J2MEUtil.isHTML()
            If Not (isHTML) Then
                Do While Not (highScoresCanvas_.f_hasPainted)
                jcontinue1:
                Loop
                jbreak1:
                highScoresCanvas_.f_hasPainted = False
            End If
            Dim stringMaker_ As StringMaker = New StringMaker()
            Dim systemWrapper As ABSystemWrapper = ABSystemWrapper.getInstance()
            Dim currentTimeMillis As Long = systemWrapper.currentTimeMillis()
            logUtil_.putF(JR.toString(stringMaker_.append("HighScoresCanvas - Request repaint to be sure: ").appendlong(currentTimeMillis)), Me, commonStrings_.f_RUN)
            highScoresCanvas_.f_repaintBehavior.onChangeRepaint(highScoresCanvas_)
            If Not (isHTML) Then
                Do While Not (highScoresCanvas_.f_hasPainted)
                jcontinue2:
                Loop
                jbreak2:
            End If
            stringMaker_.delete(0, stringMaker_.length())
            logUtil_.putF(JR.toString(stringMaker_.append("HighScoresCanvas - Now that the canvas has completed repaint go ahead and fetch the scores: ").appendlong(currentTimeMillis)), Me, commonStrings_.f_RUN)
            highScoresCanvas_.executeUpdate()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

