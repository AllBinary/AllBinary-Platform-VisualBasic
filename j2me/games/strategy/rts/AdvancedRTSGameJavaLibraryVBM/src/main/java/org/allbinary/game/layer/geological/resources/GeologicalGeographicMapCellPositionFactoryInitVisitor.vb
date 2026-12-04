' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class GeologicalGeographicMapCellPositionFactoryInitVisitor
        Implements GeographicMapCellPositionFactoryInitVisitorInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal tiledLayer As AllBinaryTiledLayer, ByVal cellPosition_ As GeographicMapCellPosition)
        Dim geologicalGeographicMapCellPosition_ As GeologicalGeographicMapCellPosition = (CType(cellPosition_, GeologicalGeographicMapCellPosition))
        geologicalGeographicMapCellPosition_.getGeologicalResource().init()
        End Sub

        Private Sub jimpl_GeographicMapCellPositionFactoryInitVisitorInterface_visit_1(ByVal jp0 As AllBinaryTiledLayer, ByVal jp1 As GeographicMapCellPosition) Implements GeographicMapCellPositionFactoryInitVisitorInterface.visit
            Me.visit(jp0, jp1)
        End Sub
    End Class

End Namespace

