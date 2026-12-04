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

    Public Class GeographicMapCellPositionEvent
        Inherits AllBinaryEventObject
        Public f_geographicMapCellPosition As CellPosition

        Private Sub jfields_GeographicMapCellPositionEvent()
            Me.f_geographicMapCellPosition = CellPositionFactory.getInstance().f_NONE
        End Sub
    

        Public Sub New(ByVal anyType As Object, ByVal geographicMapCellPosition_ As CellPosition)
            MyBase.New(anyType)
            Me.jfields_GeographicMapCellPositionEvent()
        
        Me.f_geographicMapCellPosition = geographicMapCellPosition_
        End Sub
    

        Public Overridable Overloads Sub init(ByVal anyType As Object)
        Me.setSource(anyType)
        End Sub
    

        Public Overridable Overloads Sub setGeographicMapCellPosition(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Me.f_geographicMapCellPosition = geographicMapCellPosition_
        End Sub
    

        Public Overridable Overloads Function getGeographicMapCellPosition() As GeographicMapCellPosition
        Return CType(Me.f_geographicMapCellPosition, GeographicMapCellPosition)
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("CellPositionEvent: ")
        stringBuffer.append(("" & ChrW(10) & "GeographicMapCellPosition: "))
        stringBuffer.append(StringUtil.getInstance().toString(Me.getGeographicMapCellPosition()))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

