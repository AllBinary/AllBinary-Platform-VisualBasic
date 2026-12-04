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

    Public Class DynamicRaceTracksPathPrinter
        Inherits RaceTracksPathPrinter
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_DynamicRaceTracksPathPrinter()
        End Sub

        Private Sub jfields_DynamicRaceTracksPathPrinter()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overridable Overloads Sub printAllPaths(ByVal raceTrackGeographicMapInterfaceFactoryInterface_ As RaceTrackGeographicMapInterfaceFactoryInterface, ByVal pathFindingInfo_ As PathFindingInfo, ByVal size As Integer)
        Try
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim geographicMapInterface_ As BasicGeographicMap = raceTrackGeographicMapInterfaceFactoryInterface_.getTrackInstance(SmallIntegerSingletonFactory.getInstance().getAt(index))
                Dim list As BasicArrayList = PathGenerator.getInstance().createList(geographicMapInterface_, RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance(), pathFindingInfo_, 10)
                JSystem.f_out.println("Track " & JR.str(index))
                Me.printPaths(list)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

