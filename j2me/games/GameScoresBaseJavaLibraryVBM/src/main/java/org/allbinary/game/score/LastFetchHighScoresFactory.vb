' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class LastFetchHighScoresFactory
        Public f_highScoresArray As HighScores()
        Public Shared f_instance As Object

        Shared Sub New()
            LastFetchHighScoresFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_LastFetchHighScoresFactory()
        End Sub

        Private Sub jfields_LastFetchHighScoresFactory()
            Me.f_highScoresArray = NoHighScoresFactory.getInstance().f_NO_HIGH_SCORES
        End Sub
    

        Public Shared Overloads Function getInstance() As LastFetchHighScoresFactory
        If JR.same(LastFetchHighScoresFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            LastFetchHighScoresFactory.f_instance = New LastFetchHighScoresFactory()
        End If
        Return CType(LastFetchHighScoresFactory.f_instance, LastFetchHighScoresFactory)
        End Function
    End Class

End Namespace

