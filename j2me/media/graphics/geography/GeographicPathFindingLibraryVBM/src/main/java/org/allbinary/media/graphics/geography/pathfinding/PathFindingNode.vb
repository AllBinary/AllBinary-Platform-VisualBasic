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

    Public Class PathFindingNode
        Public f_parent As Object
        Public f_geographicMapCellPosition As GeographicMapCellPosition

        Private Sub jfields_PathFindingNode()
            Me.f_parent = NullUtil.getInstance().f_NULL_OBJECT
            Me.f_geographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Sub
    

        Public Sub New(ByVal parent As Object, ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
            Me.jfields_PathFindingNode()
        Me.f_parent = parent
        Me.setGeographicMapCellPositionP(geographicMapCellPosition_)
        If JR.same(Me.f_geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Throw JR.toThrow(New JException("No GeographicMapCellPosition"))
        End If
        End Sub
    

        Public Overridable Overloads Function getParentP() As PathFindingNode
        Return CType(Me.f_parent, PathFindingNode)
        End Function
    

        Public Overridable Overloads Sub setGeographicMapCellPositionP(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Me.f_geographicMapCellPosition = geographicMapCellPosition_
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.getClass(Me))
        stringBuffer.append(CommonLabels.getInstance().f_COLON_SEP)
        stringBuffer.append(" Path: ")
        stringBuffer.append(JR.toString(Me.f_geographicMapCellPosition))
        Dim pathFindingNode_ As PathFindingNode = Me.getParentP()
        Do While pathFindingNode_ IsNot Nothing
            stringBuffer.append(JR.toString(pathFindingNode_.f_geographicMapCellPosition))
            stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            pathFindingNode_ = pathFindingNode_.getParentP()
        jcontinue1:
        Loop
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

