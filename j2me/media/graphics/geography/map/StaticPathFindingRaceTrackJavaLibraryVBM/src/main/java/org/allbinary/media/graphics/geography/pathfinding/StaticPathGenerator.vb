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

    Public Class StaticPathGenerator
        Implements PathGeneratorInterface
        Public f_logUtil As LogUtil
        Public f_basicArrayListUtil As BasicArrayListUtil

        Private Sub jfields_StaticPathGenerator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_StaticPathGenerator()
        PreLogUtil.put("Using Static Path Finding", Me, CommonStrings.getInstance().f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal geographicMapInterface_ As Object, ByVal totalPaths As Integer)
        End Sub
    

        Public Overloads Function getGeographicMapCellPositionListFromBasicGeographicMapCellPositionList(ByVal geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory, ByVal pathList As BasicArrayList) As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = pathList.size()
        Dim basicGeographicMapCellPosition As CellPosition = Nothing
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            basicGeographicMapCellPosition = CType(pathList.[get](index), CellPosition)
            geographicMapCellPosition_ = geographicMapCellPositionFactory.getAt(basicGeographicMapCellPosition.getColumn(), basicGeographicMapCellPosition.getRow())
            list.add(geographicMapCellPosition_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return list
        End Function
    

        Public Overridable Overloads Function createList(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal pathFindingInfo_ As PathFindingInfo, ByVal totalPaths As Integer) As BasicArrayList
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim pathCacheFactory_ As PathCacheFactory = PathCacheFactory.getInstance()
            Dim mapIdInteger As Object = geographicMapInterface_.getAllBinaryTiledLayer().getDataId()
            Dim list As BasicArrayList = pathCacheFactory_.getOrCreate(mapIdInteger)
            If JR.same(list, Me.f_basicArrayListUtil.getImmutableInstance()) Then
                list = New BasicArrayListD()
                Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
                Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
                Dim id_ As Integer = PathData.getInstance().f_OFFSET + JR.intValue(mapIdInteger)
                Dim basicList As BasicArrayList = pathCacheFactory_.getOrCreate(smallIntegerSingletonFactory_.getAt(id_))
                Dim size As Integer = basicList.size()
                Dim pathList As BasicArrayList = Nothing
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    pathList = Me.getGeographicMapCellPositionListFromBasicGeographicMapCellPositionList(geographicMapCellPositionFactory, CType(basicList.[get](index), BasicArrayList))
                    list.add(pathList)
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
                pathCacheFactory_.add(mapIdInteger, list)
                pathCacheFactory_.remove(smallIntegerSingletonFactory_.getAt(id_))
            End If
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Using Cached Path(s): ").append(StringUtil.getInstance().toString(list))), Me, commonStrings_.f_GET_INSTANCE)
            Return list
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            Return New BasicArrayListD()
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_PathGeneratorInterface_createList_1(ByVal jp0 As BasicGeographicMap, ByVal jp1 As GeographicMapCellHistory, ByVal jp2 As PathFindingInfo, ByVal jp3 As Integer) As BasicArrayList Implements PathGeneratorInterface.createList
            Return Me.createList(jp0, jp1, jp2, jp3)
        End Function
    End Class

End Namespace

