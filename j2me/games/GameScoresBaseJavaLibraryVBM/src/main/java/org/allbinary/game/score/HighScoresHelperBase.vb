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

    Public Class HighScoresHelperBase
        Implements HighScoresHelperBaseInterface
        Public f_logUtil As LogUtil
        Public f_highScoresArrayP As HighScores()

        Public Sub New()
            Me.jfields_HighScoresHelperBase()
        End Sub

        Private Sub jfields_HighScoresHelperBase()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_highScoresArrayP = LastFetchHighScoresFactory.getInstance().f_highScoresArray
        End Sub
    

        Public Overridable Overloads Sub setHighScoresArray(ByVal highScoresArrayP As HighScores())
        If highScoresArrayP IsNot Nothing Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(commonStrings_.f_START).appendint(highScoresArrayP.Length)), Me, "setHighScoresArray")
        Else
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, "setHighScoresArray")
        End If
        Me.f_highScoresArrayP = highScoresArrayP
        End Sub
    

        Public Overridable Overloads Function getNextHighScores() As HighScores
        Return NullHighScoresSingletonFactory.getInstance()
        End Function
    

        Public Overridable Overloads Function isAnyHighScores() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setSelectedHighScores(ByVal selectedHighScores As HighScores)
        End Sub
    

        Public Overridable Overloads Function getSelectedHighScores() As HighScores
        Return NullHighScoresSingletonFactory.getInstance()
        End Function
    

        Public Overridable Overloads Function getHighScoresArray() As HighScores()
        Return Me.f_highScoresArrayP
        End Function
    

        Public Overridable Overloads Sub selectHighScores()
        End Sub

        Private Sub jimpl_HighScoresHelperBaseInterface_setSelectedHighScores_1(ByVal jp0 As HighScores) Implements HighScoresHelperBaseInterface.setSelectedHighScores
            Me.setSelectedHighScores(jp0)
        End Sub

        Private Function jimpl_HighScoresHelperBaseInterface_getHighScoresArray_2() As HighScores() Implements HighScoresHelperBaseInterface.getHighScoresArray
            Return Me.getHighScoresArray()
        End Function

        Private Function jimpl_HighScoresHelperBaseInterface_getSelectedHighScores_3() As HighScores Implements HighScoresHelperBaseInterface.getSelectedHighScores
            Return Me.getSelectedHighScores()
        End Function

        Private Sub jimpl_HighScoresResultsListener_setHighScoresArray_1(ByVal jp0 As HighScores()) Implements HighScoresResultsListener.setHighScoresArray
            Me.setHighScoresArray(jp0)
        End Sub
    End Class

End Namespace

