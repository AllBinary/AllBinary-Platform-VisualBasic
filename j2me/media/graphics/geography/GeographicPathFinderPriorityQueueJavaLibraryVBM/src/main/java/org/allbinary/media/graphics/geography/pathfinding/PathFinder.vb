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

    Public Class PathFinder
        Inherits GeographicPathFinderBase
        Public f_logUtil As LogUtil
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_mathUtil As MathUtil
        Public f_openPriorityQueue As ABPriorityQueue
        Public f_closedSet As ABHashSet
        Public f_geographicMapInterface As Object
        Public f_costArray As PathFindingNodeCost()()

        Public Sub New()
            Me.jfields_PathFinder()
        End Sub

        Private Sub jfields_PathFinder()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_mathUtil = MathUtil.getInstance()
            Me.f_openPriorityQueue = New ABPriorityQueue()
            Me.f_closedSet = New ABHashSet()
            Me.f_geographicMapInterface = NullUtil.getInstance().f_NULL_OBJECT
            Me.f_costArray = PathFindingNodeCost.f_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY
        End Sub
    

        Public Overridable Overloads Sub init(ByVal geographicMapInterface_ As BasicGeographicMap)
        Me.f_geographicMapInterface = geographicMapInterface_
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Me.f_costArray = JR.newArray2(Of PathFindingNodeCost)(tiledLayer.getColumns(), tiledLayer.getRows())
        Dim basicGeographicMapCellPositionFactory_ As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim node As PathFindingNodeCost = Nothing
        Dim sizeX As Integer = Me.f_costArray.Length
        Dim sizeY As Integer = Me.f_costArray(0).Length
        If True Then
        Dim column As Integer = 0
        Do While column < sizeX
            If True Then
            Dim row As Integer = 0
            Do While row < sizeY
                Dim geographicMapCellType_ As GeographicMapCellType = geographicMapInterface_.getCellTypeAt(basicGeographicMapCellPositionFactory_.getAt(column, row))
                Dim raceTrackGeographicMapCellType_ As RaceTrackGeographicMapCellType = CType(geographicMapCellType_, RaceTrackGeographicMapCellType)
                node = New PathFindingNodeCost(NullUtil.getInstance().f_NULL_OBJECT, basicGeographicMapCellPositionFactory_.getAt(column, row), New PathFindingNodeCostInfo(CLng(raceTrackGeographicMapCellType_.getTravelCost()), CLng(-1)))
                Me.f_costArray(column)(row) = node
            jcontinue2:
                row += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            column += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function searchTotalPath(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal totalPaths As Integer) As BasicArrayList
        Try
            Return Me.search(CType(startPathFindingNodeList.[get](0), PathFindingNode), CType(endPathFindingNodeList.[get](0), PathFindingNode))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "search", e)
            Return Me.f_basicArrayListUtil.getImmutableInstance()
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function searchTotalPathN(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal totalPaths As Integer, ByVal multipassState_ As MultipassState) As BasicArrayList
        If multipassState_.f_step = 0 Then
            multipassState_.f_step += 1
        ElseIf multipassState_.f_step = 1 Then
            Me.searchStart(CType(startPathFindingNodeList.[get](0), PathFindingNode), CType(endPathFindingNodeList.[get](0), PathFindingNode), multipassState_)
        ElseIf multipassState_.f_step = 2 Then
            Return Me.searchN(CType(startPathFindingNodeList.[get](0), PathFindingNode), CType(endPathFindingNodeList.[get](0), PathFindingNode), multipassState_)
        End If
        Return Me.f_basicArrayListUtil.getImmutableInstance()
        End Function
    

        Public Overridable Overloads Function search(ByVal startPathFindingNode As PathFindingNode, ByVal endPathFindingNode As PathFindingNode) As BasicArrayList
        Dim list As BasicArrayList = Me.findPath(startPathFindingNode.f_geographicMapCellPosition, endPathFindingNode.f_geographicMapCellPosition)
        Dim pathList As BasicArrayList = New BasicArrayListD()
        pathList.add(list)
        Return pathList
        End Function
    

        Public Overridable Overloads Sub searchStart(ByVal startPathFindingNode As PathFindingNode, ByVal endPathFindingNode As PathFindingNode, ByVal multipassState_ As MultipassState)
        Me.findPathStart(startPathFindingNode.f_geographicMapCellPosition, endPathFindingNode.f_geographicMapCellPosition, multipassState_)
        End Sub
    

        Public Overridable Overloads Function searchN(ByVal startPathFindingNode As PathFindingNode, ByVal endPathFindingNode As PathFindingNode, ByVal multipassState_ As MultipassState) As BasicArrayList
        Dim list As BasicArrayList = Me.findPathEnd(startPathFindingNode.f_geographicMapCellPosition, endPathFindingNode.f_geographicMapCellPosition, multipassState_)
        If list Is Nothing Then
            Return Me.f_basicArrayListUtil.getImmutableInstance()
        End If
        Dim pathList As BasicArrayList = New BasicArrayListD()
        pathList.add(list)
        multipassState_.f_iteration = 0
        multipassState_.f_step = 0
        Return pathList
        End Function
    

        Public Overridable Overloads Function findPath(ByVal start As GeographicMapCellPosition, ByVal target As GeographicMapCellPosition) As BasicArrayList
        Me.f_openPriorityQueue.clear()
        Me.f_closedSet.clear()
        Dim discoveryCalculation As Long = 0L
        Dim node As PathFindingNodeCost = Nothing
        Dim targetColumn As Integer = target.getColumn()
        Dim targetRow As Integer = target.getRow()
        Dim sizeX As Integer = Me.f_costArray.Length
        Dim sizeY As Integer = Me.f_costArray(0).Length
        If True Then
        Dim column As Integer = 0
        Do While column < sizeX
            If True Then
            Dim row As Integer = 0
            Do While row < sizeY
                discoveryCalculation = (CLng(Me.f_mathUtil.abs(column - targetColumn))) + Me.f_mathUtil.abs(row - targetRow)
                node = Me.f_costArray(column)(row)
                node.f_pathFindingNodeCostInfoP.f_totalCostP = 0
                node.f_pathFindingNodeCostInfoP.f_costToEndP = discoveryCalculation
            jcontinue4:
                row += 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            column += 1
        Loop
        End If
        jbreak3:
        Dim startNode As PathFindingNodeCost = Me.f_costArray(start.getColumn())(start.getRow())
        Me.f_openPriorityQueue.add(startNode)
        Dim geographicMapInterface_ As BasicGeographicMap = CType(Me.f_geographicMapInterface, BasicGeographicMap)
        Dim basicGeographicMapCellPositionFactory_ As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim targetNode As PathFindingNodeCost = Me.f_costArray(target.getColumn())(target.getRow())
        Dim current As PathFindingNodeCost = Nothing
        Do
            current = Me.f_openPriorityQueue.poll()
            Me.f_closedSet.add(current)
            If JR.equals(current, targetNode) Then
                Return Me.extractPath(start, current)
            End If
            Dim neighbor As PathFindingNodeCost = Nothing
            Dim neighborInfo As PathFindingNodeCostInfo = Nothing
            Dim calculatedCost As Long = 0L
            If True Then
            Dim column As Integer = current.f_geographicMapCellPosition.getColumn() - 1
            Do While column < (current.f_geographicMapCellPosition.getColumn() + 2)
                If True Then
                Dim row As Integer = current.f_geographicMapCellPosition.getRow() - 1
                Do While row < (current.f_geographicMapCellPosition.getRow() + 2)
                    If ((((column > 0) AndAlso (row > 0)) AndAlso (column < allBinaryTiledLayer_.getColumns())) AndAlso (row < allBinaryTiledLayer_.getRows())) AndAlso geographicMapInterface_.isOnMap(basicGeographicMapCellPositionFactory_.getAt(column, row)) Then
                        neighbor = Me.f_costArray(column)(row)
                        If Me.f_closedSet.contains(neighbor) Then
                            GoTo jcontinue7
                        End If
                        neighborInfo = neighbor.f_pathFindingNodeCostInfoP
                        calculatedCost = (neighborInfo.f_costToEndP + neighborInfo.f_costFromStartP) + current.f_pathFindingNodeCostInfoP.f_totalCostP
                        If (calculatedCost < neighborInfo.f_totalCostP) OrElse (Not (Me.f_openPriorityQueue.contains(neighbor))) Then
                            neighborInfo.f_totalCostP = calculatedCost
                            neighbor.f_parent = current
                            If Not (Me.f_openPriorityQueue.contains(neighbor)) Then
                                If geographicMapInterface_.isOfFourDirections(current.f_geographicMapCellPosition, neighbor.f_geographicMapCellPosition) Then
                                    Me.f_openPriorityQueue.add(neighbor)
                                End If
                            End If
                        End If
                    End If
                jcontinue7:
                    row += 1
                Loop
                End If
                jbreak7:
            jcontinue6:
                column += 1
            Loop
            End If
            jbreak6:
        jcontinue5:
        Loop While Not (Me.f_openPriorityQueue.isEmpty())
        jbreak5:
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub findPathStart(ByVal start As GeographicMapCellPosition, ByVal target As GeographicMapCellPosition, ByVal multipassState_ As MultipassState)
        Me.f_openPriorityQueue.clear()
        Me.f_closedSet.clear()
        Dim discoveryCalculation As Long = 0L
        Dim node As PathFindingNodeCost = Nothing
        Dim targetColumn As Integer = target.getColumn()
        Dim targetRow As Integer = target.getRow()
        Dim sizeX As Integer = Me.f_costArray.Length
        Dim sizeY As Integer = Me.f_costArray(0).Length
        If True Then
        Dim column As Integer = 0
        Do While column < sizeX
            If True Then
            Dim row As Integer = 0
            Do While row < sizeY
                discoveryCalculation = (CLng(Me.f_mathUtil.abs(column - targetColumn))) + Me.f_mathUtil.abs(row - targetRow)
                node = Me.f_costArray(column)(row)
                node.f_pathFindingNodeCostInfoP.f_totalCostP = 0
                node.f_pathFindingNodeCostInfoP.f_costToEndP = discoveryCalculation
            jcontinue9:
                row += 1
            Loop
            End If
            jbreak9:
        jcontinue8:
            column += 1
        Loop
        End If
        jbreak8:
        Dim startNode As PathFindingNodeCost = Me.f_costArray(start.getColumn())(start.getRow())
        Me.f_openPriorityQueue.add(startNode)
        multipassState_.f_step += 1
        End Sub
    

        Public Overridable Overloads Function findPathEnd(ByVal start As GeographicMapCellPosition, ByVal target As GeographicMapCellPosition, ByVal multipassState_ As MultipassState) As BasicArrayList
        Dim geographicMapInterface_ As BasicGeographicMap = CType(Me.f_geographicMapInterface, BasicGeographicMap)
        Dim basicGeographicMapCellPositionFactory_ As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim targetNode As PathFindingNodeCost = Me.f_costArray(target.getColumn())(target.getRow())
        Dim current As PathFindingNodeCost = Nothing
        Dim total As Integer = 0
        Do
            current = Me.f_openPriorityQueue.poll()
            Me.f_closedSet.add(current)
            If JR.equals(current, targetNode) Then
                Return Me.extractPath(start, current)
            End If
            Dim neighbor As PathFindingNodeCost = Nothing
            Dim neighborInfo As PathFindingNodeCostInfo = Nothing
            Dim calculatedCost As Long = 0L
            If True Then
            Dim column As Integer = current.f_geographicMapCellPosition.getColumn() - 1
            Do While column < (current.f_geographicMapCellPosition.getColumn() + 2)
                If True Then
                Dim row As Integer = current.f_geographicMapCellPosition.getRow() - 1
                Do While row < (current.f_geographicMapCellPosition.getRow() + 2)
                    If ((((column > 0) AndAlso (row > 0)) AndAlso (column < allBinaryTiledLayer_.getColumns())) AndAlso (row < allBinaryTiledLayer_.getRows())) AndAlso geographicMapInterface_.isOnMap(basicGeographicMapCellPositionFactory_.getAt(column, row)) Then
                        neighbor = Me.f_costArray(column)(row)
                        If Me.f_closedSet.contains(neighbor) Then
                            GoTo jcontinue12
                        End If
                        neighborInfo = neighbor.f_pathFindingNodeCostInfoP
                        calculatedCost = (neighborInfo.f_costToEndP + neighborInfo.f_costFromStartP) + current.f_pathFindingNodeCostInfoP.f_totalCostP
                        If (calculatedCost < neighborInfo.f_totalCostP) OrElse (Not (Me.f_openPriorityQueue.contains(neighbor))) Then
                            neighborInfo.f_totalCostP = calculatedCost
                            neighbor.f_parent = current
                            If Not (Me.f_openPriorityQueue.contains(neighbor)) Then
                                If geographicMapInterface_.isOfFourDirections(current.f_geographicMapCellPosition, neighbor.f_geographicMapCellPosition) Then
                                    Me.f_openPriorityQueue.add(neighbor)
                                End If
                            End If
                        End If
                    End If
                jcontinue12:
                    row += 1
                Loop
                End If
                jbreak12:
            jcontinue11:
                column += 1
            Loop
            End If
            jbreak11:
            total += 1
            If total > 10 Then
                Return Me.f_basicArrayListUtil.getImmutableInstance()
            End If
        jcontinue10:
        Loop While Not (Me.f_openPriorityQueue.isEmpty())
        jbreak10:
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overloads Function extractPath(ByVal start As GeographicMapCellPosition, ByVal current As PathFindingNodeCost) As BasicArrayList
        Dim path As BasicArrayList = New BasicArrayListD()
        Do While Not JR.same(current.f_parent, NullUtil.getInstance().f_NULL_OBJECT)
            path.add(current.f_geographicMapCellPosition)
            current = CType(current.f_parent, PathFindingNodeCost)
        jcontinue13:
        Loop
        jbreak13:
        path.add(start)
        Me.f_basicArrayListUtil.reverse(path)
        Return path
        End Function
    End Class

End Namespace

