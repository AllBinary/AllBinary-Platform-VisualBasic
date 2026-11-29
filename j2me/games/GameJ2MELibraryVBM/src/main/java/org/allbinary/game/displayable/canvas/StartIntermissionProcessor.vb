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

    Public Class StartIntermissionProcessor
        Inherits Processor
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_WAIT As Long

        Private Sub jfields_StartIntermissionProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_WAIT = 5000
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas)
            Me.jfields_StartIntermissionProcessor()
        Me.f_gameCanvas = gameCanvas
        End Sub
    

        Public Overloads Overrides Sub process()
        If Me.f_gameCanvas.getStartIntermissionInterface().getTimeDelayHelper().isElapsedTNT(Me.f_WAIT) Then
            Me.f_logUtil.putF("Intermission End", Me, Me.f_commonStrings.f_PROCESS)
            Me.f_gameCanvas.getStartIntermissionInterface().setEnabled(False)
        End If
        End Sub
    End Class

End Namespace

