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

    Public Class AllAnimationsEverywhereTileMapPlacementVisitor
        Inherits TileMapPlacementVisitor

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal lastMap As TiledMap, ByVal mapData_ As Integer()())
        Dim size As Integer = mapData_.Length
        Dim size2 As Integer = mapData_(0).Length - 7
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                mapData_(index)(index2) = 1
                mapData_(index)(index2 + 1) = 17
                mapData_(index)(index2 + 2) = 33
                mapData_(index)(index2 + 3) = 49
                mapData_(index)(index2 + 4) = 65
                mapData_(index)(index2 + 5) = 81
                mapData_(index)(index2 + 6) = 97
            jcontinue2:
                index2 = index2 + 7
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

