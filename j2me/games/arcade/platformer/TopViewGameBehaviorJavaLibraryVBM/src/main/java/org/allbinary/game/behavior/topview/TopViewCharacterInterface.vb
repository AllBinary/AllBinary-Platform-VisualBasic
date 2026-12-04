' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Interface TopViewCharacterInterface
        Overloads Sub terrainMove(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal x As Integer, ByVal y As Integer)
        Overloads Sub terrainEvent(ByVal x As Integer, ByVal y As Integer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Overloads Sub move()
        Overloads Sub upp()
        Overloads Sub leftp()
        Overloads Sub rightp()
        Overloads Sub reset()
    End Interface

End Namespace

