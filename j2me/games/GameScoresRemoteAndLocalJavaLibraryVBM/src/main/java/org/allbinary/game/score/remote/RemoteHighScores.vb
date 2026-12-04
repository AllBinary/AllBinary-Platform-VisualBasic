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

    Public Class RemoteHighScores
        Inherits HighScores
        Public f_logUtil As LogUtil
        Public f_enumerationUtil As EnumerationUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_softwareInformation As SoftwareInformation
        Public f_ascending_u0 As Object
        Public f_ASCENDING_u9 As String
        Public Shared f_hashTable As ABHashtable

        Shared Sub New()
            RemoteHighScores.f_hashTable = StdUtil.getInstance().createHashtable()
        End Sub

        Private Sub jfields_RemoteHighScores()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
            Me.f_ASCENDING_u9 = "ASCENDING"
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal softwareInformation_ As SoftwareInformation, ByVal gameInfo_ As GameInfo, ByVal heading As String, ByVal columnTwoHeading As String, ByVal ascending As Object, ByVal preload As Boolean)
            MyBase.New(JR.toString(gameInfo_), heading, columnTwoHeading)
            Me.jfields_RemoteHighScores()
        
        Me.f_abeClientInformation = abeClientInformation
        Me.f_softwareInformation = softwareInformation_
        Me.setAscending(ascending)
        If preload Then
            RemoteHighScoresProcessorFactory.getInstance().process(Me, Me.f_abeClientInformation, gameInfo_)
        End If
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal softwareInformation_ As SoftwareInformation, ByVal gameInfo_ As GameInfo, ByVal heading As String, ByVal columnTwoHeading As String, ByVal isAscending As Object) As HighScores
        Return RemoteHighScores.getInstancePreload(abeClientInformation, softwareInformation_, gameInfo_, heading, columnTwoHeading, isAscending, True)
        End Function
    

        Public Shared Overloads Function getInstancePreload(ByVal abeClientInformation As AbeClientInformationInterface, ByVal softwareInformation_ As SoftwareInformation, ByVal gameInfo_ As GameInfo, ByVal heading As String, ByVal columnTwoHeading As String, ByVal isAscending As Object, ByVal preload As Boolean) As HighScores
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Dim highScores_ As HighScores = CType(RemoteHighScores.f_hashTable.[get](gameInfo_), HighScores)
            If highScores_ Is Nothing Then
                highScores_ = New RemoteHighScores(abeClientInformation, softwareInformation_, gameInfo_, heading, columnTwoHeading, isAscending, preload)
                RemoteHighScores.f_hashTable.put(gameInfo_, highScores_)
            End If
            Return highScores_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, RemoteErrorHighScoresSingletonFactory.getInstance(), commonStrings_.f_GET_INSTANCE, e)
            Return RemoteErrorHighScoresSingletonFactory.getInstance()
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Sub addHighScore(ByVal newHighScore As HighScore)
        RemoteHighScoresSubmissionProcessorFactory.getInstance().process(Me, Me.f_abeClientInformation, newHighScore)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal hashtable_ As ABHashtable)
        Me.getList().clear()
        Dim vector_ As BasicArrayList = CType(hashtable_.[get](CObj(RemoteHighScoresData.getInstance().f_HIGH_SCORES)), BasicArrayList)
        If vector_ IsNot Nothing Then
            Dim size As Integer = vector_.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim highScoreVector As BasicArrayList = CType(vector_.[get](index), BasicArrayList)
                Dim displayName As String = CType(highScoreVector.[get](0), String)
                Dim score As String = CType(highScoreVector.[get](1), String)
                Dim longScore As Long = JLong.parseLong(score)
                Dim highScore_ As HighScore = New HighScore(-1, displayName, Nothing, longScore)
                Me.getList().add(highScore_)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        Else
            Dim NEXT_ELEMENT As String = JR.toString(New StringMaker().append(CommonLabels.getInstance().f_NEXT).append("Element: "))
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Dim enumeration_ As Enumeration = hashtable_.elements()
            Dim nextElement As Object = Nothing
            Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
                nextElement = Me.f_enumerationUtil.nextElement(enumeration_)
                Me.f_logUtil.putF(JR.str(NEXT_ELEMENT) & JR.str(nextElement), Me, commonStrings_.f_PROCESS)
            jcontinue1:
            Loop
            jbreak1:
        End If
        End Sub
    

        Public Overloads Sub setAscending(ByVal ascending As Object)
        Me.f_ascending_u0 = ascending
        End Sub
    

        Public Overridable Overloads Function getAscending() As Object
        Return Me.f_ascending_u0
        End Function
    

        Public Overridable Overloads Function getSoftwareInformation() As SoftwareInformation
        Return Me.f_softwareInformation
        End Function
    End Class

End Namespace

