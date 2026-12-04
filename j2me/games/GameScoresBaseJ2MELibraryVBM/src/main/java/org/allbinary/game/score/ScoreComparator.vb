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

    Public Class ScoreComparator
        Implements RecordComparator
        Public f_logUtil As LogUtil
        Public f_isHighestBest As Boolean

        Private Sub jfields_ScoreComparator()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal isHighestBest As Boolean)
            Me.jfields_ScoreComparator()
        Me.f_isHighestBest = isHighestBest
        End Sub
    

        Public Overridable Overloads Function getBestScore() As Long
        Return If(Me.f_isHighestBest, JLong.f_MAX_VALUE, 0)
        End Function
    

        Public Overridable Overloads Function compare(ByVal recordOne As SByte(), ByVal recordTwo As SByte()) As Integer
        Dim byteArrayInputStreamOne As ByteArrayInputStream = New ByteArrayInputStream(recordOne)
        Dim inputStreamOne As DataInputStream = New DataInputStream(byteArrayInputStreamOne)
        Dim byteArrayInputStreamTwo As ByteArrayInputStream = New ByteArrayInputStream(recordTwo)
        Dim inputStreamTwo As DataInputStream = New DataInputStream(byteArrayInputStreamTwo)
        Dim scoreOne As Long = 0
        Dim scoreTwo As Long = 0
        Try
            inputStreamOne.readUTF()
            inputStreamTwo.readUTF()
            scoreOne = inputStreamOne.readLong()
            scoreTwo = inputStreamTwo.readLong()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JEOFException Then
                Dim e As JEOFException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "compare", e)
            ElseIf TypeOf jt1 Is JIOException Then
                Dim e As JIOException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "compare", e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "compare", e)
            Else
                Throw
            End If
        End Try
        If Me.f_isHighestBest Then
            Return Me.getHighTooLow(scoreOne, scoreTwo)
        Else
            Return Me.getLowTooHigh(scoreOne, scoreTwo)
        End If
        End Function
    

        Public Overridable Overloads Function getHighTooLow(ByVal scoreOne As Long, ByVal scoreTwo As Long) As Integer
        If scoreOne > scoreTwo Then
            Return RecordComparator.JStatic.f_PRECEDES
        ElseIf scoreOne < scoreTwo Then
            Return RecordComparator.JStatic.f_FOLLOWS
        Else
            Return RecordComparator.JStatic.f_EQUIVALENT
        End If
        End Function
    

        Public Overridable Overloads Function getLowTooHigh(ByVal scoreOne As Long, ByVal scoreTwo As Long) As Integer
        If scoreOne < scoreTwo Then
            Return RecordComparator.JStatic.f_PRECEDES
        ElseIf scoreOne > scoreTwo Then
            Return RecordComparator.JStatic.f_FOLLOWS
        Else
            Return RecordComparator.JStatic.f_EQUIVALENT
        End If
        End Function

        Private Function jimpl_RecordComparator_compare_1(ByVal jp0 As SByte(), ByVal jp1 As SByte()) As Integer Implements RecordComparator.compare
            Return Me.compare(jp0, jp1)
        End Function
    End Class

End Namespace

