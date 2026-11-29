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

    Public Class HighScores
        Implements HighScoresInterface
        Public f_orderedHighScoresList As BasicArrayList
        Public f_name As String
        Public f_heading As String
        Public f_columnOneHeading As String
        Public f_columnTwoHeading As String

        Private Sub jfields_HighScores()
            Me.f_orderedHighScoresList = New BasicArrayListD()
            Me.f_columnOneHeading = "Name"
        End Sub
    

        Public Sub New(ByVal name As String, ByVal heading As String, ByVal columnTwoHeading As String)
            Me.jfields_HighScores()
        Me.f_name = name
        Me.f_heading = heading
        Me.f_columnTwoHeading = columnTwoHeading
        End Sub
    

        Public Overridable Overloads Sub setList(ByVal orderedHighScoresList As BasicArrayList)
        Me.f_orderedHighScoresList = orderedHighScoresList
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_orderedHighScoresList
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getTotal() As Integer
        Return Me.getList().size()
        End Function
    

        Public Overridable Overloads Sub addHighScore(ByVal newHighScore As HighScore)
        Me.f_orderedHighScoresList.add(newHighScore)
        End Sub
    

        Public Overridable Overloads Function getHeading() As String
        Return Me.f_heading
        End Function
    

        Public Overridable Overloads Function getColumnOneHeading() As String
        Return Me.f_columnOneHeading
        End Function
    

        Public Overridable Overloads Function getColumnTwoHeading() As String
        Return Me.f_columnTwoHeading
        End Function
    

        Public Overridable Overloads Function isBestScore(ByVal newHighScore As HighScore) As Boolean
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("HighScores: ")
        stringBuffer.append(Me.f_heading)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(CommonLabels.getInstance().f_TOTAL_LABEL)
        stringBuffer.appendint(Me.f_orderedHighScoresList.size())
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_HighScoresInterface_getList_1() As BasicArrayList Implements HighScoresInterface.getList
            Return Me.getList()
        End Function

        Private Sub jimpl_HighScoresInterface_addHighScore_2(ByVal jp0 As HighScore) Implements HighScoresInterface.addHighScore
            Me.addHighScore(jp0)
        End Sub

        Private Function jimpl_HighScoresInterface_getTotal_3() As Integer Implements HighScoresInterface.getTotal
            Return Me.getTotal()
        End Function

        Private Function jimpl_HighScoresInterface_isBestScore_4(ByVal jp0 As HighScore) As Boolean Implements HighScoresInterface.isBestScore
            Return Me.isBestScore(jp0)
        End Function

        Private Sub jimpl_HighScoresInterface_add_5(ByVal jp0 As HighScore) Implements HighScoresInterface.add
            Throw New JUnsupportedOperationException()
        End Sub
    End Class

End Namespace

