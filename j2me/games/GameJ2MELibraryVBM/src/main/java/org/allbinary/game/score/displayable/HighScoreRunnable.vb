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
    

        Public Sub New(ByVal highScoresCanvas As HighScoresCanvas)
        Me.f_highScoresCanvas = highScoresCanvas
        End Sub
    

        Public Overloads Overrides Sub run()
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Dim highScoresCanvas As HighScoresCanvas = Me.f_highScoresCanvas
        Try
            Dim isHTML As Boolean = J2MEUtil.isHTML()
            If Not (isHTML) Then
                Do While Not (highScoresCanvas.f_hasPainted)
                jcontinue1:
                Loop
                jbreak1:
                highScoresCanvas.f_hasPainted = False
            End If
            Dim stringMaker As StringMaker = New StringMaker()
            Dim systemWrapper As ABSystemWrapper = ABSystemWrapper.getInstance()
            Dim currentTimeMillis As Long = systemWrapper.currentTimeMillis()
            logUtil.putF(JR.toString(stringMaker.append("HighScoresCanvas - Request repaint to be sure: ").appendlong(currentTimeMillis)), Me, commonStrings.f_RUN)
            highScoresCanvas.f_repaintBehavior.onChangeRepaint(highScoresCanvas)
            If Not (isHTML) Then
                Do While Not (highScoresCanvas.f_hasPainted)
                jcontinue2:
                Loop
                jbreak2:
            End If
            stringMaker.delete(0, stringMaker.length())
            logUtil.putF(JR.toString(stringMaker.append("HighScoresCanvas - Now that the canvas has completed repaint go ahead and fetch the scores: ").appendlong(currentTimeMillis)), Me, commonStrings.f_RUN)
            highScoresCanvas.executeUpdate()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

