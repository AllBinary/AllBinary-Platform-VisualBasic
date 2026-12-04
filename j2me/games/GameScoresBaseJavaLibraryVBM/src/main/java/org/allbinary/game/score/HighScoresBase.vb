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

    Public Class HighScoresBase
        Implements HighScoresFactoryInterface
        Public f_commonStrings As CommonStrings

        Private Sub jfields_HighScoresBase()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_HighScoresBase()
        End Sub
    

        Public Overridable Overloads Sub fetchHighScores(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub fetchHighScoresPreload(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener, ByVal preload As Boolean)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function createHighScoresHelper() As HighScoresHelperBaseInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Sub jimpl_HighScoresFactoryInterface_fetchHighScores_1(ByVal jp0 As GameInfo, ByVal jp1 As HighScoresResultsListener) Implements HighScoresFactoryInterface.fetchHighScores
            Me.fetchHighScores(jp0, jp1)
        End Sub

        Private Sub jimpl_HighScoresFactoryInterface_fetchHighScoresPreload_2(ByVal jp0 As GameInfo, ByVal jp1 As HighScoresResultsListener, ByVal jp2 As Boolean) Implements HighScoresFactoryInterface.fetchHighScoresPreload
            Me.fetchHighScoresPreload(jp0, jp1, jp2)
        End Sub

        Private Function jimpl_HighScoresFactoryInterface_createHighScoresHelper_3() As HighScoresHelperBaseInterface Implements HighScoresFactoryInterface.createHighScoresHelper
            Return Me.createHighScoresHelper()
        End Function
    End Class

End Namespace

