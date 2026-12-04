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

    Public Class HighScoresHelper2
        Inherits HighScoresHelperBase
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_selectedHighScores As HighScores

        Public Sub New()
            Me.jfields_HighScoresHelper2()
        End Sub

        Private Sub jfields_HighScoresHelper2()
            Me.f_circularIndexUtil = CircularIndexUtil.createInstanceAt(0, 0)
            Me.f_selectedHighScores = NullHighScoresSingletonFactory.getInstance()
        End Sub
    

        Public Overloads Overrides Sub setSelectedHighScores(ByVal selectedHighScores As HighScores)
        Me.f_selectedHighScores = selectedHighScores
        End Sub
    

        Public Overloads Overrides Function getSelectedHighScores() As HighScores
        Return Me.f_selectedHighScores
        End Function
    

        Public Overloads Overrides Sub setHighScoresArray(ByVal highScoresArrayP As HighScores())
        MyBase.setHighScoresArray(highScoresArrayP)
        Me.f_circularIndexUtil.setSize(Me.f_highScoresArrayP.Length)
        Me.selectHighScores()
        End Sub
    

        Public Overloads Overrides Sub selectHighScores()
        If Me.f_highScoresArrayP.Length = 0 Then
            Me.setSelectedHighScores(NullHighScoresSingletonFactory.getInstance())
            Return
        End If
        Me.f_circularIndexUtil.[next]()
        Dim highScores_ As HighScores = Me.f_highScoresArrayP(Me.f_circularIndexUtil.getIndex())
        Dim index As Integer = 0
        Do While (highScores_.getTotal() < 1) AndAlso (index < Me.f_highScoresArrayP.Length)
            highScores_ = Me.f_highScoresArrayP(Me.f_circularIndexUtil.[next]())
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        Me.setSelectedHighScores(highScores_)
        End Sub
    End Class

End Namespace

