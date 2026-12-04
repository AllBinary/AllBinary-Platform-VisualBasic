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

    Public Class RecordStoreHighScores
        Inherits HighScores
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_platformRecordIdUtil As PlatformRecordIdUtil
        Public f_tsUtil As TsUtil
        Public f_RECORD_ID As String
        Public f_MAXHIGHSCORES As Integer
        Public f_gameInfo As GameInfo
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_recordComparatorInterface As RecordComparator
        Public Shared f_hashTable As ABHashtable

        Shared Sub New()
            RecordStoreHighScores.f_hashTable = StdUtil.getInstance().createHashtable()
        End Sub

        Private Sub jfields_RecordStoreHighScores()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_platformRecordIdUtil = PlatformRecordIdUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_RECORD_ID = "_HS"
            Me.f_MAXHIGHSCORES = 100
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo, ByVal name As String, ByVal heading As String, ByVal columnTwoHeading As String, ByVal recordComparatorInterface As RecordComparator)
            MyBase.New(name, heading, columnTwoHeading)
            Me.jfields_RecordStoreHighScores()
        
        Me.f_abeClientInformation = abeClientInformation
        Me.f_gameInfo = gameInfo_
        Me.f_recordComparatorInterface = recordComparatorInterface
        Me.load()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo, ByVal highScoreName As String, ByVal heading As String, ByVal columnTwoHeading As String, ByVal recordComparatorInterface As RecordComparator) As HighScores
        Dim highScoresCanBeNull As Object = RecordStoreHighScores.f_hashTable.[get](CObj(highScoreName))
        If highScoresCanBeNull Is Nothing Then
            Dim highScores_ As HighScores = New RecordStoreHighScores(abeClientInformation, gameInfo_, highScoreName, heading, columnTwoHeading, recordComparatorInterface)
            RecordStoreHighScores.f_hashTable.put(highScores_.getName(), highScores_)
            Return highScores_
        End If
        Return CType(highScoresCanBeNull, HighScores)
        End Function
    

        Public Overloads Function getRecordId(ByVal abeClientInformation As AbeClientInformationInterface) As String
        Return Me.f_platformRecordIdUtil.getRecordId(abeClientInformation, JR.toString(New StringMaker().append(CommonSeps.getInstance().f_UNDERSCORE).append(Me.getName()).append(Me.f_RECORD_ID)))
        End Function
    

        Public Overloads Overrides Sub addHighScore(ByVal newHighScore As HighScore)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Adding HighScore: ").appendlong(newHighScore.getScore())), Me, Me.f_commonStrings.f_ADD)
            If Me.isTooManyHighScores() Then
                Me.f_logUtil.putF("Removing Lowest Score", Me, Me.f_commonStrings.f_ADD)
                Me.removeLowestHighScore()
            End If
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(Me.f_abeClientInformation), True)
            Dim highScoreBytes As SByte() = newHighScore.getAsBytes()
            Dim recordId As Integer = recordStore_.addRecord(highScoreBytes, 0, highScoreBytes.Length)
            Me.load()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is RecordStoreException Then
                Dim e As RecordStoreException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
            ElseIf TypeOf jt1 Is JIOException Then
                Dim e As JIOException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
            Else
                Throw
            End If
        Finally
            Try
                If recordStore_ IsNot Nothing Then
                    PreLogUtil.put("Closing RecordStore", Me, Me.f_commonStrings.f_ADD)
                    recordStore_.closeRecordStore()
                End If
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is RecordStoreException Then
                    Dim e As RecordStoreException = jt2
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
                Else
                    Throw
                End If
            End Try
        End Try
        End Sub
    

        Public Overloads Sub removeLowestHighScore()
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(Me.f_abeClientInformation), True)
            Dim recordEnum As RecordEnumeration = recordStore_.enumerateRecords(NullRecordFilter.f_NULL_RECORD_FILTER, NullRecordComparator.f_NULL_RECORD_COMPARATOR, True)
            Dim scoreComparator_ As ScoreComparator = (CType(Me.f_recordComparatorInterface, ScoreComparator))
            Dim bestHighScore As HighScore = New HighScore(-1, "none", GameInfo.f_NONE, scoreComparator_.getBestScore())
            Dim recordAsBytes As SByte() = Nothing
            Dim byteArrayInputStream_ As ByteArrayInputStream = Nothing
            Dim inputStream_ As DataInputStream = Nothing
            Do While recordEnum.hasNextElement()
                Dim id_ As Integer = recordEnum.nextRecordId()
                recordAsBytes = Me.f_tsUtil.getRecord(recordStore_, id_)
                If recordAsBytes IsNot Nothing Then
                    byteArrayInputStream_ = New ByteArrayInputStream(recordAsBytes)
                    inputStream_ = New DataInputStream(byteArrayInputStream_)
                    Dim name As String = inputStream_.readUTF()
                    Dim nextScore As Long = inputStream_.readLong()
                    Dim nextCurrentHighScore As HighScore = New HighScore(id_, name, GameInfo.f_NONE, nextScore)
                    If Me.f_recordComparatorInterface.compare(nextCurrentHighScore.getAsBytes(), bestHighScore.getAsBytes()) = RecordComparator.JStatic.f_FOLLOWS Then
                        bestHighScore = nextCurrentHighScore
                    End If
                End If
            jcontinue1:
            Loop
            jbreak1:
            If bestHighScore.getId() <> (-1) Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("Removing Lowest HighScore: ").appendlong(bestHighScore.getScore())), Me, Me.f_commonStrings.f_LOAD)
                recordStore_.deleteRecord(bestHighScore.getId())
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is RecordStoreException Then
                Dim e As RecordStoreException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "removeLowestHighScore", e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "removeLowestHighScore", e)
            Else
                Throw
            End If
        Finally
            Try
                If recordStore_ IsNot Nothing Then
                    PreLogUtil.put("Closing RecordStore", Me, "removeLowestHighScore")
                    recordStore_.closeRecordStore()
                End If
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is RecordStoreException Then
                    Dim e As RecordStoreException = jt4
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "removeLowestHighScore", e)
                Else
                    Throw
                End If
            End Try
        End Try
        End Sub
    

        Public Overloads Sub load()
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(Me.f_abeClientInformation), True)
            Me.setList(New BasicArrayListD())
            Dim recordEnum As RecordEnumeration = recordStore_.enumerateRecords(NullRecordFilter.f_NULL_RECORD_FILTER, NullRecordComparator.f_NULL_RECORD_COMPARATOR, True)
            Dim recordAsBytes As SByte() = Nothing
            Dim byteArrayInputStream_ As ByteArrayInputStream = Nothing
            Dim inputStream_ As DataInputStream = Nothing
            Do While recordEnum.hasNextElement()
                Dim id_ As Integer = recordEnum.nextRecordId()
                recordAsBytes = Me.f_tsUtil.getRecord(recordStore_, id_)
                If recordAsBytes IsNot Nothing Then
                    byteArrayInputStream_ = New ByteArrayInputStream(recordAsBytes)
                    inputStream_ = New DataInputStream(byteArrayInputStream_)
                    Try
                        Dim name As String = inputStream_.readUTF()
                        Dim score As Long = inputStream_.readLong()
                        Dim newHighScore As HighScore = New HighScore(id_, name, GameInfo.f_NONE, score)
                        Dim list As BasicArrayList = Me.getList()
                        Dim size As Integer = list.size()
                        Dim lastIndex As Integer = size
                        If True Then
                        Dim index As Integer = 0
                        Do While index < size
                            Dim highScore_ As HighScore = CType(list.f_objectArray(index), HighScore)
                            If Me.f_recordComparatorInterface.compare(newHighScore.getAsBytes(), highScore_.getAsBytes()) = RecordComparator.JStatic.f_PRECEDES Then
                                lastIndex = index
                                GoTo jbreak3
                            End If
                        jcontinue3:
                            index += 1
                        Loop
                        End If
                        jbreak3:
                        list.addAt(lastIndex, newHighScore)
                    Catch jex7 As System.Exception
                        Dim jt7 As Object = JR.throwable(jex7)
                        If TypeOf jt7 Is JEOFException Then
                            Dim e As JEOFException = jt7
                        Me.f_logUtil.put("EOF", Me, Me.f_commonStrings.f_LOAD, e)
                        Throw JR.toThrow(e)
                        Else
                            Throw
                        End If
                    End Try
                End If
            jcontinue2:
            Loop
            jbreak2:
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is RecordStoreNotFoundException Then
                Dim e As RecordStoreNotFoundException = jt5
            Me.f_logUtil.put("No High Scores", Me, Me.f_commonStrings.f_LOAD, e)
            ElseIf TypeOf jt5 Is RecordStoreException Then
                Dim e As RecordStoreException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_UNKNOWN, Me, Me.f_commonStrings.f_LOAD, e)
            ElseIf TypeOf jt5 Is JIOException Then
                Dim e As JIOException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_UNKNOWN, Me, Me.f_commonStrings.f_LOAD, e)
            ElseIf TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_UNKNOWN, Me, Me.f_commonStrings.f_LOAD, e)
            Else
                Throw
            End If
        Finally
            Try
                If recordStore_ IsNot Nothing Then
                    PreLogUtil.put("Closing RecordStore", Me, Me.f_commonStrings.f_LOAD)
                    recordStore_.closeRecordStore()
                End If
            Catch jex6 As System.Exception
                Dim jt6 As Object = JR.throwable(jex6)
                If TypeOf jt6 Is RecordStoreException Then
                    Dim e As RecordStoreException = jt6
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_LOAD, e)
                Else
                    Throw
                End If
            End Try
        End Try
        End Sub
    

        Public Overloads Function isTooManyHighScores() As Boolean
        If (Me.getList() IsNot Nothing) AndAlso (Me.getList().size() < Me.f_MAXHIGHSCORES) Then
            Return False
        Else
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("HighScores RecordStore Max Reached: ").appendint(Me.f_MAXHIGHSCORES)), Me, "isTooManyHighScores")
            Return True
        End If
        End Function
    

        Public Overloads Overrides Function isBestScore(ByVal newHighScore As HighScore) As Boolean
        Try
            If Not (Me.isTooManyHighScores()) Then
                Me.f_logUtil.putF("Slot Available for a High Score", Me, "isBestScore")
                Return True
            Else
                Dim list As BasicArrayList = Me.getList()
                Dim size As Integer = list.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim highScore_ As HighScore = CType(list.f_objectArray(index), HighScore)
                    If Me.f_recordComparatorInterface.compare(newHighScore.getAsBytes(), highScore_.getAsBytes()) = RecordComparator.JStatic.f_FOLLOWS Then
                        Me.f_logUtil.putF("Obtained a High Score", Me, "isBestScore")
                        Return True
                    End If
                jcontinue4:
                    index += 1
                Loop
                End If
                jbreak4:
            End If
            Me.f_logUtil.putF("Not a High Score", Me, "isBestScore")
            Return False
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        Dim list As BasicArrayList = Me.getList()
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim highScore_ As HighScore = CType(list.f_objectArray(index), HighScore)
            stringBuffer.append(highScore_.getScoreString())
            stringBuffer.append(CommonSeps.getInstance().f_COMMA_SEP)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

