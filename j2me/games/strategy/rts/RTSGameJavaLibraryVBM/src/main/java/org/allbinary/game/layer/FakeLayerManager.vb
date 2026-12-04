' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class FakeLayerManager
        Inherits AllBinaryGameLayerManager
        Implements GeographicMapCompositeInterface
        Public f_geographicMapInterfaceArray As BasicGeographicMap()
        Public f_cachedGeographicMapCellTypes As GeographicMapCellType()

        Private Sub jfields_FakeLayerManager()
            Me.f_geographicMapInterfaceArray = BasicGeographicMap.f_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY
            Me.f_cachedGeographicMapCellTypes = GeographicMapCellType.f_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY
        End Sub
    

        Public Sub New(ByVal gameInfo_ As GameInfo)
            MyBase.New(BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE, gameInfo_)
            Me.jfields_FakeLayerManager()
        
        End Sub
    

        Public Overridable Overloads Function getGeographicMapInterface() As BasicGeographicMap()
        Return Me.f_geographicMapInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setGeographicMapInterface(ByVal geographicMapInterfaceArray As BasicGeographicMap())
        Me.f_geographicMapInterfaceArray = geographicMapInterfaceArray
        Me.f_cachedGeographicMapCellTypes = New GeographicMapCellType((Me.f_geographicMapInterfaceArray.Length) - 1) {}
        End Sub
    

        Public Overridable Overloads Function geographicMapCellTypeArray() As GeographicMapCellType()
        Return Me.f_cachedGeographicMapCellTypes
        End Function

        Private Function jimpl_GeographicMapCompositeInterface_geographicMapCellTypeArray_1() As GeographicMapCellType() Implements GeographicMapCompositeInterface.geographicMapCellTypeArray
            Return Me.geographicMapCellTypeArray()
        End Function

        Private Function jimpl_GeographicMapCompositeInterface_getGeographicMapInterface_2() As BasicGeographicMap() Implements GeographicMapCompositeInterface.getGeographicMapInterface
            Return Me.getGeographicMapInterface()
        End Function

        Private Sub jimpl_GeographicMapCompositeInterface_setGeographicMapInterface_3(ByVal jp0 As BasicGeographicMap()) Implements GeographicMapCompositeInterface.setGeographicMapInterface
            Me.setGeographicMapInterface(jp0)
        End Sub
    End Class

End Namespace

